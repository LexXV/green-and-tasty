using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using APIHandler.Inventory;

namespace APIHandler.Waiters;

internal sealed class WaiterHandlers(WaiterService service)
{
    internal const string ReadLocation = "GET /waiters/{userId}/location";

    internal IReadOnlyDictionary<string, InventoryHandler> Routes { get; } =
        new Dictionary<string, InventoryHandler>(StringComparer.Ordinal)
        {
            ["POST /waiters"] = async request =>
            {
                await service.AssignAsync(Assignment(request));
                return WireResponse.Json(200, new Message("Waiter assigned."));
            },
            ["DELETE /waiters"] = async request =>
            {
                await service.RemoveAsync(Assignment(request));
                return WireResponse.Json(200, new Message("Waiter assignment removed."));
            },
            [ReadLocation] = async request =>
            {
                var subject = request.PathParameters?.TryGetValue("userId", out var id) == true
                    ? Uri.UnescapeDataString(id) : null;
                return WireResponse.Json(200, await service.LocationAsync(subject));
            },
            ["GET /users"] = async request =>
            {
                var claims = request.RequestContext?.Authorizer?.Claims;
                if (claims?.TryGetValue("sub", out var subject) != true || string.IsNullOrWhiteSpace(subject))
                    throw new DomainException(401, "Missing account identity.");
                if (!claims.TryGetValue("cognito:groups", out var groups) ||
                    !groups.Split(',', StringSplitOptions.TrimEntries).Contains("Waiter"))
                    throw new DomainException(403, "Waiter access required.");

                var name = request.QueryStringParameters?.TryGetValue("fullName", out var value) == true ? value : null;
                return WireResponse.Json(200, await service.SearchAsync(name));
            }
        };

    private static WaiterAssignment Assignment(APIGatewayProxyRequest request)
    {
        try
        {
            return WireResponse.Bind(request, typeof(WaiterAssignment)) as WaiterAssignment
                ?? throw new DomainException(400, "Provide a waiter assignment.");
        }
        catch (Exception error) when (error is JsonException or FormatException)
        {
            throw new DomainException(400, "Invalid waiter assignment.");
        }
    }
}
