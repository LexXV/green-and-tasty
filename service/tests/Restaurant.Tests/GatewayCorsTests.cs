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

    private static async Task CheckPreflight(string id, string path)
    {
        var routes = RecordAllProducts();
        var methods = GatewayOperation.Products.Where(row => row.PublicPath == path).Select(row => row.Method).ToArray();
        var request = RecordingRoutes.Request("OPTIONS", ConcretePath(path));
        request.Headers["Origin"] = Origin;
        request.Headers["Access-Control-Request-Method"] = methods[0];
        request.Headers["Access-Control-Request-Headers"] = "Authorization, Content-Type";

        var response = await RecordingRoutes.Invoke(routes.CreateFunction(), request);
        Assert.Empty(routes.Calls);
        Assert.True(response.StatusCode == 200, $"{id} OPTIONS {request.Path} expected 200, received {response.StatusCode}.");
        CheckOrigin(id, response);
        var headers = Tokens(response, "Access-Control-Allow-Headers");
        Assert.Contains("Authorization", headers, StringComparer.OrdinalIgnoreCase);
        Assert.Contains("Content-Type", headers, StringComparer.OrdinalIgnoreCase);
        var allowed = Tokens(response, "Access-Control-Allow-Methods");
        foreach (var method in methods) Assert.Contains(method, allowed);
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

    private static void CheckContent(APIGatewayProxyResponse response, int status, string media)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(media, MediaTypeHeaderValue.Parse(Assert.Single(HeaderValues(response, "Content-Type"))).MediaType);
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
        CheckContent(response, 200, media);
        var disposition = ContentDispositionHeaderValue.Parse(Assert.Single(HeaderValues(response, "Content-Disposition")));
        Assert.Equal("attachment", disposition.DispositionType);
        Assert.Equal(filename, disposition.FileName?.Trim('"'));
        Assert.Equal(binary, response.IsBase64Encoded);
        if (binary) Assert.Equal(bytes, Convert.FromBase64String(response.Body));
        else Assert.Equal(csv, response.Body);
        CheckOrigin(id, response);
        Assert.Contains("Content-Disposition", Tokens(response, "Access-Control-Expose-Headers"),
            StringComparer.OrdinalIgnoreCase);
    }
}
