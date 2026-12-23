using System.Text.RegularExpressions;

namespace APIHandler.Accounts;

internal sealed class AccountService(Lazy<CognitoIdentityRepository> identity)
{
    private static bool ValidName(string? name) =>
        name is { Length: >= 2 and <= 50 } && Regex.IsMatch(name, @"\A[A-Za-z'-]+\z");

    private static bool ValidEmail(string? email) =>
        email is { Length: <= 254 } && Regex.IsMatch(email, @"\A[\w.\-]+@[\w\-]+(?:\.\w{2,3})+\z");

    internal async Task RegisterAsync(Registration? registration)
    {
        if (registration == null || !ValidName(registration.FirstName) || !ValidName(registration.LastName))
            throw new DomainException(400, "Provide valid first and last names.");
        if (!ValidEmail(registration.Email))
            throw new DomainException(400, "Provide a valid email address.");
        if (registration.Password is not { Length: >= 8 and <= 16 })
            throw new DomainException(400, "Use a password of 8 to 16 characters.");
        if (registration.Password != registration.ConfirmPassword)
            throw new DomainException(400, "Passwords do not match.");

        var repository = identity.Value;
        var subject = await repository.SignUpAsync(registration);
        if (string.IsNullOrWhiteSpace(subject))
            throw new InvalidOperationException("Signup returned no subject.");
        await repository.ConfirmAsync(registration.Email);
        await repository.AddCustomerAsync(registration.Email);
    }

    internal Task<(string IdToken, string AccessToken)> SignInAsync(SignIn? credentials)
    {
        if (credentials == null || !ValidEmail(credentials.Email) || string.IsNullOrWhiteSpace(credentials.Password))
            throw new DomainException(400, "Provide a valid email address and password.");

        return identity.Value.AuthenticateAsync(credentials.Email, credentials.Password);
    }

    internal async Task<User> GetUserAsync(string? subject, string? username, string? groups)
    {
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(username))
            throw new DomainException(401, "Missing account identity.");

        var memberships = (groups ?? "").Split(',', StringSplitOptions.TrimEntries);
        var role = memberships.Contains("Admin") ? "Admin"
            : memberships.Contains("Waiter") ? "Waiter"
            : memberships.Contains("Customer") ? "Customer"
            : throw new DomainException(401, "Missing account role.");

        var attributes = await identity.Value.FindAttributesAsync(username);
        if (attributes == null || !attributes.TryGetValue("sub", out var id) || id != subject)
            throw new DomainException(401, "Invalid account identity.");

        return new User(id, attributes["given_name"], attributes["family_name"], attributes["email"], role);
    }
}
