using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace APIHandler;

public class Function(Func<APIGatewayProxyRequest, ILambdaContext, Task<APIGatewayProxyResponse>> dispatch)
{
    public Function() : this(RouteDispatcher.Default.DispatchAsync)
    {
    }

    public Function(IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers)
        : this(new RouteDispatcher(handlers).DispatchAsync)
    {
    }

    public Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        return dispatch(request, context);
    }
}
