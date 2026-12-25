using System.Collections.Frozen;
using Amazon.Lambda.APIGatewayEvents;

namespace APIHandler.Accounts;

internal delegate Task<APIGatewayProxyResponse> AccountHandler(APIGatewayProxyRequest request, object? body);

internal sealed class AccountHandlers
{
    internal const string ReadImage = "GET /users/{id}/profile-image";
    internal const string ReadName = "GET /users/{id}/name";

    internal FrozenDictionary<string, AccountHandler> Routes { get; }

    private static string? Claim(APIGatewayProxyRequest request, string key) =>
        request.RequestContext?.Authorizer?.Claims?.TryGetValue(key, out var value) == true ? value : null;

    private static string Subject(APIGatewayProxyRequest request)
    {
        if (request.PathParameters?.TryGetValue("id", out var id) != true || string.IsNullOrWhiteSpace(id))
            throw new DomainException(400, "Provide a user ID.");
        return Uri.UnescapeDataString(id);
    }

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
                var user = await service.GetUserAsync(Claim(request, "sub"), Claim(request, "cognito:username"),
                    Claim(request, "cognito:groups"));
                return WireResponse.Json(200, user);
            },
            ["PUT /me"] = async (request, body) =>
            {
                await service.UpdateNamesAsync(Claim(request, "sub"), Claim(request, "email"), body as ProfileUpdate);
                return WireResponse.Json(200, new Message("Profile updated."));
            },
            ["PUT /me/change-password"] = async (_, body) =>
            {
                await service.ChangePasswordAsync(body as PasswordChange);
                return WireResponse.Json(200, new Message("Password changed."));
            },
            [ReadImage] = async (request, _) =>
            {
                var url = await service.GetImageAsync(Subject(request));
                return WireResponse.Json(200, url == null ? "Profile image is not uploaded so far." : new ProfileImageUrl(url));
            },
            ["PUT /me/profile-image"] = async (request, body) =>
            {
                var url = await service.UploadImageAsync(Claim(request, "sub"), body as ProfileImageWrite);
                return WireResponse.Json(200, url == null ? "Photo was uploaded successfully!" : new ProfileImageUrl(url));
            },
            [ReadName] = async (request, _) => WireResponse.Json(200, await service.GetNameAsync(Subject(request)))
        }.ToFrozenDictionary(StringComparer.Ordinal);
    }
}
