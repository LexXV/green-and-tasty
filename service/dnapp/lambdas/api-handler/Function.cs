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

    public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        var response = RouteDispatcher.Preflight(request) ?? await dispatch(request, context);
        return WithCors(response);
    }

    private static APIGatewayProxyResponse WithCors(APIGatewayProxyResponse response)
    {
        const string origin = "Access-Control-Allow-Origin";
        const string disposition = "Content-Disposition";
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (response.Headers != null)
            foreach (var (name, value) in response.Headers) headers[name] = value;

        // API Gateway merges the two header maps when it builds the HTTP response.
        if (response.MultiValueHeaders is { } multi)
            foreach (var key in multi.Keys.Where(key => key.Equals(origin, StringComparison.OrdinalIgnoreCase)).ToArray())
                multi.Remove(key);
        headers[origin] = "*";
        if (headers.ContainsKey(disposition) ||
            response.MultiValueHeaders?.Keys.Contains(disposition, StringComparer.OrdinalIgnoreCase) == true)
            headers["Access-Control-Expose-Headers"] = disposition;
        response.Headers = headers;
        return response;
    }
}
