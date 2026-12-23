using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using APIHandler.Accounts;
using Microsoft.Extensions.DependencyInjection;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace APIHandler;

public class Function(Func<APIGatewayProxyRequest, ILambdaContext, Task<APIGatewayProxyResponse>> dispatch)
{
    private static readonly Lazy<RouteDispatcher> Default = new(() => Compose());

    public Function() : this(Default.Value.DispatchAsync)
    {
    }

    public Function(IAmazonCognitoIdentityProvider client, string poolId, string clientId)
        : this(Compose(client, poolId, clientId).DispatchAsync)
    {
    }

    public Function(IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers)
        : this(new RouteDispatcher(handlers).DispatchAsync)
    {
    }

    private static RouteDispatcher Compose(IAmazonCognitoIdentityProvider? client = null,
        string? poolId = null, string? clientId = null)
    {
        static string Setting(string name) =>
            Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Missing {name}.");

        var services = new ServiceCollection();
        services.AddSingleton<IAmazonCognitoIdentityProvider>(_ => client ??
            new AmazonCognitoIdentityProviderClient(new AmazonCognitoIdentityProviderConfig
            {
                RegionEndpoint = RegionEndpoint.GetBySystemName(Setting("REGION")),
                // A failed registration can already have committed a provider write.
                MaxErrorRetry = 0
            }));
        services.AddSingleton(provider => new CognitoIdentityRepository(
            provider.GetRequiredService<IAmazonCognitoIdentityProvider>(),
            poolId ?? Setting("COGNITO_USER_POOL_ID"), clientId ?? Setting("COGNITO_USER_POOL_CLIENT_ID")));
        // Validate requests before resolving any provider settings or credentials.
        services.AddSingleton(provider => new Lazy<CognitoIdentityRepository>(
            () => provider.GetRequiredService<CognitoIdentityRepository>()));
        services.AddSingleton<AccountService>();
        services.AddSingleton<AccountHandlers>();
        services.AddSingleton(provider => new RouteDispatcher(provider.GetRequiredService<AccountHandlers>()));
        return services.BuildServiceProvider().GetRequiredService<RouteDispatcher>();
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
