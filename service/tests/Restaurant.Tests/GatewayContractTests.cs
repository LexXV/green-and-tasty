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
        CheckRoute(rendered, id);
    }

    private static void CheckRoute(JsonObject rendered, string id)
    {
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
        // Only components reached by validated OPTIONS declarations may be new.
        // Never remove a public entry from the comparison, even when OPTIONS uses it.
        var used = new HashSet<(string Section, string Name)>();
        foreach (var path in GatewayOperation.Paths)
            CheckOptions(rendered, path, used);
        foreach (var (section, name) in used)
        {
            var existing = original["components"]![section]?.AsObject();
            if (existing?.ContainsKey(name) == true) continue;
            var entries = components[section]!.AsObject();
            entries.Remove(name);
            if (existing is null && entries.Count == 0) components.Remove(section);
        }
        Assert.True(JsonNode.DeepEquals(original["components"], components),
            "Gateway must preserve public components and all referenced schemas.");
    }

    [Theory]
    [MemberData(nameof(OptionsCases))]
    public async Task DeclaresUnauthenticatedOptions(string id)
    {
        var gateway = await GatewayFixture.Render(id);
        var path = GatewayOperation.Paths.Single(p => id == "API-GW-OPTIONS-" + GatewayOperation.PathId(p));
        CheckOptions(gateway, path);
    }

    private static void CheckOptions(JsonObject gateway, string path,
        HashSet<(string Section, string Name)>? used = null)
    {
        var item = PathItem(gateway, path);
        var options = item["options"]!.AsObject();
        CheckSecurity(options, GatewayAccess.NONE);
        CheckEffectivePathParameters(gateway, path, item, options);
        CheckOptionsResponse(gateway, options["responses"]!["200"]);
        CheckRenderedReferences(gateway, options, used);
        CheckProxy(options);
    }

    private static void CheckEffectivePathParameters(JsonObject gateway, string path, JsonObject item, JsonObject options)
    {
        // Operation-level parameters override the same (in, name) on the Path Item.
        var effective = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        foreach (var scope in new[] { item, options })
        {
            if (!scope.TryGetPropertyValue("parameters", out var parameters)) continue;
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in Assert.IsType<JsonArray>(parameters))
            {
                var parameter = Resolve(gateway, entry);
                if ((string?)parameter["in"] != "path") continue;
                var name = parameter["name"]!.GetValue<string>();
                Assert.True(names.Add(name), $"Duplicate path parameter {name} on {path}.");
                effective[name] = parameter;
            }
        }

        var expected = Regex.Matches(path, @"\{([^}]+)\}").Select(m => m.Groups[1].Value);
        Assert.Equal(expected.Order(StringComparer.Ordinal), effective.Keys.Order(StringComparer.Ordinal));
        foreach (var (name, parameter) in effective)
        {
            var schema = Resolve(gateway, parameter["schema"]);
            Assert.True((bool?)parameter["required"] == true && (string?)schema["type"] == "string",
                $"Expected required string path parameter {name} on {path}.");
        }
    }

    private static JsonObject Resolve(JsonObject gateway, JsonNode? node,
        HashSet<(string Section, string Name)>? used = null)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var item = Assert.IsType<JsonObject>(node);
        while (item.TryGetPropertyValue("$ref", out var reference))
        {
            Assert.Single(item);
            Assert.True(reference?.GetValueKind() == System.Text.Json.JsonValueKind.String);
            var pointer = Uri.UnescapeDataString(reference!.GetValue<string>());
            Assert.StartsWith("#/", pointer);
            Assert.True(seen.Add(pointer), $"Cyclic OPTIONS reference {pointer}.");
            var parts = pointer[2..].Split('/');
            JsonNode? target = gateway;
            for (var i = 0; i < parts.Length; i++)
            {
                Assert.DoesNotMatch("~(?![01])", parts[i]);
                var key = parts[i] = parts[i].Replace("~1", "/").Replace("~0", "~");
                target = target switch
                {
                    JsonObject obj => obj[key],
                    JsonArray array when int.TryParse(key, out var index) && index >= 0 && index < array.Count
                        => array[index],
                    _ => null
                };
                Assert.True(target != null, $"Missing rendered reference {pointer}.");
            }
            item = Assert.IsType<JsonObject>(target);
            if (parts is ["components", var section, var name, ..]) used?.Add((section, name));
        }
        return item;
    }

    private static void CheckRenderedReferences(JsonObject gateway, JsonObject options,
        HashSet<(string Section, string Name)>? used)
    {
        // A recursive schema can revisit a resolved object. Resolve rejects bare reference cycles.
        var visited = new HashSet<JsonObject>(ReferenceEqualityComparer.Instance);
        void Visit(JsonNode? node)
        {
            if (node is JsonArray array)
                foreach (var child in array) Visit(child);
            if (node is not JsonObject obj) return;
            var resolved = obj.ContainsKey("$ref") ? Resolve(gateway, obj, used) : obj;
            if (!visited.Add(resolved)) return;
            foreach (var child in resolved) Visit(child.Value);
        }
        Visit(options);
    }

    private static void CheckOptionsResponse(JsonObject gateway, JsonNode? response)
    {
        var item = Resolve(gateway, response);
        Assert.True(item["description"]?.GetValueKind() == System.Text.Json.JsonValueKind.String,
            "Expected an OPTIONS response with a string description.");
        foreach (var (name, value) in item)
        {
            if (name == "description" || name.StartsWith("x-", StringComparison.Ordinal)) continue;
            Assert.Contains(name, new[] { "headers", "content", "links" });
            Assert.IsType<JsonObject>(value);
        }
    }

    private static JsonObject ResponseFixture() => JsonNode.Parse("""
        {
          "components": { "responses": {
            "ok": { "$ref": "#/components/responses/a~1b~0c" },
            "a/b~c": { "description": "OK" },
            "bad": false,
            "loop": { "$ref": "#/components/responses/loop" }
          }}
        }
        """)!.AsObject();

    [Fact]
    public void R18ResponseValid()
    {
        CheckOptionsResponse(new JsonObject(), new JsonObject { ["description"] = "Preflight" });
        CheckOptionsResponse(ResponseFixture(), new JsonObject { ["$ref"] = "#/components/responses/ok" });
    }

    [Fact]
    public void R18ResponseRejects()
    {
        void Reject(JsonNode? response) =>
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckOptionsResponse(ResponseFixture(), response));
        Reject(true);
        Reject(null);
        Reject(new JsonObject());
        Reject(new JsonObject { ["description"] = 200 });
        Reject(new JsonObject { ["description"] = "wrong target", ["type"] = "string" });
        foreach (var target in new[] { "missing", "bad", "loop" })
            Reject(new JsonObject { ["$ref"] = "#/components/responses/" + target });
        Reject(new JsonObject { ["$ref"] = "other.json#/components/responses/ok" });
    }

    // Exercise both Pairs branches before a renderer is available.
    private static JsonObject InventoryFixture(bool rendered, bool referenced)
    {
        var document = PublicDocument();
        if (rendered)
        {
            foreach (var path in GatewayOperation.Paths)
            {
                var item = PathItem(document, path);
                item.Add("options", new JsonObject());
                foreach (var method in new[] { "get", "post", "put", "patch", "delete", "options" })
                    if (item[method] is JsonObject operation)
                        operation[Integration] = new JsonObject
                        {
                            ["type"] = "aws_proxy", ["httpMethod"] = "POST", ["uri"] = InvokeUri
                        };
            }
        }
        if (referenced)
        {
            document["x-original"] = document["paths"]!["/register"]!.DeepClone();
            document["paths"]!["/register"] = new JsonObject { ["$ref"] = "#/x-original" };
        }
        return document;
    }

    [Fact]
    public void R18InventoryValid()
    {
        foreach (var rendered in new[] { false, true })
        foreach (var referenced in new[] { false, true })
        {
            var document = InventoryFixture(rendered, referenced);
            PathItem(document, "/register")["x-note"] = "metadata";
            Assert.Equal(rendered ? 120 : 69, Pairs(document, rendered).Count());
        }
    }

    [Fact]
    public void R18InventoryRejects()
    {
        foreach (var rendered in new[] { false, true })
        foreach (var referenced in new[] { false, true })
        {
            var document = InventoryFixture(rendered, referenced);
            PathItem(document, "/register").Add("x-amazon-apigateway-any-method", new JsonObject
            {
                ["security"] = new JsonArray(),
                [Integration] = new JsonObject { ["type"] = "mock" }
            });
            var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => { _ = Pairs(document, rendered).ToArray(); });
            Assert.Contains("Undeclared ANY method on /register.", failure.Message);
        }
    }

    private static IEnumerable<string> Pairs(JsonObject document, bool rendered)
    {
        var paths = document["paths"]!.AsObject();
        Assert.Equal(GatewayOperation.Paths.Order(), paths.Select(p => p.Key).Order());
        foreach (var path in GatewayOperation.Paths)
        foreach (var (name, value) in PathItem(document, path))
        {
            Assert.False(name.Equals("x-amazon-apigateway-any-method", StringComparison.OrdinalIgnoreCase),
                $"Undeclared ANY method on {path}.");
            if (name is "summary" or "description" or "parameters" or "servers" ||
                name.StartsWith("x-", StringComparison.Ordinal)) continue;
            Assert.Contains(name, new[] { "get", "post", "put", "patch", "delete", "options" });
            if (rendered) CheckProxy(value!.AsObject());
            yield return $"{name.ToUpperInvariant()} {path}";
        }
    }

    [Fact(DisplayName = "API-GW-SET")]
    public async Task ExactInventory()
    {
        var gateway = await GatewayFixture.Render("API-GW-SET");
        CheckInventory(gateway);
    }

    private static void CheckInventory(JsonObject gateway)
    {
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

    // Exercise the same OPTIONS, SET and ROUTE assertions before the renderer exists.
    private static void CheckOptionsFixture(Action<JsonObject, JsonObject> configure)
    {
        const string path = "/locations/{id}/tables/all";
        var gateway = InventoryFixture(rendered: true, referenced: false);
        foreach (var template in GatewayOperation.Paths)
        {
            var options = PathItem(gateway, template)["options"]!.AsObject();
            options["security"] = new JsonArray();
            options["responses"] = JsonNode.Parse("""{"200":{"description":"Preflight"}}""");
        }
        configure(gateway, PathItem(gateway, path)["options"]!.AsObject());
        CheckOptions(gateway, path);
        CheckInventory(gateway);
        var row = GatewayOperation.Products.Single(r => r.Method == "GET" && r.PublicPath == path);
        CheckRoute(gateway, "API-GW-ROUTE-" + row.Suffix);
    }

    [Fact]
    public void R19ReferencedResponseValid() => CheckOptionsFixture((gateway, options) =>
    {
        gateway["components"]!["responses"]!["Preflight"] = new JsonObject { ["description"] = "Preflight" };
        options["responses"]!["200"] = new JsonObject { ["$ref"] = "#/components/responses/Preflight" };
    });

    [Fact]
    public void R19NestedReferenceRejects()
    {
        var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckOptionsFixture((_, options) =>
        {
            options["responses"]!["200"]!["content"] = JsonNode.Parse("""
                {"application/json":{"schema":{"$ref":"#/components/schemas/Missing"}}}
                """);
        }));
        Assert.Contains("#/components/schemas/Missing", failure.Message);
    }

    [Fact]
    public void R19ParameterOverrideValid() => CheckOptionsFixture((_, options) =>
    {
        options["parameters"] = JsonNode.Parse("""[{"$ref":"#/components/parameters/IdPath"}]""");
    });

    [Fact]
    public void R19ParameterOverrideRejects()
    {
        var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckOptionsFixture((_, options) =>
        {
            options["parameters"] = JsonNode.Parse("""
                [{"name":"id","in":"path","required":false,"schema":{"type":"integer"}}]
                """);
        }));
        Assert.Contains("Expected required string path parameter id", failure.Message);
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
    public async Task EntireApiIsRestrictedToTesters()
    {
        const string id = "API-GW-POLICY";
        GatewayRendererTests.CheckPolicy(await GatewayFixture.Render(id), GatewayFixture.Tester);
        var inputs = new[] { GatewayFixture.Tester, "2001:0db8:0000:0000:0000:0000:0000:0000/64" };
        var multiple = await GatewayFixture.Render(id, System.Text.Json.JsonSerializer.Serialize(inputs));
        GatewayRendererTests.CheckPolicy(multiple, inputs);
    }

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
