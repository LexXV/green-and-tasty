using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;

namespace APIHandler.Accounts;

internal sealed class CognitoIdentityRepository(IAmazonCognitoIdentityProvider client, string poolId, string clientId)
{
    internal async Task<string> SignUpAsync(Registration registration)
    {
        var result = await client.SignUpAsync(new SignUpRequest
        {
            ClientId = clientId,
            Username = registration.Email,
            Password = registration.Password,
            UserAttributes =
            [
                new() { Name = "email", Value = registration.Email },
                new() { Name = "given_name", Value = registration.FirstName },
                new() { Name = "family_name", Value = registration.LastName }
            ]
        });
        return result.UserSub;
    }

    internal Task ConfirmAsync(string username) =>
        client.AdminConfirmSignUpAsync(new AdminConfirmSignUpRequest
        {
            UserPoolId = poolId,
            Username = username
        });

    internal Task AddCustomerAsync(string username) => AddToGroupAsync(username, "Customer");

    internal Task AddWaiterAsync(string username) => AddToGroupAsync(username, "Waiter");

    private Task AddToGroupAsync(string username, string group) =>
        client.AdminAddUserToGroupAsync(new AdminAddUserToGroupRequest
        {
            UserPoolId = poolId,
            Username = username,
            GroupName = group
        });

    internal Task RemoveWaiterAsync(string username) =>
        client.AdminRemoveUserFromGroupAsync(new AdminRemoveUserFromGroupRequest
        {
            UserPoolId = poolId,
            Username = username,
            GroupName = "Waiter"
        });

    internal async Task<(string IdToken, string AccessToken)> AuthenticateAsync(string email, string password)
    {
        try
        {
            var result = await client.InitiateAuthAsync(new InitiateAuthRequest
            {
                ClientId = clientId,
                AuthFlow = AuthFlowType.USER_PASSWORD_AUTH,
                AuthParameters = new Dictionary<string, string>
                {
                    ["USERNAME"] = email,
                    ["PASSWORD"] = password
                }
            });
            var tokens = result.AuthenticationResult;
            if (tokens == null || string.IsNullOrWhiteSpace(tokens.IdToken) || string.IsNullOrWhiteSpace(tokens.AccessToken))
                throw new InvalidOperationException("Authentication returned incomplete tokens.");
            return (tokens.IdToken, tokens.AccessToken);
        }
        catch (Exception error) when (error is NotAuthorizedException or UserNotFoundException)
        {
            throw new DomainException(401, "Invalid email or password.");
        }
    }

    internal Task UpdateNamesAsync(string email, ProfileUpdate names) =>
        client.AdminUpdateUserAttributesAsync(new AdminUpdateUserAttributesRequest
        {
            UserPoolId = poolId,
            Username = email,
            UserAttributes =
            [
                new() { Name = "given_name", Value = names.FirstName },
                new() { Name = "family_name", Value = names.LastName }
            ]
        });

    internal Task ChangePasswordAsync(PasswordChange change) =>
        client.ChangePasswordAsync(new ChangePasswordRequest
        {
            AccessToken = change.AccessToken,
            PreviousPassword = change.OldPassword,
            ProposedPassword = change.NewPassword
        });

    internal Task<IReadOnlyDictionary<string, string>?> FindAttributesAsync(string username) =>
        FindAsync("username", username);

    internal Task<IReadOnlyDictionary<string, string>?> FindByEmailAsync(string email) =>
        FindAsync("email", email);

    internal Task<IReadOnlyDictionary<string, string>?> FindBySubjectAsync(string subject) =>
        FindAsync("sub", subject);

    internal async IAsyncEnumerable<IReadOnlyDictionary<string, string>> ByFirstNameAsync(string prefix)
    {
        await foreach (var users in PagesAsync($"given_name ^= \"{Escape(prefix)}\""))
            foreach (var user in users)
                yield return user.Attributes.ToDictionary(attribute => attribute.Name, attribute => attribute.Value);
    }

    private static string Escape(string value) => value.Replace("\\", "\\\\").Replace("\"", "\\\"");

    private async Task<IReadOnlyDictionary<string, string>?> FindAsync(string field, string value)
    {
        await foreach (var users in PagesAsync($"{field} = \"{Escape(value)}\""))
        {
            var match = users.SingleOrDefault(user => field == "username"
                ? user.Username == value
                : user.Attributes.Any(attribute => attribute.Name == field && attribute.Value == value));
            if (match != null)
                return match.Attributes.ToDictionary(attribute => attribute.Name, attribute => attribute.Value);
        }
        return null;
    }

    private async IAsyncEnumerable<List<UserType>> PagesAsync(string filter)
    {
        var request = new ListUsersRequest { UserPoolId = poolId, Filter = filter };
        do
        {
            var page = await client.ListUsersAsync(request);
            if (page.Users is { Count: > 0 }) yield return page.Users;
            request.PaginationToken = page.PaginationToken;
        } while (!string.IsNullOrEmpty(request.PaginationToken));
    }
}
