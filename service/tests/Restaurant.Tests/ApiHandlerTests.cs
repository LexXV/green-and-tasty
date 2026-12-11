using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Moq;

namespace Restaurant.Tests;

public class ApiHandlerTests
{
    [Fact]
    [Trait("CaseId", "API-DISPATCH-UNKNOWN")]
    public async Task UnknownRouteReturnsNotFound()
    {
        var request = new APIGatewayProxyRequest
        {
            HttpMethod = "GET",
            Path = "/missing-fixture"
        };
        var handler = new APIHandler.Function();

        var response = await handler.FunctionHandler(request, Mock.Of<ILambdaContext>());

        AssertUnknownResponse(response);
    }

    internal static void AssertUnknownResponse(APIGatewayProxyResponse response)
    {
        Assert.Equal(404, response.StatusCode);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        Assert.False(response.IsBase64Encoded);
        using var body = JsonDocument.Parse(response.Body);
        AssertUnknownBody(body.RootElement);
    }

    [Fact]
    [Trait("CaseId", "API-DISPATCH-UNKNOWN")]
    public void UnmatchedRouteEncoding()
    {
        var response = new APIGatewayProxyResponse
        {
            StatusCode = 404, Headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" },
            Body = """{"error":"Not Found"}""", IsBase64Encoded = false
        };
        AssertUnknownResponse(response);
        response.IsBase64Encoded = true;
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertUnknownResponse(response)));
    }

    [Fact]
    [Trait("CaseId", "API-DISPATCH-UNKNOWN")]
    public void UnknownRouteBodyRejectsExtraMembers()
    {
        using var valid = JsonDocument.Parse("""{"error":"Not Found"}""");
        AssertUnknownBody(valid.RootElement);
        using var extra = JsonDocument.Parse("""{"error":"Not Found","extra":true}""");
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => AssertUnknownBody(extra.RootElement)));
    }

    private static void AssertUnknownBody(JsonElement body)
    {
        Assert.Equal(JsonValueKind.Object, body.ValueKind);
        var field = Assert.Single(body.EnumerateObject());
        Assert.Equal("error", field.Name);
        Assert.Equal(JsonValueKind.String, field.Value.ValueKind);
        Assert.Equal("Not Found", field.Value.GetString());
    }
}
