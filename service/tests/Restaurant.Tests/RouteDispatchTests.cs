using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Moq;

namespace Restaurant.Tests;

public class RouteDispatchTests
{
    [Fact]
    [Trait("CaseId", "API-DISPATCH-LITERAL")]
    public async Task ComposedFunctionRoutesKnownLiteral()
    {
        _ = new APIHandler.Function(); // Production composition stays lazy without AWS settings.
        var fixture = new DishFixture();
        var response = await fixture.Invoke(RecordingRoutes.Request("GET", "/dishes/popular"));

        Assert.Equal(200, response.StatusCode);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        Assert.False(response.IsBase64Encoded);
        using var document = JsonDocument.Parse(response.Body);
        Assert.Equal(JsonValueKind.Array, document.RootElement.ValueKind);
        var dishes = document.RootElement.EnumerateArray().ToArray();
        Assert.All(dishes, AssertDishListItem);
        Assert.Equal(DishFixture.Catalog.Select(d => d.Id), dishes.Select(d => d.GetProperty("id").GetString()));
        fixture.Effects();
    }

    private static void AssertDishListItem(JsonElement dish)
    {
        string[] strings = ["id", "name", "description", "dishType", "weight", "calories", "proteins",
            "Fats", "carbohydrates", "vitamins", "state"];
        Assert.Equal(JsonValueKind.Object, dish.ValueKind);
        Assert.Equal(strings.Append("price").Append("imageUrl").Order(), dish.EnumerateObject().Select(p => p.Name).Order());
        foreach (var name in strings) Assert.Equal(JsonValueKind.String, dish.GetProperty(name).ValueKind);
        Assert.Equal(JsonValueKind.Number, dish.GetProperty("price").ValueKind);
        Assert.True(dish.GetProperty("imageUrl").ValueKind is JsonValueKind.Null or JsonValueKind.String);
        Assert.Contains(dish.GetProperty("dishType").GetString(), new[] { "Appetizer", "Main course", "Dessert", "Unknown" });
        Assert.Contains(dish.GetProperty("state").GetString(), new[] { "On stop", "Available", "Out of stock", "Unknown" });
    }

    [Fact]
    [Trait("CaseId", "API-DISPATCH-LITERAL")]
    public async Task LiteralWinsEvenWhenParameterCandidateIsRegisteredFirst()
    {
        var fixture = new RecordingRoutes();
        fixture.Register("GET /dishes/{id}");
        fixture.Register("GET /dishes/popular");
        var function = fixture.CreateFunction(allowEmptyScaffold: true);

        var response = await RecordingRoutes.Invoke(function, RecordingRoutes.Request("GET", "/dishes/popular"));

        Assert.Equal(200, response.StatusCode);
        Assert.Equal("GET /dishes/popular", Assert.Single(fixture.Calls).Operation);
    }

    [Theory]
    [InlineData("API-DISPATCH-METHOD", "get", "/dishes/popular")]
    [InlineData("API-DISPATCH-TRAILING", "GET", "/dishes/popular///")]
    public async Task NormalizedRequestReachesPopularOnce(string caseId, string method, string path)
    {
        var fixture = new RecordingRoutes();
        fixture.Register("GET /dishes/{id}");
        fixture.Register("GET /dishes/popular");
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), RecordingRoutes.Request(method, path));
        Assert.True(response.StatusCode == 200, caseId);
        Assert.Equal("GET /dishes/popular", Assert.Single(fixture.Calls).Operation);
    }

    [Theory]
    [InlineData("API-DISPATCH-CAPTURE", "GET /dishes/{id}", "/dishes/salad", null, "id", "salad")]
    [InlineData("API-MAP-LOCATION-DISH", "DELETE /locations/{locationId}/dishes/{dishId}", "/locations/L/dishes/salad", "W", "locationId", "L")]
    [InlineData("API-MAP-LOCATION-TABLES", "GET /locations/{locationId}/tables/all", "/locations/L/tables/all", "W", "locationId", "L")]
    public async Task CapturesRegistryParameterNames(string caseId, string operation, string path, string? account, string key, string value)
    {
        var fixture = new RecordingRoutes();
        fixture.Register(operation);
        var request = RecordingRoutes.Request(operation.Split(' ')[0], path, account);
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), request);
        Assert.True(response.StatusCode == 200, caseId);
        var call = Assert.Single(fixture.Calls);
        Assert.Equal(operation, call.Operation);
        var expected = new Dictionary<string, string> { [key] = value };
        if (operation.Contains("{dishId}")) expected.Add("dishId", "salad");
        Assert.Equal(expected.OrderBy(p => p.Key), call.Request.PathParameters.OrderBy(p => p.Key));
    }

    [Theory]
    [InlineData("API-DISPATCH-CASE", "GET", "/Dishes/salad", null)]
    [InlineData("API-DISPATCH-EMPTY", "DELETE", "/locations//dishes/salad", "W")]
    [InlineData("API-DISPATCH-EXTRA", "GET", "/dishes/salad/extra", null)]
    [InlineData("API-DISPATCH-WRONG-METHOD", "PATCH", "/dishes/popular", null)]
    public async Task UnmatchedPairReturnsJson404WithoutCallingAnyCandidate(string caseId, string method, string path, string? account)
    {
        var fixture = new RecordingRoutes();
        fixture.Register("GET /dishes/{id}");
        fixture.Register("GET /dishes/popular");
        fixture.Register("DELETE /locations/{locationId}/dishes/{dishId}");
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), RecordingRoutes.Request(method, path, account));
        Assert.True(response.StatusCode == 404, caseId);
        ApiHandlerTests.AssertUnknownResponse(response);
        Assert.Empty(fixture.Calls);
    }

    [Fact]
    [Trait("CaseId", "API-DISPATCH-QUERY")]
    public async Task PreservesTheProxyQueryMap()
    {
        var fixture = new RecordingRoutes();
        fixture.Register("GET /dishes");
        var request = RecordingRoutes.Request("GET", "/dishes");
        request.QueryStringParameters = new Dictionary<string, string> { ["dishType"] = "MainCourse", ["sortBy"] = "PriceAscending" };
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), request);
        Assert.Equal(200, response.StatusCode);
        var query = Assert.Single(fixture.Calls).Request.QueryStringParameters;
        Assert.Equal(2, query.Count);
        Assert.Equal("MainCourse", query["dishType"]);
        Assert.Equal("PriceAscending", query["sortBy"]);
    }

    [Fact]
    [Trait("CaseId", "API-DISPATCH-BODY")]
    public async Task PreservesRawGuestSessionBody()
    {
        const string body = """{ "groupReservationId": "G", "guestName":"Guest One" }""";
        var fixture = new RecordingRoutes();
        fixture.Register("POST /guest/sessions");
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), RecordingRoutes.Request("POST", "/guest/sessions", body: body));
        Assert.Equal(200, response.StatusCode);
        Assert.Equal(body, Assert.Single(fixture.Calls).Request.Body);
    }

    [Fact]
    [Trait("CaseId", "API-DISPATCH-ISOLATION")]
    public async Task SecondInvocationHasOnlyItsOwnInputs()
    {
        var fixture = new RecordingRoutes();
        fixture.Register("PUT /locations/{id}");
        fixture.Register("GET /locations");
        var function = fixture.CreateFunction();
        var first = RecordingRoutes.Request("PUT", "/locations/L", "C", """{"address":"Test Hall","description":"Test","averageOccupancy":"25%"}""");
        first.QueryStringParameters = new Dictionary<string, string> { ["probe"] = "first" };
        var second = RecordingRoutes.Request("GET", "/locations");

        Assert.Equal(200, (await RecordingRoutes.Invoke(function, first)).StatusCode);
        Assert.Equal(200, (await RecordingRoutes.Invoke(function, second)).StatusCode);
        Assert.Equal(2, fixture.Calls.Count);
        var firstCall = fixture.Calls[0];
        Assert.Equal("L", firstCall.Request.PathParameters["id"]);
        Assert.Equal("C", firstCall.Request.RequestContext.Authorizer.Claims["sub"]);
        var secondCall = fixture.Calls[1];
        Assert.Equal("GET /locations", secondCall.Operation);
        Assert.Equal("/locations", secondCall.Request.Path);
        Assert.Empty(secondCall.Request.PathParameters ?? new Dictionary<string, string>());
        Assert.Empty(secondCall.Request.QueryStringParameters ?? new Dictionary<string, string>());
        Assert.Empty(secondCall.Request.Headers ?? new Dictionary<string, string>());
        Assert.True(secondCall.Request.RequestContext?.Authorizer?.Claims?.Count is null or 0);
        Assert.Null(secondCall.Request.Body);
        Assert.Null(secondCall.BoundBody);
    }

    [Theory]
    [InlineData("API-CREDENTIAL-CUSTOMER", "GET /me", "/me", "C")]
    [InlineData("API-CREDENTIAL-GUEST", "GET /guest/sessions/{guestSessionId}/menu", "/guest/sessions/J/menu", "J")]
    [InlineData("API-CREDENTIAL-OWNER", "GET /guest/groups/{groupReservationId}/sessions", "/guest/groups/G/sessions", "C")]
    public async Task ForwardsOnlyTheActorsCredential(string caseId, string operation, string path, string actor)
    {
        var fixture = new RecordingRoutes();
        fixture.Register(operation);
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), RecordingRoutes.Request("GET", path, actor));
        Assert.True(response.StatusCode == 200, caseId);
        var received = Assert.Single(fixture.Calls).Request;
        if (actor == "J")
        {
            Assert.Equal("Bearer " + RecordingRoutes.GuestToken, received.Headers["Authorization"]);
            Assert.True(received.RequestContext?.Authorizer?.Claims?.Count is null or 0);
            Assert.Equal("J", received.PathParameters["guestSessionId"]);
        }
        else
        {
            Assert.Equal("C", received.RequestContext.Authorizer.Claims["sub"]);
            Assert.Equal("customer-c", received.RequestContext.Authorizer.Claims["cognito:username"]);
            Assert.Equal("Bearer synthetic-id-C", received.Headers["Authorization"]);
            if (path != "/me") Assert.Equal("G", received.PathParameters["groupReservationId"]);
        }
    }

    [Fact]
    [Trait("CaseId", "API-ERROR-DOMAIN")]
    public async Task ConflictRaisedByReservationHandlerRetainsItsStatusAndMessage()
    {
        const string message = "Overlap with another reservation.";
        var fixture = new RecordingRoutes();
        fixture.Register("PUT /reservations", _ => throw (Exception)Activator.CreateInstance(Production.Type("DomainException"), 409, message)!);
        var request = RecordingRoutes.Request("PUT", "/reservations", "C",
            """{"reservationId":"R","startTime":"2030-01-10T17:00:00Z","endTime":"2030-01-10T18:30:00Z","guestCount":2}""");
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), request);
        Assert.Single(fixture.Calls);
        AssertConflictResponse(response, message);
    }

    private static void AssertConflictResponse(APIGatewayProxyResponse response, string message)
    {
        Assert.Equal(409, response.StatusCode);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        Assert.False(response.IsBase64Encoded);
        using var json = JsonDocument.Parse(response.Body);
        Assert.Equal(message, json.RootElement.GetProperty("error").GetString());
    }

    [Fact]
    [Trait("CaseId", "API-ERROR-UNEXPECTED")]
    public async Task UnexpectedHandlerFaultIsGeneric()
    {
        const string privateMarker = "internal-fixture-8a91";
        var fixture = new RecordingRoutes();
        fixture.Register("GET /locations", _ => throw new InvalidOperationException(privateMarker));
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), RecordingRoutes.Request("GET", "/locations"));
        Assert.Single(fixture.Calls);
        AssertGenericFault(response, privateMarker);
    }

    private static void AssertGenericFault(APIGatewayProxyResponse response, string privateMarker)
    {
        Assert.Equal(500, response.StatusCode);
        var clientBody = response.IsBase64Encoded
            ? Encoding.UTF8.GetString(Convert.FromBase64String(response.Body))
            : response.Body;
        Assert.False(string.IsNullOrWhiteSpace(clientBody));
        Assert.DoesNotContain(privateMarker, clientBody);
        Assert.DoesNotContain(nameof(InvalidOperationException), clientBody);
        if (response.Headers is { } headers)
            foreach (var (name, value) in headers)
            {
                Assert.DoesNotContain(privateMarker, name);
                Assert.DoesNotContain(privateMarker, value);
            }
        if (response.MultiValueHeaders is { } multiHeaders)
            foreach (var (name, values) in multiHeaders)
            {
                Assert.DoesNotContain(privateMarker, name);
                Assert.All(values, value => Assert.DoesNotContain(privateMarker, value));
            }
    }

    [Theory]
    [InlineData("ordinary-name")]
    [InlineData("multi-name")]
    [InlineData("multi-second-value")]
    [Trait("Revision", "M2aTESTr17")]
    [Trait("CaseId", "API-ERROR-UNEXPECTED")]
    public void FaultHeaderMarker(string placement)
    {
        const string marker = "internal-fixture-8a91";
        var response = new APIGatewayProxyResponse
        {
            StatusCode = 500,
            Body = "Internal server error",
            Headers = new Dictionary<string, string> { ["Content-Type"] = "text/plain" },
            MultiValueHeaders = new Dictionary<string, IList<string>> { ["X-Diagnostic"] = ["first", "second"] }
        };
        AssertGenericFault(response, marker);
        switch (placement)
        {
            case "ordinary-name": response.Headers["X-" + marker] = "clean"; break;
            case "multi-name": response.MultiValueHeaders["X-" + marker] = ["clean"]; break;
            case "multi-second-value": response.MultiValueHeaders["X-Diagnostic"][1] = marker; break;
        }
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertGenericFault(response, marker)));
    }

    [Theory]
    [InlineData("API-ERROR-DOMAIN")]
    [InlineData("API-ERROR-UNEXPECTED")]
    public void FaultResponseEncoding(string caseId)
    {
        var response = new APIGatewayProxyResponse
        {
            Headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" }
        };
        if (caseId == "API-ERROR-DOMAIN")
        {
            const string message = "Overlap with another reservation.";
            response.StatusCode = 409;
            response.Body = JsonSerializer.Serialize(new { error = message });
            response.IsBase64Encoded = false;
            AssertConflictResponse(response, message);
            response.IsBase64Encoded = true;
            Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertConflictResponse(response, message)));
            return;
        }

        const string privateMarker = "internal-fixture-8a91";
        const string generic = "Internal server error";
        static string Encoded(string value) => Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        response.StatusCode = 500;
        response.Body = generic;
        AssertGenericFault(response, privateMarker);
        response.IsBase64Encoded = true;
        response.Body = Encoded(generic);
        AssertGenericFault(response, privateMarker);
        response.Body = Encoded(generic + " " + privateMarker);
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertGenericFault(response, privateMarker)));
        response.Body = Encoded(nameof(InvalidOperationException));
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertGenericFault(response, privateMarker)));
        response.Body = Encoded(" ");
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertGenericFault(response, privateMarker)));
        response.Body = Encoded(generic);
        response.Headers["X-Fixture"] = privateMarker;
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertGenericFault(response, privateMarker)));
    }
}

// Discover the public BUILD surface at runtime so the scaffold can compile and exercise the real Lambda.
internal static class Production
{
    internal static Type Type(string name) =>
        typeof(APIHandler.Function).Assembly.GetType("APIHandler." + name)
        ?? throw new InvalidOperationException($"Missing M2a production type APIHandler.{name}.");

    internal static object Response(string factory, params object?[] values)
    {
        var method = Type("WireResponse").GetMethod(factory, BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException($"Missing WireResponse.{factory}.");
        return method.Invoke(null, values)!;
    }

    internal static IEnumerable<(string Method, string Template, string Gateway)> Registry()
    {
        var property = Type("RouteRegistry").GetProperty("Operations", BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException("Missing RouteRegistry.Operations.");
        foreach (var item in (IEnumerable)property.GetValue(null)!)
        {
            string Read(string name) => item.GetType().GetProperty(name)?.GetValue(item)?.ToString()
                ?? throw new InvalidOperationException($"Missing registry metadata {name}.");
            yield return (Read("Method"), Read("Template"), Read("Gateway"));
        }
    }
}

internal sealed record HandlerCall(string Operation, APIGatewayProxyRequest Request, object? BoundBody);

internal sealed class RecordingRoutes
{
    internal const string GuestToken = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=";
    private readonly Dictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers = new(StringComparer.Ordinal);
    internal List<HandlerCall> Calls { get; } = [];

    internal void Register(string operation, Func<HandlerCall, object>? result = null)
    {
        handlers.Add(operation, (request, bound) =>
        {
            var call = new HandlerCall(operation, request, bound);
            Calls.Add(call);
            return result == null ? Production.Response("Json", 200, operation) : result(call);
        });
    }

    internal APIHandler.Function CreateFunction(bool allowEmptyScaffold = false)
    {
        var signature = typeof(IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>>);
        var constructor = typeof(APIHandler.Function).GetConstructor([signature]);
        if (constructor != null) return (APIHandler.Function)constructor.Invoke([handlers]);
        if (allowEmptyScaffold) return new APIHandler.Function();
        throw new InvalidOperationException("M2a operation-handler injection is missing from Function.");
    }

    internal static APIGatewayProxyRequest Request(string method, string path, string? actor = null, string? body = null)
    {
        var request = new APIGatewayProxyRequest { HttpMethod = method, Path = path, Body = body, Headers = new Dictionary<string, string>() };
        if (body != null) request.Headers["Content-Type"] = "application/json";
        if (actor == null) return request;
        request.Headers["Authorization"] = "Bearer " + (actor == "J" ? GuestToken : "synthetic-id-" + actor);
        if (actor != "J")
        {
            // Use the gateway's actual nested claims representation.
            var claims = new Dictionary<string, string>
            {
                ["sub"] = actor,
                ["cognito:username"] = actor == "W" ? "waiter-w" : "customer-c",
                ["cognito:groups"] = actor == "W" ? "Waiter" : "Customer"
            };
            var authorizer = new APIGatewayCustomAuthorizerContext { Claims = claims };
            request.RequestContext = new APIGatewayProxyRequest.ProxyRequestContext { Authorizer = authorizer };
        }
        return request;
    }

    internal static Task<APIGatewayProxyResponse> Invoke(APIHandler.Function function, APIGatewayProxyRequest request) =>
        function.FunctionHandler(request, Mock.Of<ILambdaContext>());
}
