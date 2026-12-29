using System.Globalization;
using Amazon.Lambda.APIGatewayEvents;
using APIHandler.Inventory;

namespace APIHandler.Availability;

internal sealed class AvailabilityHandlers(Lazy<AvailabilityService> service, TimeProvider clock)
{
    internal const string ReadSlots = "GET /tables/{id}/available-time-slots";

    internal IReadOnlyDictionary<string, InventoryHandler> Routes { get; } =
        new Dictionary<string, InventoryHandler>(StringComparer.Ordinal)
        {
            ["GET /available-tables"] = async request =>
            {
                TryStart(request, out var start);
                if (start < clock.GetUtcNow().UtcDateTime)
                    return WireResponse.Json(400, new Message("Start time cannot be in the past."));

                int.TryParse(Query(request, "capacity"), NumberStyles.Integer, CultureInfo.InvariantCulture,
                    out var capacity);
                return WireResponse.Json(200, await service.Value.SearchAsync(
                    Query(request, "locationId"), capacity, start));
            },
            [ReadSlots] = async request =>
            {
                var id = request.PathParameters?.TryGetValue("id", out var raw) == true
                    ? Uri.UnescapeDataString(raw) : null;
                if (string.IsNullOrWhiteSpace(id))
                    throw new DomainException(400, "Provide a table ID.");
                if (!TryStart(request, out var start))
                    throw new DomainException(400, "Provide a valid UTC start time.");
                return WireResponse.Json(200, await service.Value.SlotsAsync(id, start));
            }
        };

    private static string? Query(APIGatewayProxyRequest request, string key) =>
        request.QueryStringParameters?.TryGetValue(key, out var value) == true ? value : null;

    private static bool TryStart(APIGatewayProxyRequest request, out DateTime start) =>
        DateTime.TryParseExact(Query(request, "startTime"),
            ["yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'", "yyyy-MM-dd'T'HH:mm'Z'"], CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out start);
}
