using System.Text.RegularExpressions;
using APIHandler.Accounts;
using APIHandler.Storage;

namespace APIHandler.Waiters;

internal sealed class WaiterService(Lazy<CognitoIdentityRepository> identity, Lazy<WaiterRepository> waiters,
    TimeProvider clock)
{
    private async Task<string> SubjectAsync(WaiterAssignment input)
    {
        if (input.Email is not { Length: <= 254 } ||
            !Regex.IsMatch(input.Email, @"\A[\w.\-]+@[\w\-]+(?:\.\w{2,3})+\z") ||
            string.IsNullOrWhiteSpace(input.LocationId))
            throw new DomainException(400, "Provide a valid email address and location ID.");

        var attributes = await identity.Value.FindByEmailAsync(input.Email)
            ?? throw new DomainException(404, "Account not found.");
        return attributes["sub"];
    }

    internal async Task AssignAsync(WaiterAssignment input)
    {
        var subject = await SubjectAsync(input);
        var record = new WaiterEntity(subject, input.LocationId, clock.GetUtcNow().UtcDateTime, []);
        if (!await waiters.Value.TryAssignAsync(record))
            throw new DomainException(409, "Waiter already assigned.");
        await identity.Value.AddWaiterAsync(subject);
    }

    internal async Task RemoveAsync(WaiterAssignment input)
    {
        // The location is required on the wire, but the registered email selects the assignment.
        var subject = await SubjectAsync(input);
        if (!await waiters.Value.TryRemoveAsync(subject))
            throw new DomainException(404, "Waiter assignment not found.");
        await identity.Value.RemoveWaiterAsync(subject);
    }

    internal async Task<WaiterLocation> LocationAsync(string? subject)
    {
        if (string.IsNullOrWhiteSpace(subject)) throw new DomainException(400, "Provide a user ID.");
        var record = await waiters.Value.GetAsync(subject)
            ?? throw new DomainException(404, "Waiter assignment not found.");
        return new WaiterLocation(record.LocationId);
    }

    internal async Task<List<User>> SearchAsync(string? fullName)
    {
        var parts = (fullName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is < 1 or > 2 || parts.Any(part => !Regex.IsMatch(part, @"\A[A-Za-z'-]{1,50}\z")))
            throw new DomainException(400, "Provide a first-name prefix and optional surname.");

        List<User> matches = [];
        await foreach (var account in identity.Value.ByFirstNameAsync(parts[0]))
        {
            var lastName = account["family_name"];
            if (parts.Length == 2 && !string.Equals(lastName, parts[1], StringComparison.OrdinalIgnoreCase)) continue;
            matches.Add(new User(account["sub"], account["given_name"], lastName, account["email"], "Customer"));
        }
        return matches;
    }
}
