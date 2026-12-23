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

    internal Task AddCustomerAsync(string username) =>
        client.AdminAddUserToGroupAsync(new AdminAddUserToGroupRequest
        {
            UserPoolId = poolId,
            Username = username,
            GroupName = "Customer"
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

    internal async Task<IReadOnlyDictionary<string, string>?> FindAttributesAsync(string username)
    {
        var escaped = username.Replace("\\", "\\\\").Replace("\"", "\\\"");
        var request = new ListUsersRequest { UserPoolId = poolId, Filter = $"username = \"{escaped}\"" };
        do
        {
            var page = await client.ListUsersAsync(request);
            var match = page.Users?.SingleOrDefault(user => user.Username == username);
            if (match != null)
                return match.Attributes.ToDictionary(attribute => attribute.Name, attribute => attribute.Value);
            request.PaginationToken = page.PaginationToken;
        } while (!string.IsNullOrEmpty(request.PaginationToken));

        return null;
    }
}
