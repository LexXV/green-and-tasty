using System.Collections.Frozen;
using System.Text.Json;
using Amazon.DynamoDBv2;
using Amazon.Lambda.APIGatewayEvents;

namespace APIHandler.Inventory;

internal delegate Task<APIGatewayProxyResponse> InventoryHandler(APIGatewayProxyRequest request);

internal sealed class InventoryHandlers
{
    internal const string ReadLocation = "GET /locations/{id}";
    internal const string ListTables = "GET /locations/{locationId}/tables/all";
    internal const string UpdateTable = "PUT /tables/{id}";

    internal FrozenDictionary<string, InventoryHandler> Routes { get; }

    private readonly Lazy<InventoryService> service;
    private readonly Func<Location[], APIGatewayProxyResponse> writeLocations;

    internal InventoryHandlers(Lazy<InventoryService> service, Func<Location[], APIGatewayProxyResponse>? writeLocations)
    {
        this.service = service;
        this.writeLocations = writeLocations ?? (locations => WireResponse.Json(200, locations));
        Routes = new Dictionary<string, InventoryHandler>
        {
            ["POST /locations"] = async request =>
            {
                var body = Body<LocationWrite>(request);
                return WireResponse.Json(201, await service.Value.SaveLocationAsync(null, body));
            },
            ["GET /locations"] = ListLocationsAsync,
            [ReadLocation] = async request =>
            {
                var id = Id(request);
                return WireResponse.Json(200, await service.Value.ReadLocationAsync(id));
            },
            ["PUT /locations/{id}"] = async request =>
            {
                RequireAccount(request);
                var id = Id(request);
                var body = Body<LocationWrite>(request);
                return WireResponse.Json(200, await service.Value.SaveLocationAsync(id, body));
            },
            ["DELETE /locations/{id}"] = async request =>
            {
                RequireAccount(request);
                var id = Id(request);
                var force = request.QueryStringParameters?.TryGetValue("force", out var value) == true
                    && bool.TryParse(value, out var enabled) && enabled;
                await service.Value.RemoveLocationAsync(id, force);
                return WireResponse.Json(200, new Message("Location removed."));
            },
            ["POST /tables"] = CreateTableAsync,
            [ListTables] = async request =>
            {
                RequireAccount(request, waiter: true);
                var locationId = Id(request, "locationId");
                return WireResponse.Json(200, await service.Value.ListTablesAsync(locationId));
            },
            [UpdateTable] = async request =>
            {
                RequireAccount(request, waiter: true);
                var id = Id(request);
                var body = Body<TableUpdate>(request);
                return WireResponse.Json(200, await service.Value.UpdateTableAsync(id, body));
            },
            ["DELETE /tables/{id}"] = async request =>
            {
                RequireAccount(request, waiter: true);
                var id = Id(request);
                await service.Value.RemoveTableAsync(id);
                return WireResponse.Json(200, new Message("Table removed."));
            }
        }.ToFrozenDictionary(StringComparer.Ordinal);
    }

    private async Task<APIGatewayProxyResponse> ListLocationsAsync(APIGatewayProxyRequest request)
    {
        try
        {
            return writeLocations(await service.Value.ListLocationsAsync());
        }
        catch (AmazonDynamoDBException)
        {
            throw new DomainException(503, "Locations are temporarily unavailable.");
        }
        catch (JsonException)
        {
            throw new DomainException(400, "Could not serialize the location list.");
        }
    }

    private async Task<APIGatewayProxyResponse> CreateTableAsync(APIGatewayProxyRequest request)
    {
        try
        {
            var body = Body<TableCreate>(request);
            return WireResponse.Json(201, await service.Value.CreateTableAsync(body));
        }
        catch (DomainException error) when (error.StatusCode == 400)
        {
            return WireResponse.Text(400, error.Message);
        }
    }

    private static void RequireAccount(APIGatewayProxyRequest request, bool waiter = false)
    {
        var claims = request.RequestContext?.Authorizer?.Claims;
        if (claims?.TryGetValue("sub", out var subject) != true || string.IsNullOrWhiteSpace(subject))
            throw new DomainException(401, "Missing account identity.");
        if (waiter && (!claims.TryGetValue("cognito:groups", out var groups)
            || !groups.Split(',', StringSplitOptions.TrimEntries).Contains("Waiter")))
            throw new DomainException(403, "Waiter access required.");
    }

    private static string Id(APIGatewayProxyRequest request, string key = "id")
    {
        if (request.PathParameters?.TryGetValue(key, out var id) != true || string.IsNullOrWhiteSpace(id))
            throw new DomainException(400, $"Provide a value for {key}.");
        return Uri.UnescapeDataString(id);
    }

    // Distinguish missing required numbers from explicit zeroes while keeping
    // LocationWrite's optional constructor defaults.
    private static readonly JsonSerializerOptions Input = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectRequiredConstructorParameters = true
    };

    private static T Body<T>(APIGatewayProxyRequest request) where T : class
    {
        if (string.IsNullOrWhiteSpace(request.Body)) throw new DomainException(400, "Provide a request body.");
        try
        {
            var body = request.IsBase64Encoded
                ? JsonSerializer.Deserialize<T>(Convert.FromBase64String(request.Body), Input)
                : JsonSerializer.Deserialize<T>(request.Body, Input);
            return body ?? throw new DomainException(400, "Provide a request body.");
        }
        catch (Exception error) when (error is JsonException or FormatException)
        {
            throw new DomainException(400, "Invalid request body.");
        }
    }
}
