using System.Collections.Frozen;
using System.Collections.Immutable;

namespace APIHandler;

public enum GatewayAccess { NONE, Cognito }

public sealed record RouteOperation(string Method, string Template, GatewayAccess Gateway, Type? BodyType = null);

public static class RouteRegistry
{
    private const GatewayAccess Open = GatewayAccess.NONE;
    private const GatewayAccess Account = GatewayAccess.Cognito;

    public static ImmutableArray<RouteOperation> Operations { get; } =
    [
        new("POST", "/register", Open, typeof(Registration)),
        new("POST", "/signin", Open, typeof(SignIn)),
        new("GET", "/me", Account),
        new("PUT", "/me", Account, typeof(ProfileUpdate)),
        new("PUT", "/me/change-password", Account, typeof(PasswordChange)),
        new("GET", "/users", Account),
        new("GET", "/users/{id}/profile-image", Open),
        new("PUT", "/me/profile-image", Account, typeof(ProfileImageWrite)),
        new("GET", "/users/{id}/name", Account),

        new("POST", "/locations", Open, typeof(LocationWrite)),
        new("GET", "/locations", Open),
        new("GET", "/locations/{id}/dishes", Open),
        new("GET", "/locations/{id}", Open),
        new("PUT", "/locations/{id}", Account, typeof(LocationWrite)),
        new("DELETE", "/locations/{id}", Account),
        new("DELETE", "/locations/{locationId}/dishes/{dishId}", Account),
        new("POST", "/tables", Open, typeof(TableCreate)),
        new("GET", "/available-tables", Open),
        new("GET", "/tables/{id}/available-time-slots", Open),
        new("GET", "/locations/{locationId}/tables/all", Account),
        new("PUT", "/tables/{id}", Account, typeof(TableUpdate)),
        new("DELETE", "/tables/{id}", Account),
        new("POST", "/waiters", Open, typeof(WaiterAssignment)),
        new("GET", "/waiters/{userId}/location", Open),
        new("DELETE", "/waiters", Open, typeof(WaiterAssignment)),

        new("POST", "/dishes", Open, typeof(DishWrite)),
        new("GET", "/dishes", Open),
        new("GET", "/dishes/{id}", Open),
        new("GET", "/dishes/popular", Open),
        new("PUT", "/dishes/{id}", Account, typeof(DishWrite)),
        new("DELETE", "/dishes/{id}", Account),

        new("POST", "/reservations", Account, typeof(Booking)),
        new("GET", "/reservations", Account),
        new("GET", "/reservations/{reservationId}", Account),
        new("PATCH", "/reservations/{reservationId}/status", Account, typeof(ReservationStatusUpdate)),
        new("GET", "/reservations/{reservationId}/feedback", Open),
        new("DELETE", "/reservations", Account, typeof(ReservationCancellation)),
        new("PUT", "/reservations", Account, typeof(ReservationUpdate)),
        new("PATCH", "/reservations/{reservationId}/table", Account, typeof(TableReassignment)),

        new("GET", "/orders", Account),
        new("GET", "/orders/{reservationId}", Account),
        new("POST", "/orders", Account, typeof(OrderCreate)),
        new("PUT", "/orders/{reservationId}", Account, typeof(OrderUpdate)),
        new("DELETE", "/orders/{reservationId}", Account),
        new("POST", "/orders/{reservationId}/submit", Account),
        new("POST", "/orders/{reservationId}/unsubmit", Account),
        new("PATCH", "/reservations/{reservationId}/order/confirmations/{dishId}", Account),
        new("PATCH", "/reservations/{reservationId}/order/cancellations/{dishId}", Account),

        new("GET", "/reservations/{reservationId}/invite-token", Account),
        new("GET", "/guest/invites/{token}", Open),
        new("POST", "/guest/sessions", Open, typeof(SessionCreate)),
        new("GET", "/guest/sessions/{guestSessionId}", Open),
        new("GET", "/guest/sessions/{guestSessionId}/menu", Open),
        new("POST", "/guest/sessions/{guestSessionId}/dishes", Open, typeof(Delta)),
        new("DELETE", "/guest/sessions/{guestSessionId}/dishes", Open, typeof(Delta)),
        new("POST", "/guest/sessions/{guestSessionId}/submit", Open),
        new("GET", "/guest/groups/{groupReservationId}/status", Open),
        new("GET", "/reservations/{reservationId}/guest-session-id", Account),
        new("GET", "/guest/groups/{groupReservationId}/sessions", Account),
        new("DELETE", "/guest/groups/{groupReservationId}/sessions/{guestSessionId}", Account),
        new("POST", "/guest/groups/{groupReservationId}/submit", Account, typeof(GroupSubmit)),

        new("GET", "/feedback", Open),
        new("POST", "/feedback", Open, typeof(FeedbackWrite)),
        new("PUT", "/feedback", Account, typeof(FeedbackWrite)),

        new("GET", "/reports/generate", Account),
        new("GET", "/reports/download", Account),
        new("GET", "/reports", Account),
        new("GET", "/notifications", Account),
        new("PATCH", "/notifications/{id}/read", Account)
    ];

    private sealed class Candidate(RouteOperation operation)
    {
        internal RouteOperation Operation { get; } = operation;
        internal string[] Segments { get; } = operation.Template[1..].Split('/');
        internal int LiteralCount => Segments.Count(segment => segment[0] != '{');

        internal bool TryMatch(string[] path, out Dictionary<string, string> captures)
        {
            captures = new(StringComparer.Ordinal);
            if (path.Length != Segments.Length) return false;
            for (var index = 0; index < path.Length; index++)
            {
                var segment = Segments[index];
                if (segment[0] == '{')
                {
                    if (path[index].Length == 0) return false;
                    captures.Add(segment[1..^1], path[index]);
                }
                else if (segment != path[index])
                {
                    return false;
                }
            }
            return true;
        }
    }

    private static readonly FrozenDictionary<string, Candidate[]> ByMethod = Operations
        .Select(operation => new Candidate(operation))
        .GroupBy(candidate => candidate.Operation.Method)
        .ToFrozenDictionary(group => group.Key, group => group.OrderByDescending(c => c.LiteralCount).ToArray());

    internal static RouteOperation? Match(string? method, string? path, out Dictionary<string, string> captures)
    {
        captures = new(StringComparer.Ordinal);
        if (method == null || string.IsNullOrEmpty(path) || path[0] != '/' ||
            !ByMethod.TryGetValue(method.ToUpperInvariant(), out var candidates)) return null;

        var segments = path[1..].TrimEnd('/').Split('/');
        foreach (var candidate in candidates)
            if (candidate.TryMatch(segments, out var values))
            {
                captures = values;
                return candidate.Operation;
            }
        return null;
    }
}
