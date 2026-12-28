using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using APIHandler.Inventory;

namespace APIHandler.Dishes;

internal sealed class DishHandlers(Lazy<DishService> service)
{
    internal const string ReadDish = "GET /dishes/{id}";
    internal const string ReadMenu = "GET /locations/{id}/dishes";
    internal const string RemoveLink = "DELETE /locations/{locationId}/dishes/{dishId}";

    internal IReadOnlyDictionary<string, InventoryHandler> Routes { get; } =
        new Dictionary<string, InventoryHandler>(StringComparer.Ordinal)
        {
            ["POST /dishes"] = async request =>
            {
                var body = Body(request);
                return WireResponse.Json(201, await service.Value.SaveAsync(null, body));
            },
            ["GET /dishes"] = async request => WireResponse.Json(200, await service.Value.ListAsync(
                Query(request, "dishType"), Query(request, "sortBy"), Query(request, "name"))),
            ["GET /dishes/popular"] = async _ => WireResponse.Json(200, await service.Value.ListAsync()),
            [ReadDish] = async request =>
            {
                var id = Id(request);
                return WireResponse.Json(200, await service.Value.ReadAsync(id));
            },
            ["PUT /dishes/{id}"] = async request =>
            {
                RequireAccount(request);
                var id = Id(request);
                var body = Body(request);
                return WireResponse.Json(200, await service.Value.SaveAsync(id, body));
            },
            ["DELETE /dishes/{id}"] = async request =>
            {
                RequireAccount(request);
                var id = Id(request);
                await service.Value.DeleteAsync(id, bool.TryParse(Query(request, "force"), out var force) && force);
                return WireResponse.Json(200, new Message("Dish removed."));
            },
            [ReadMenu] = async request =>
            {
                var id = Id(request);
                return WireResponse.Json(200, await service.Value.MenuAsync(id));
            },
            [RemoveLink] = async request =>
            {
                RequireAccount(request, waiter: true);
                var locationId = Id(request, "locationId");
                var dishId = Id(request, "dishId");
                await service.Value.UnlinkAsync(locationId, dishId);
                return WireResponse.Json(200, new Message("Dish removed from the menu."));
            }
        };

    private static void RequireAccount(APIGatewayProxyRequest request, bool waiter = false)
    {
        var claims = request.RequestContext?.Authorizer?.Claims;
        if (claims?.TryGetValue("sub", out var subject) != true || string.IsNullOrWhiteSpace(subject))
            throw new DomainException(401, "Missing account identity.");
        if (waiter && (!claims.TryGetValue("cognito:groups", out var groups)
            || !groups.Split(',', StringSplitOptions.TrimEntries).Contains("Waiter")))
            throw new DomainException(403, "Waiter access required.");
    }

    private static string? Query(APIGatewayProxyRequest request, string key) =>
        request.QueryStringParameters?.TryGetValue(key, out var value) == true ? value : null;

    private static string Id(APIGatewayProxyRequest request, string key = "id")
    {
        var id = request.PathParameters?.TryGetValue(key, out var raw) == true ? Uri.UnescapeDataString(raw) : null;
        return !string.IsNullOrWhiteSpace(id) ? id : throw new DomainException(400, $"Provide a value for {key}.");
    }

    private static DishWrite Body(APIGatewayProxyRequest request)
    {
        try
        {
            return WireResponse.Bind(request, typeof(DishWrite)) as DishWrite
                ?? throw new DomainException(400, "Provide a dish.");
        }
        catch (Exception error) when (error is JsonException or FormatException)
        {
            throw new DomainException(400, "Invalid dish request.");
        }
    }
}
