using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using APIHandler;

namespace Restaurant.Tests;

// Only the eight HTTP tables supply pairs, access and callers. Examples and the
// location mapping table do not have a method and path in the first column.
internal sealed record GatewayOperation(string Method, string Template, GatewayAccess Access, string Actor)
{
    internal string Pair => $"{Method} {Template}";
    internal string PublicPath => Pair switch
    {
        "DELETE /locations/{locationId}/dishes/{dishId}" => "/locations/{id}/dishes/{dishId}",
        "GET /locations/{locationId}/tables/all" => "/locations/{id}/tables/all",
        _ => Template
    };

    internal string Suffix => $"{Method}-{PathId(Template)}";

    internal static string PathId(string path) => Regex.Replace(
        path.TrimStart('/').Replace("/", "-").Replace("{", "by-").Replace("}", ""),
        "([a-z])([A-Z])", "$1-$2").ToUpperInvariant();

    internal static readonly GatewayOperation[] Products = ReadTable().ToArray();
    internal static readonly string[] Paths = Products.Select(row => row.PublicPath).Distinct().ToArray();

    private static IEnumerable<GatewayOperation> ReadTable()
    {
        var source = Path.Combine(GatewayFixture.Service, "..", "docs", "build-plan", "api-contract.md");
        var pattern = new Regex(@"^\| `(GET|POST|DELETE|PUT|PATCH) (/[^ `]+)` \| (Cognito|None) \| ([^|]+) \|");
        foreach (var line in File.ReadLines(source))
        {
            var match = pattern.Match(line);
            if (!match.Success) continue;
            yield return new GatewayOperation(match.Groups[1].Value, match.Groups[2].Value,
                match.Groups[3].Value == "Cognito" ? GatewayAccess.Cognito : GatewayAccess.NONE, match.Groups[4].Value);
        }
    }

    // Wire DTO expectations for each B row. Unlisted pairs carry no request body.
    internal Type? Body => Pair switch
    {
        "POST /register" => typeof(Registration),
        "POST /signin" => typeof(SignIn),
        "PUT /me" => typeof(ProfileUpdate),
        "PUT /me/change-password" => typeof(PasswordChange),
        "PUT /me/profile-image" => typeof(ProfileImageWrite),
        "POST /locations" or "PUT /locations/{id}" => typeof(LocationWrite),
        "POST /tables" => typeof(TableCreate),
        "PUT /tables/{id}" => typeof(TableUpdate),
        "POST /waiters" or "DELETE /waiters" => typeof(WaiterAssignment),
        "POST /dishes" or "PUT /dishes/{id}" => typeof(DishWrite),
        "POST /reservations" => typeof(Booking),
        "PATCH /reservations/{reservationId}/status" => typeof(ReservationStatusUpdate),
        "DELETE /reservations" => typeof(ReservationCancellation),
        "PUT /reservations" => typeof(ReservationUpdate),
        "PATCH /reservations/{reservationId}/table" => typeof(TableReassignment),
        "POST /orders" => typeof(OrderCreate),
        "PUT /orders/{reservationId}" => typeof(OrderUpdate),
        "POST /guest/sessions" => typeof(SessionCreate),
        "POST /guest/sessions/{guestSessionId}/dishes" or
            "DELETE /guest/sessions/{guestSessionId}/dishes" => typeof(Delta),
        "POST /guest/groups/{groupReservationId}/submit" => typeof(GroupSubmit),
        "POST /feedback" or "PUT /feedback" => typeof(FeedbackWrite),
        _ => null
    };
}

public class GatewayContractTests
{
    private const string Integration = "x-amazon-apigateway-integration";
    private const string InvokeUri = "arn:aws:apigateway:us-west-2:lambda:path/2015-03-31/functions/" +
        "arn:aws:lambda:us-west-2:000000000000:function:api-handler:dev/invocations";
    private static readonly JsonNode AccountSecurity = JsonNode.Parse("""[{"cognito_authorizer":[]}]""")!;

    public static IEnumerable<object[]> RouteCases => GatewayOperation.Products
        .Select(row => new object[] { "API-GW-ROUTE-" + row.Suffix });

    public static IEnumerable<object[]> OptionsCases => GatewayOperation.Paths
        .Select(path => new object[] { "API-GW-OPTIONS-" + GatewayOperation.PathId(path) });

    private static JsonObject PublicDocument() =>
        GatewayFixture.ReadObject(Path.Combine(GatewayFixture.Service, "openapi.json"));

    private static void CheckProxy(JsonObject operation)
    {
        var proxy = operation[Integration]!.AsObject();
        Assert.Equal("aws_proxy", (string?)proxy["type"]);
        Assert.Equal("POST", (string?)proxy["httpMethod"]);
        Assert.Equal(InvokeUri, (string?)proxy["uri"]);
    }

    private static void CheckSecurity(JsonObject operation, GatewayAccess access)
    {
        var security = operation["security"]!.AsArray();
        if (access == GatewayAccess.Cognito)
            Assert.True(JsonNode.DeepEquals(AccountSecurity, security), "Expected explicit Cognito ID token security.");
        else
            Assert.Empty(security);
    }

    private static JsonObject PathItem(JsonObject document, string path)
    {
        var item = document["paths"]![path]!.AsObject();
        var seen = new HashSet<string>();
        while (item["$ref"] is { } reference)
        {
            var pointer = reference.GetValue<string>();
            Assert.StartsWith("#/", pointer);
            Assert.True(seen.Add(pointer), $"Cyclic path reference at {path}.");
            Assert.Single(item);
            item = document;
            foreach (var part in pointer[2..].Split('/'))
                item = item[part.Replace("~1", "/").Replace("~0", "~")]!.AsObject();
        }
        return item;
    }

    [Theory]
    [MemberData(nameof(RouteCases))]
    public async Task PreservesEachSourceOperation(string id)
    {
        var rendered = await GatewayFixture.Render(id);
        var row = GatewayOperation.Products.Single(r => id == "API-GW-ROUTE-" + r.Suffix);
        var entry = Assert.Single(RouteRegistry.Operations, r => r.Method == row.Method && r.Template == row.Template);
        Assert.Equal(row.Access, entry.Gateway);
        Assert.Equal(row.Body, entry.BodyType);
        if (row.Actor.StartsWith("Session bearer", StringComparison.Ordinal))
            Assert.Equal(GatewayAccess.NONE, entry.Gateway);

        // Reuse the independently authored M2a contract assertions for the public
        // inputs, guest credentials, property casing, media, statuses and schemas.
        // The renderer must preserve both the operation and its referenced content.
        new ApiContractTests().PublicOperationHasItsSourceContract("API-DECL-" + row.Suffix);
        var original = PublicDocument();
        var sourcePath = PathItem(original, row.PublicPath);
        var targetPath = PathItem(rendered, row.PublicPath);
        var method = row.Method.ToLowerInvariant();
        var target = targetPath[method]!.AsObject();
        CheckProxy(target);
        CheckSecurity(target, row.Access);
        var preserved = target.DeepClone().AsObject();
        preserved.Remove(Integration);
        Assert.True(JsonNode.DeepEquals(sourcePath[method], preserved), $"{id} changed the operation.");
        Assert.True(JsonNode.DeepEquals(sourcePath["parameters"], targetPath["parameters"]),
            $"{id} changed inherited parameters.");
        CheckComponents(original, rendered);
    }

    private static void CheckComponents(JsonObject original, JsonObject rendered)
    {
        var components = rendered["components"]!.DeepClone().AsObject();
        var scheme = components["securitySchemes"]!["cognito_authorizer"]!.AsObject();
        scheme.Remove("x-amazon-apigateway-authtype");
        scheme.Remove("x-amazon-apigateway-authorizer");
        Assert.True(JsonNode.DeepEquals(original["components"], components),
            "Gateway must preserve public components and all referenced schemas.");
    }

    [Theory]
    [MemberData(nameof(OptionsCases))]
    public async Task DeclaresUnauthenticatedOptions(string id)
    {
        var gateway = await GatewayFixture.Render(id);
        var path = GatewayOperation.Paths.Single(p => id == "API-GW-OPTIONS-" + GatewayOperation.PathId(p));
        var options = PathItem(gateway, path)["options"]!.AsObject();
        CheckSecurity(options, GatewayAccess.NONE);
        Assert.NotNull(options["responses"]!["200"]);
        CheckProxy(options);
    }

    private static IEnumerable<string> Pairs(JsonObject document, bool rendered)
    {
        var paths = document["paths"]!.AsObject();
        Assert.Equal(GatewayOperation.Paths.Order(), paths.Select(p => p.Key).Order());
        foreach (var path in GatewayOperation.Paths)
        foreach (var (name, value) in PathItem(document, path))
        {
            if (name is "summary" or "description" or "parameters" or "servers" || name.StartsWith("x-")) continue;
            Assert.Contains(name, new[] { "get", "post", "put", "patch", "delete", "options" });
            if (rendered) CheckProxy(value!.AsObject());
            yield return $"{name.ToUpperInvariant()} {path}";
        }
    }

    [Fact(DisplayName = "API-GW-SET")]
    public async Task ExactInventory()
    {
        var gateway = await GatewayFixture.Render("API-GW-SET");
        var rows = GatewayOperation.Products;
        var products = rows.Select(row => $"{row.Method} {row.PublicPath}").ToArray();
        Assert.Equal(69, products.Distinct().Count());
        Assert.Equal(51, GatewayOperation.Paths.Length);
        Assert.Equal(41, rows.Count(row => row.Access == GatewayAccess.Cognito));
        Assert.Equal(28, rows.Count(row => row.Access == GatewayAccess.NONE));
        Assert.Equal(rows.Select(row => row.Pair).Order(),
            RouteRegistry.Operations.Select(row => $"{row.Method} {row.Template}").Order());
        var original = PublicDocument();
        Assert.Equal(products.Order(), Pairs(original, rendered: false).Order());
        var all = products.Concat(GatewayOperation.Paths.Select(path => "OPTIONS " + path));
        Assert.Equal(all.Order(), Pairs(gateway, rendered: true).Order());
        foreach (var row in rows)
        {
            var method = row.Method.ToLowerInvariant();
            var actual = Assert.Single(RouteRegistry.Operations, r => r.Method == row.Method && r.Template == row.Template);
            Assert.Equal(row.Access, actual.Gateway);
            CheckSecurity(PathItem(original, row.PublicPath)[method]!.AsObject(), row.Access);
            CheckSecurity(PathItem(gateway, row.PublicPath)[method]!.AsObject(), row.Access);
        }
        foreach (var path in GatewayOperation.Paths)
            CheckSecurity(PathItem(gateway, path)["options"]!.AsObject(), GatewayAccess.NONE);
        new ApiContractTests().ResolvesAllReferencesAndChecksAllPublicSchemas();
        CheckComponents(original, gateway);
    }

    [Fact(DisplayName = "API-GW-STAGE")]
    public async Task DevelopStageAndAlias()
    {
        var gateway = await GatewayFixture.Render("API-GW-STAGE");
        Assert.Equal("restaurant-backend-api", (string?)gateway["info"]!["title"]);
        var first = gateway["servers"]![0]!;
        Assert.Equal("https://api.invalid/{basePath}", (string?)first["url"]);
        Assert.Equal("develop", (string?)first["variables"]!["basePath"]!["default"]);
        // Local evidence is the qualified integration URI. M8c checks the effective grant.
        Assert.Equal(120, Pairs(gateway, rendered: true).Count());
    }

    [Fact(DisplayName = "API-GW-AUTHORIZER")]
    public async Task HeaderIsBoundToOneCognitoPool()
    {
        var gateway = await GatewayFixture.Render("API-GW-AUTHORIZER");
        var scheme = gateway["components"]!["securitySchemes"]!["cognito_authorizer"]!;
        Assert.Equal("apiKey", (string?)scheme["type"]);
        Assert.Equal("header", (string?)scheme["in"]);
        Assert.Equal("Authorization", (string?)scheme["name"]);
        Assert.Equal("cognito_user_pools", (string?)scheme["x-amazon-apigateway-authtype"]);
        var authorizer = scheme["x-amazon-apigateway-authorizer"]!;
        Assert.Equal("cognito_user_pools", (string?)authorizer["type"]);
        Assert.Equal("arn:aws:cognito-idp:us-west-2:000000000000:userpool/us-west-2_example",
            (string?)Assert.Single(authorizer["providerARNs"]!.AsArray()));
        // The header scheme supplies the default identity source if the extension omits it.
        if (authorizer["identitySource"] is { } source)
            Assert.Equal("method.request.header.Authorization", source.GetValue<string>());
    }

    [Fact(DisplayName = "API-GW-POLICY")]
    public async Task EntireApiIsRestrictedToTesters() =>
        GatewayRendererTests.CheckPolicy(await GatewayFixture.Render("API-GW-POLICY"), GatewayFixture.Tester);

    [Fact(DisplayName = "API-GW-BINARY")]
    public async Task BinaryDownloadsExcludeCsv()
    {
        var gateway = await GatewayFixture.Render("API-GW-BINARY");
        var media = gateway["x-amazon-apigateway-binary-media-types"]!.AsArray();
        Assert.Equal(new[] { "application/pdf", "application/vnd.ms-excel" },
            media.Select(value => value!.GetValue<string>()).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("API-GW-4XX", "DEFAULT_4XX")]
    [InlineData("API-GW-5XX", "DEFAULT_5XX")]
    public async Task GatewayErrorsIncludeOrigin(string id, string error)
    {
        var gateway = await GatewayFixture.Render(id);
        var parameters = gateway["x-amazon-apigateway-gateway-responses"]![error]!["responseParameters"]!;
        Assert.Equal("'*'", (string?)parameters["gatewayresponse.header.Access-Control-Allow-Origin"]);
    }
}
