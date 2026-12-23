using System.Collections.Frozen;
using Amazon.Lambda.APIGatewayEvents;

namespace APIHandler.Accounts;

internal delegate Task<APIGatewayProxyResponse> AccountHandler(APIGatewayProxyRequest request, object? body);

internal sealed class AccountHandlers
{
    internal FrozenDictionary<string, AccountHandler> Routes { get; }

    public AccountHandlers(AccountService service)
    {
        Routes = new Dictionary<string, AccountHandler>
        {
            ["POST /register"] = async (_, body) =>
            {
                await service.RegisterAsync(body as Registration);
                return WireResponse.Json(200, new Message("Account created."));
            },
            ["POST /signin"] = async (_, body) =>
            {
                var tokens = await service.SignInAsync(body as SignIn);
                return WireResponse.Json(200, new SignInResult("Signed in.", tokens.IdToken, tokens.AccessToken));
            },
            ["GET /me"] = async (request, _) =>
            {
                var claims = request.RequestContext?.Authorizer?.Claims;
                string? Claim(string key) =>
                    claims != null && claims.TryGetValue(key, out var value) ? value : null;

                var user = await service.GetUserAsync(Claim("sub"), Claim("cognito:username"), Claim("cognito:groups"));
                return WireResponse.Json(200, user);
            }
        }.ToFrozenDictionary(StringComparer.Ordinal);
    }
}
