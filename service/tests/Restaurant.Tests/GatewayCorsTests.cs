using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Amazon.Lambda.APIGatewayEvents;
using APIHandler;

namespace Restaurant.Tests;

public class GatewayCorsTests
{
    private const string Origin = "https://browser.example.invalid";
    private const string Register = "API-GW-PREFLIGHT-REGISTER";

    [Fact(DisplayName = Register)]
    [Trait("CaseId", Register)]
    public Task RegistrationPreflight() => CheckPreflight(Register, "/register");

    public static IEnumerable<object[]> OtherPaths => GatewayOperation.Paths
        .Where(path => path != "/register")
        .Select(path => new object[] { "API-GW-PREFLIGHT-" + GatewayOperation.PathId(path), path });

    [Theory]
    [MemberData(nameof(OtherPaths))]
    public Task BrowserPreflight(string id, string path) => CheckPreflight(id, path);

    private static string ConcretePath(string path) => Regex.Replace(path, @"\{([^}]+)\}", match =>
        match.Groups[1].Value switch
        {
            "id" when path.StartsWith("/locations/") => "L",
            "id" when path.StartsWith("/dishes/") => "D",
            "id" when path.StartsWith("/tables/") => "T4",
            "id" when path.StartsWith("/notifications/") => "N",
            "id" => "C",
            "userId" => "W",
            "dishId" => "D",
            "reservationId" => "R",
            "guestSessionId" => "J",
            "groupReservationId" => "G",
            "token" => "invite",
            _ => throw new ArgumentException($"Unknown route parameter in {path}.")
        });

    private static RecordingRoutes RecordAllProducts()
    {
        var routes = new RecordingRoutes();
        foreach (var row in GatewayOperation.Products) routes.Register(row.Pair);
        return routes;
    }

    private static async Task CheckPreflight(string id, string path,
        Func<APIGatewayProxyRequest, APIGatewayProxyResponse>? fixture = null)
    {
        var methods = GatewayOperation.Products.Where(row => row.PublicPath == path).Select(row => row.Method).ToArray();
        var probes = new List<(RecordingRoutes Routes, APIGatewayProxyRequest Request, APIGatewayProxyResponse Response)>();
        foreach (var requestedMethod in methods)
        {
            var routes = RecordAllProducts();
            var request = RecordingRoutes.Request("OPTIONS", ConcretePath(path));
            request.Headers["Origin"] = Origin;
            request.Headers["Access-Control-Request-Method"] = requestedMethod;
            request.Headers["Access-Control-Request-Headers"] = "Authorization, Content-Type";
            // A conforming FunctionHandler can complete OPTIONS before it calls dispatch.
            var response = fixture is null
                ? await RecordingRoutes.Invoke(routes.CreateFunction(), request)
                : fixture(request);
            probes.Add((routes, request, response));
        }

        Assert.NotEmpty(probes);
        foreach (var (routes, request, response) in probes)
        {
            Assert.Empty(routes.Calls);
            Assert.True(response.StatusCode == 200, $"{id} OPTIONS {request.Path} expected 200, received {response.StatusCode}.");
            CheckOrigin(id, response);
            var headers = Tokens(response, "Access-Control-Allow-Headers");
            Assert.Contains("Authorization", headers, StringComparer.OrdinalIgnoreCase);
            Assert.Contains("Content-Type", headers, StringComparer.OrdinalIgnoreCase);
            var allowed = Tokens(response, "Access-Control-Allow-Methods");
            foreach (var method in methods) Assert.Contains(method, allowed);
        }
    }

    private static APIGatewayProxyResponse PreflightFixture(int status, string methods) => new()
    {
        StatusCode = status,
        Headers = new Dictionary<string, string>
        {
            ["Access-Control-Allow-Origin"] = "*",
            ["Access-Control-Allow-Headers"] = "Authorization, Content-Type",
            ["Access-Control-Allow-Methods"] = methods
        }
    };

    [Fact]
    public async Task R18PreflightValid()
    {
        var seen = new HashSet<(string Path, string Method)>();
        var requests = new HashSet<APIGatewayProxyRequest>(ReferenceEqualityComparer.Instance);
        foreach (var path in GatewayOperation.Paths)
        {
            await CheckPreflight("probe", path, request =>
            {
                Assert.True(requests.Add(request), "Request reused across preflights.");
                Assert.Equal("OPTIONS", request.HttpMethod);
                Assert.Equal(ConcretePath(path), request.Path);
                Assert.False(request.Headers.ContainsKey("Authorization"));
                Assert.Equal(Origin, request.Headers["Origin"]);
                Assert.Equal("Authorization, Content-Type", request.Headers["Access-Control-Request-Headers"]);
                Assert.True(seen.Add((path, request.Headers["Access-Control-Request-Method"])), "Duplicate preflight.");
                return PreflightFixture(200, "POST, GET, DELETE, PUT, PATCH");
            });
        }
        Assert.Equal(69, seen.Count);
        Assert.Equal(12, seen.GroupBy(pair => pair.Path).Count(group => group.Count() > 1));
        foreach (var row in GatewayOperation.Products) Assert.Contains((row.PublicPath, row.Method), seen);
        foreach (var method in new[] { "POST", "GET", "DELETE", "PUT" }) Assert.Contains(("/reservations", method), seen);
        Assert.Contains(("/reservations/{reservationId}/status", "PATCH"), seen);
    }

    [Fact]
    public async Task R18PreflightRejects()
    {
        var requested = new List<string>();
        var error = await Assert.ThrowsAnyAsync<Xunit.Sdk.XunitException>(() =>
            CheckPreflight("probe", "/reservations", request =>
            {
                var method = request.Headers["Access-Control-Request-Method"];
                requested.Add(method);
                return PreflightFixture(method == "GET" ? 403 : 200, "POST, GET, DELETE, PUT");
            }));
        Assert.Contains("probe OPTIONS /reservations expected 200, received 403.", error.Message);
        Assert.Equal(new[] { "DELETE", "GET", "POST", "PUT" }, requested.Order(StringComparer.Ordinal));
    }

    private static IEnumerable<string> HeaderValues(APIGatewayProxyResponse response, string name)
    {
        if (response.Headers != null)
            foreach (var (key, value) in response.Headers)
                if (key.Equals(name, StringComparison.OrdinalIgnoreCase)) yield return value;
        if (response.MultiValueHeaders != null)
            foreach (var (key, values) in response.MultiValueHeaders)
                if (key.Equals(name, StringComparison.OrdinalIgnoreCase))
                    foreach (var value in values) yield return value;
    }

    private static string[] Tokens(APIGatewayProxyResponse response, string name) =>
        HeaderValues(response, name).SelectMany(value =>
            value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).ToArray();

    private static void CheckOrigin(string id, APIGatewayProxyResponse response)
    {
        var origins = HeaderValues(response, "Access-Control-Allow-Origin").ToArray();
        Assert.True(origins is ["*"], $"{id} expected Access-Control-Allow-Origin *, received [{string.Join(", ", origins)}].");
    }

    private static MediaTypeHeaderValue CheckContent(APIGatewayProxyResponse response, int status, string media)
    {
        Assert.Equal(status, response.StatusCode);
        var raw = Assert.Single(HeaderValues(response, "Content-Type"));
        Assert.True(MediaTypeHeaderValue.TryParse(raw, out var type), "Invalid Content-Type.");
        Assert.Equal(media, type!.MediaType);
        return type!;
    }

    // Product fixtures deliberately supply no CORS headers. Only the Lambda
    // boundary can satisfy the browser's origin and exposed-header checks.
    private static APIGatewayProxyResponse Success(string media, string body, bool binary = false) => new()
    {
        StatusCode = 200, Body = body, IsBase64Encoded = binary,
        Headers = new Dictionary<string, string> { ["Content-Type"] = media }
    };

    [Fact(DisplayName = "API-GW-PROXY-SUCCESS")]
    public async Task CatalogSuccess()
    {
        const string body = "[ ]";
        var routes = new RecordingRoutes();
        routes.Register("GET /dishes", _ => Success("application/json", body));
        var request = RecordingRoutes.Request("GET", "/dishes");
        request.Headers["Origin"] = Origin;
        var response = await RecordingRoutes.Invoke(routes.CreateFunction(), request);
        Assert.Single(routes.Calls);
        CheckContent(response, 200, "application/json");
        Assert.False(response.IsBase64Encoded);
        Assert.Equal(body, response.Body);
        CheckOrigin("API-GW-PROXY-SUCCESS", response);
    }

    [Theory]
    [InlineData("API-GW-PROXY-404", "/missing", 404, "Not Found")]
    [InlineData("API-GW-PROXY-DOMAIN", "/locations/L", 404, "Missing location L")]
    [InlineData("API-GW-PROXY-500", "/locations", 500, "Internal server error")]
    public async Task ErrorResponses(string id, string path, int status, string message)
    {
        const string marker = "unexpected-private-fixture";
        var routes = path == "/missing" ? RecordAllProducts() : new RecordingRoutes();
        if (path == "/locations/L")
            routes.Register("GET /locations/{id}", _ => throw new DomainException(404, "Missing location L"));
        if (path == "/locations")
            routes.Register("GET /locations", _ => throw new InvalidOperationException(marker));

        var request = RecordingRoutes.Request("GET", path);
        request.Headers["Origin"] = Origin;
        var response = await RecordingRoutes.Invoke(routes.CreateFunction(), request);
        if (path == "/missing") Assert.Empty(routes.Calls);
        else Assert.Single(routes.Calls);
        CheckContent(response, status, "application/json");
        Assert.False(response.IsBase64Encoded);
        using var json = JsonDocument.Parse(response.Body);
        var error = Assert.Single(json.RootElement.EnumerateObject());
        Assert.Equal("error", error.Name);
        Assert.Equal(message, error.Value.GetString());
        var serialized = JsonSerializer.Serialize(response);
        Assert.DoesNotContain(marker, serialized);
        Assert.DoesNotContain(nameof(InvalidOperationException), serialized);
        CheckOrigin(id, response);
    }

    [Theory]
    [InlineData("API-GW-PROXY-CSV", "csv", "text/csv", "csv")]
    [InlineData("API-GW-PROXY-PDF", "pdf", "application/pdf", "pdf")]
    [InlineData("API-GW-PROXY-XLS", "excel", "application/vnd.ms-excel", "xls")]
    public async Task Download(string id, string format, string media, string extension)
    {
        const string csv = "Location,Revenue\r\nCafé,80.00\r\n";
        byte[] bytes = format switch
        {
            "csv" => Encoding.UTF8.GetBytes(csv),
            "pdf" => "%PDF-1.4\n% fixture\n%%EOF\n"u8.ToArray(),
            _ => [0x09, 0x00, 0x04, 0x00, 0x02, 0x00, 0x10, 0x00, 0x0A, 0x00, 0x00, 0x00]
        };
        var filename = $"report_2030-12-01-2030-12-07.{extension}";
        var binary = format != "csv";
        var routes = new RecordingRoutes();
        routes.Register("GET /reports/download", _ =>
        {
            var file = Success(media, binary ? Convert.ToBase64String(bytes) : csv, binary);
            file.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";
            return file;
        });
        var request = RecordingRoutes.Request("GET", "/reports/download", "C");
        request.Headers["Origin"] = Origin;
        request.Headers["Accept"] = $"{media}, */*";
        request.QueryStringParameters = new Dictionary<string, string> { ["locationId"] = "L", ["format"] = format };

        var response = await RecordingRoutes.Invoke(routes.CreateFunction(), request);
        var call = Assert.Single(routes.Calls);
        Assert.Equal("C", call.Request.RequestContext.Authorizer.Claims["sub"]);
        Assert.Equal(format, call.Request.QueryStringParameters["format"]);
        Assert.Equal("L", call.Request.QueryStringParameters["locationId"]);
        CheckDownloadMetadata(response, filename, media);
        Assert.Equal(binary, response.IsBase64Encoded);
        if (binary) Assert.Equal(bytes, Convert.FromBase64String(response.Body));
        else Assert.Equal(csv, response.Body);
        CheckOrigin(id, response);
        Assert.Contains("Content-Disposition", Tokens(response, "Access-Control-Expose-Headers"),
            StringComparer.OrdinalIgnoreCase);
    }

    private static void CheckDownloadMetadata(APIGatewayProxyResponse response, string filename, string media)
    {
        var type = CheckContent(response, 200, media);
        var charsets = type.Parameters.Where(p => p.Name.Equals("charset", StringComparison.OrdinalIgnoreCase));
        if (charsets.Any())
        {
            var charset = Assert.Single(charsets).Value?.Trim('"');
            if (media == "text/csv") Assert.Equal("utf-8", charset, ignoreCase: true);
        }

        var raw = Assert.Single(HeaderValues(response, "Content-Disposition"));
        Assert.True(ContentDispositionHeaderValue.TryParse(raw, out var disposition), "Invalid Content-Disposition.");
        Assert.Equal("attachment", disposition!.DispositionType);
        Assert.Single(disposition.Parameters, p => p.Name.Equals("filename", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(filename, disposition.FileName?.Trim('"'));
        var extended = disposition.Parameters.Where(p => p.Name.Equals("filename*", StringComparison.OrdinalIgnoreCase));
        if (extended.Any())
        {
            var value = Assert.Single(extended).Value;
            Assert.Matches(@"^[^']+'[A-Za-z0-9-]*'(?:[A-Za-z0-9!#$&+.^_|~-]|%[0-9a-fA-F]{2})+$", value ?? "");
            Assert.Equal(filename, disposition.FileNameStar);
        }
    }

    private static void DownloadFixture(string extension, string media, string typeSuffix, string dispositionSuffix)
    {
        var filename = $"report_2030-12-01-2030-12-07.{extension}";
        var file = Success(media + typeSuffix, "Café");
        file.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"{dispositionSuffix}";
        CheckDownloadMetadata(file, filename, media);
    }

    private static readonly (string Extension, string Media)[] MediaFixtures =
    [
        ("csv", "text/csv"), ("pdf", "application/pdf"), ("xls", "application/vnd.ms-excel")
    ];

    [Fact]
    public void R18DownloadValid()
    {
        foreach (var (extension, media) in MediaFixtures)
        {
            DownloadFixture(extension, media, "", "");
            DownloadFixture(extension, media, "", $"; filename*=UTF-8''report%5F2030-12-01-2030-12-07.{extension}");
        }
        DownloadFixture("csv", "text/csv", "; charset=utf-8", "");
        DownloadFixture("csv", "text/csv", "; charset=\"UTF-8\"", "");
    }

    [Fact]
    public void R18DownloadRejects()
    {
        foreach (var suffix in new[] { "; charset=utf-16", "; charset=utf-8; CHARSET=utf-16" })
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => DownloadFixture("csv", "text/csv", suffix, ""));

        foreach (var (extension, media) in MediaFixtures)
        {
            var match = $"; filename*=UTF-8''report_2030-12-01-2030-12-07.{extension}";
            foreach (var suffix in new[]
            {
                "; filename*=UTF-8''other", "; filename*=UTF-8''%ZZ", "; filename*=oops",
                match + "; FILENAME*=UTF-8''other", "; FILENAME=other"
            })
                Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => DownloadFixture(extension, media, "", suffix));
        }
    }
}
