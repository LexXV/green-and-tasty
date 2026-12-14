using System.Collections.Frozen;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;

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

    internal static RouteDispatcher Default { get; } = new(CatalogBindings);

    private readonly FrozenDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers;

    internal RouteDispatcher(IReadOnlyDictionary<string, Func<APIGatewayProxyRequest, object?, object>> handlers)
    {
        this.handlers = handlers.ToFrozenDictionary(StringComparer.Ordinal);
    }

    internal Task<APIGatewayProxyResponse> DispatchAsync(APIGatewayProxyRequest request, ILambdaContext context) =>
        Task.FromResult(Dispatch(request));

    private APIGatewayProxyResponse Dispatch(APIGatewayProxyRequest request)
    {
        try
        {
            var operation = RouteRegistry.Match(request.HttpMethod, request.Path, out var captures);
            if (operation == null) return WireResponse.Json(404, new ErrorBody("Not Found"));

            var key = $"{operation.Method} {operation.Template}";
            if (!handlers.TryGetValue(key, out var handler) && !CatalogBindings.TryGetValue(key, out handler))
                return InternalServerError();

            request.PathParameters = captures;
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
