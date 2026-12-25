using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.S3;
using APIHandler.Accounts;
using APIHandler.Storage;
using Microsoft.Extensions.DependencyInjection;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace APIHandler;

public class Function(Func<APIGatewayProxyRequest, ILambdaContext, Task<APIGatewayProxyResponse>> dispatch)
{
    private static readonly Lazy<RouteDispatcher> Default = new(() => Compose());
    private readonly RouteDispatcher? routes;

    private Function(RouteDispatcher routes) : this(routes.DispatchAsync) => this.routes = routes;

    public Function() : this(Default.Value)
    {
    }

    public Function(IAmazonCognitoIdentityProvider client, string poolId, string clientId)
        : this(Compose(client, poolId, clientId))
    {
    }

    public Function(IAmazonCognitoIdentityProvider client, string poolId, string clientId,
        IAmazonDynamoDB database, IAmazonS3 objects, string table, string bucket, TimeProvider clock)
        : this(Compose(client, poolId, clientId, database, objects, table, bucket, clock))
    {
    }

    public Function(IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers)
        : this(new RouteDispatcher(handlers).DispatchAsync)
    {
    }

    private static RouteDispatcher Compose(IAmazonCognitoIdentityProvider? client = null,
        string? poolId = null, string? clientId = null, IAmazonDynamoDB? database = null,
        IAmazonS3? objects = null, string? table = null, string? bucket = null, TimeProvider? clock = null)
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
        services.AddSingleton<IAmazonDynamoDB>(_ => database ?? new AmazonDynamoDBClient(new AmazonDynamoDBConfig
        {
            RegionEndpoint = RegionEndpoint.GetBySystemName(Setting("REGION")),
            MaxErrorRetry = 0
        }));
        services.AddSingleton<IAmazonS3>(_ => objects ?? new AmazonS3Client(new AmazonS3Config
        {
            RegionEndpoint = RegionEndpoint.GetBySystemName(Setting("REGION")),
            MaxErrorRetry = 0
        }));
        services.AddSingleton<IProfileImageRepository, ProfileImageRepository>();
        services.AddSingleton(provider => new Lazy<ProfileImageStore>(() => new ProfileImageStore(
            provider.GetRequiredService<IProfileImageRepository>(), table ?? Setting("profileImagesTable"),
            provider.GetRequiredService<IAmazonS3>(), bucket ?? Setting("profileImagesBucketName"),
            clock ?? TimeProvider.System)));
        services.AddSingleton<AccountService>();
        services.AddSingleton<AccountHandlers>();
        services.AddSingleton(provider => new RouteDispatcher(provider.GetRequiredService<AccountHandlers>()));
        return services.BuildServiceProvider().GetRequiredService<RouteDispatcher>();
    }

    private RouteDispatcher AccountRoutes =>
        routes ?? throw new InvalidOperationException("No account handlers configured.");

    public Task<APIGatewayProxyResponse> HandleProfileImageReadAsync(APIGatewayProxyRequest request) =>
        AccountRoutes.DispatchAccountReadAsync(AccountHandlers.ReadImage, request);

    public Task<APIGatewayProxyResponse> HandleNameReadAsync(APIGatewayProxyRequest request) =>
        AccountRoutes.DispatchAccountReadAsync(AccountHandlers.ReadName, request);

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
