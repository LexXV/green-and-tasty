using System.Text.RegularExpressions;
using APIHandler.Storage;

namespace APIHandler.Accounts;

internal sealed class AccountService(Lazy<CognitoIdentityRepository> identity, Lazy<ProfileImageStore> images)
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

    internal Task UpdateNamesAsync(string? subject, string? email, ProfileUpdate? names)
    {
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(email))
            throw new DomainException(401, "Missing account identity.");
        if (names == null || !ValidName(names.FirstName) || !ValidName(names.LastName))
            throw new DomainException(400, "Provide valid first and last names.");

        return identity.Value.UpdateNamesAsync(email, names);
    }

    internal Task ChangePasswordAsync(PasswordChange? change)
    {
        if (change == null || string.IsNullOrWhiteSpace(change.OldPassword) ||
            string.IsNullOrWhiteSpace(change.NewPassword) || string.IsNullOrWhiteSpace(change.AccessToken))
            throw new DomainException(400, "Provide both passwords and an access token.");

        return identity.Value.ChangePasswordAsync(change);
    }

    internal async Task<UserName> GetNameAsync(string subject)
    {
        var attributes = await identity.Value.FindBySubjectAsync(subject);
        if (attributes == null || !attributes.TryGetValue("given_name", out var first) ||
            !attributes.TryGetValue("family_name", out var last) ||
            string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
            return new UserName("Anonymous User");

        return new UserName($"{first} {last}");
    }

    internal Task<string?> GetImageAsync(string subject) => images.Value.GetUrlAsync(subject);

    internal Task<string?> UploadImageAsync(string? subject, ProfileImageWrite? image)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new DomainException(401, "Missing account identity.");
        if (image?.Base64Image == null)
            throw new DomainException(400, "Provide a profile image.");

        var encoded = image.Base64Image;
        if (encoded.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            encoded = encoded[(encoded.IndexOf(',') + 1)..];
        var bytes = Convert.FromBase64String(encoded);
        return images.Value.SaveAsync(subject, bytes);
    }
}
