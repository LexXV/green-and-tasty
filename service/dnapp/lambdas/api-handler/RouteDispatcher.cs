using System.Collections.Frozen;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using APIHandler.Accounts;
using APIHandler.Inventory;
using APIHandler.Waiters;

namespace APIHandler;

internal sealed class RouteDispatcher
{
    // M2a reserves these two catalog bindings until the catalog feature supplies its data.
    private static readonly FrozenDictionary<string, Func<APIGatewayProxyRequest, object?, object>> CatalogBindings =
        new Dictionary<string, Func<APIGatewayProxyRequest, object?, object>>(StringComparer.Ordinal)
        {
            ["GET /dishes"] = (_, _) => WireResponse.Json(200, Array.Empty<DishListItem>()),
            ["GET /dishes/popular"] = (_, _) => WireResponse.Json(200, new DishListItem[]
            {
                new("popular-route-probe", "Garden salad", "Seasonal greens", "Appetizer", 7.50m,
                    "180g", "100", "2g", "4g", "10g", "C", null, "Available")
            })
        }.ToFrozenDictionary(StringComparer.Ordinal);

    private static readonly string[] ProductMethods = RouteRegistry.Operations
        .Select(operation => operation.Method).Distinct().ToArray();

    internal static APIGatewayProxyResponse? Preflight(APIGatewayProxyRequest request)
    {
        if (!string.Equals(request.HttpMethod, "OPTIONS", StringComparison.OrdinalIgnoreCase)) return null;

        var methods = ProductMethods
            .Where(method => RouteRegistry.Match(method, request.Path, out _) != null)
            .ToArray();
        if (methods.Length == 0) return WireResponse.Json(404, new ErrorBody("Not Found"));

        return new APIGatewayProxyResponse
        {
            StatusCode = 200,
            Headers = new Dictionary<string, string>
            {
                ["Access-Control-Allow-Headers"] = "Authorization, Content-Type",
                ["Access-Control-Allow-Methods"] = string.Join(", ", methods)
            },
            Body = string.Empty
        };
    }

    private readonly FrozenDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers;
    private readonly FrozenDictionary<string, AccountHandler> accounts;
    private readonly FrozenDictionary<string, InventoryHandler> inventory;

    internal RouteDispatcher(IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers)
    {
        this.handlers = handlers.ToFrozenDictionary(StringComparer.Ordinal);
        accounts = FrozenDictionary<string, AccountHandler>.Empty;
        inventory = FrozenDictionary<string, InventoryHandler>.Empty;
    }

    internal RouteDispatcher(AccountHandlers accountHandlers, InventoryHandlers inventoryHandlers,
        WaiterHandlers waiterHandlers)
    {
        handlers = CatalogBindings;
        accounts = accountHandlers.Routes;
        inventory = inventoryHandlers.Routes.Concat(waiterHandlers.Routes).ToFrozenDictionary(StringComparer.Ordinal);
    }

    internal Task<APIGatewayProxyResponse> DispatchAsync(APIGatewayProxyRequest request, ILambdaContext context) =>
        InvokeAsync(request, null);

    // Direct handler calls use the supplied path parameters, including a missing ID.
    internal Task<APIGatewayProxyResponse> DispatchDirectAsync(string key, APIGatewayProxyRequest request) =>
        InvokeAsync(request, key);

    private async Task<APIGatewayProxyResponse> InvokeAsync(APIGatewayProxyRequest request, string? directKey)
    {
        try
        {
            if (directKey != null)
                return inventory.TryGetValue(directKey, out var direct)
                    ? await direct(request)
                    : await accounts[directKey](request, null);

            var operation = RouteRegistry.Match(request.HttpMethod, request.Path, out var captures);
            if (operation == null) return WireResponse.Json(404, new ErrorBody("Not Found"));

            var key = $"{operation.Method} {operation.Template}";
            request.PathParameters = captures;
            if (inventory.TryGetValue(key, out var item)) return await item(request);
            if (accounts.TryGetValue(key, out var account))
                return await account(request, WireResponse.Bind(request, operation.BodyType));

            if (!handlers.TryGetValue(key, out var handler) && !CatalogBindings.TryGetValue(key, out handler))
                return InternalServerError();

            var body = WireResponse.Bind(request, operation.BodyType);
            return (APIGatewayProxyResponse)handler(request, body);
        }
        catch (DomainException error)
        {
            return WireResponse.Json(error.StatusCode, new ErrorBody(error.Message));
        }
        catch (Exception)
        {
            return InternalServerError();
        }
    }

    private static APIGatewayProxyResponse InternalServerError() =>
        WireResponse.Json(500, new ErrorBody("Internal server error"));
}
