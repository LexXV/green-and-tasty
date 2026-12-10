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

        Assert.Equal(404, response.StatusCode);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        using var body = JsonDocument.Parse(response.Body);
        Assert.Equal("Not Found", body.RootElement.GetProperty("error").GetString());
    }
}
