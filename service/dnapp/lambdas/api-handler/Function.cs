using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace APIHandler;

public class Function(Func<APIGatewayProxyRequest, ILambdaContext, Task<APIGatewayProxyResponse>> dispatch)
{
    public Function() : this(DispatchEmpty)
    {
    }

    public Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        return dispatch(request, context);
    }

    private static Task<APIGatewayProxyResponse> DispatchEmpty(APIGatewayProxyRequest request, ILambdaContext context)
    {
        return Task.FromResult(new APIGatewayProxyResponse
        {
            StatusCode = 404,
            Headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" },
            Body = """{"error":"Not Found"}"""
        });
    }
}
