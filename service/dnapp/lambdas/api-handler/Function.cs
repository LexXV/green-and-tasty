using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.S3;
using APIHandler.Accounts;
using APIHandler.Availability;
using APIHandler.Dishes;
using APIHandler.Inventory;
using APIHandler.Storage;
using APIHandler.Waiters;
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

    public Function(IAmazonCognitoIdentityProvider client, IAmazonDynamoDB database,
        IReadOnlyDictionary<string, string> variables, TimeProvider clock)
        : this(Compose(client, database: database, clock: clock, variables: variables))
    {
    }

    public Function(IAmazonDynamoDB database, IAmazonS3 objects, IReadOnlyDictionary<string, string> variables,
        TimeProvider clock, Func<Location[], APIGatewayProxyResponse>? writeLocations = null)
        : this(Compose(database: database, objects: objects, clock: clock, variables: variables,
            writeLocations: writeLocations))
    {
    }

    public Function(IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers)
        : this(new RouteDispatcher(handlers).DispatchAsync)
    {
    }

    private static RouteDispatcher Compose(IAmazonCognitoIdentityProvider? client = null,
        string? poolId = null, string? clientId = null, IAmazonDynamoDB? database = null,
        IAmazonS3? objects = null, string? table = null, string? bucket = null, TimeProvider? clock = null,
        IReadOnlyDictionary<string, string>? variables = null,
        Func<Location[], APIGatewayProxyResponse>? writeLocations = null)
    {
        string Setting(string name) => variables != null ? variables[name] :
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

        services.AddSingleton<IDynamoDBContext>(provider => new DynamoDBContextBuilder()
            .WithDynamoDBClient(() => provider.GetRequiredService<IAmazonDynamoDB>()).Build());
        services.AddSingleton(_ => new StorageBindings(variables ?? new[]
        {
            "locationsTable", "dishesTable", "ordersTable", "tablesTable", "WaiterListTableName",
            "reservationsTable", "FEEDBACK_TABLE_NAME",
            "tableLocationIdIndex", "waitersGlobalIndex", "reservationsTableGlobalIndex", "feedbackGlobalIndex"
        }.ToDictionary(name => name, Setting, StringComparer.Ordinal)));
        services.AddSingleton<ILocationRepository, LocationRepository>();
        services.AddSingleton<ITableRepository, TableRepository>();
        services.AddSingleton<InventoryDependencies>();
        services.AddSingleton(provider => new Lazy<CatalogImageStore>(() => new CatalogImageStore(
            provider.GetRequiredService<IAmazonS3>(), Setting("imagesBucketName"), Setting("REGION"))));
        services.AddSingleton(clock ?? TimeProvider.System);
        services.AddSingleton<InventoryService>();
        services.AddSingleton(provider => new InventoryHandlers(
            new Lazy<InventoryService>(() => provider.GetRequiredService<InventoryService>()), writeLocations));
        services.AddSingleton<WaiterRepository>();
        services.AddSingleton(provider => new Lazy<WaiterRepository>(() => provider.GetRequiredService<WaiterRepository>()));
        services.AddSingleton<WaiterService>();
        services.AddSingleton<WaiterHandlers>();
        services.AddSingleton<IDishRepository, DishRepository>();
        services.AddSingleton<OrderDishLines>();
        services.AddSingleton<DishService>();
        services.AddSingleton(provider => new DishHandlers(
            new Lazy<DishService>(() => provider.GetRequiredService<DishService>())));
        services.AddSingleton<AvailabilityRepository>();
        services.AddSingleton<AvailabilityService>();
        services.AddSingleton(provider => new AvailabilityHandlers(
            new Lazy<AvailabilityService>(() => provider.GetRequiredService<AvailabilityService>()),
            provider.GetRequiredService<TimeProvider>()));
        services.AddSingleton(provider => new RouteDispatcher(provider.GetRequiredService<AccountHandlers>(),
            provider.GetRequiredService<InventoryHandlers>(), provider.GetRequiredService<WaiterHandlers>(),
            provider.GetRequiredService<DishHandlers>(), provider.GetRequiredService<AvailabilityHandlers>()));
        return services.BuildServiceProvider().GetRequiredService<RouteDispatcher>();
    }

    private RouteDispatcher ConfiguredRoutes =>
        routes ?? throw new InvalidOperationException("No application handlers configured.");

    public Task<APIGatewayProxyResponse> HandleProfileImageReadAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(AccountHandlers.ReadImage, request);

    public Task<APIGatewayProxyResponse> HandleNameReadAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(AccountHandlers.ReadName, request);

    public Task<APIGatewayProxyResponse> HandleLocationReadAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(InventoryHandlers.ReadLocation, request);

    public Task<APIGatewayProxyResponse> HandleTableListAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(InventoryHandlers.ListTables, request);

    public Task<APIGatewayProxyResponse> HandleAvailableTimeSlotsAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(AvailabilityHandlers.ReadSlots, request);

    public Task<APIGatewayProxyResponse> HandleTableUpdateAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(InventoryHandlers.UpdateTable, request);

    public Task<APIGatewayProxyResponse> HandleWaiterLocationReadAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(WaiterHandlers.ReadLocation, request);

    public Task<APIGatewayProxyResponse> HandleDishReadAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(DishHandlers.ReadDish, request);

    public Task<APIGatewayProxyResponse> HandleLocationDishesAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(DishHandlers.ReadMenu, request);

    public Task<APIGatewayProxyResponse> HandleLocationDishRemovalAsync(APIGatewayProxyRequest request) =>
        ConfiguredRoutes.DispatchDirectAsync(DishHandlers.RemoveLink, request);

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
