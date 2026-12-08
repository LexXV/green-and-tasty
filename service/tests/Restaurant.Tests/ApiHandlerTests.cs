using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Moq;

namespace Restaurant.Tests;

public class ApiHandlerTests
{
    [Fact]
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
        using var body = JsonDocument.Parse(response.Body);
        Assert.Equal("Not Found", body.RootElement.GetProperty("error").GetString());
    }
}
