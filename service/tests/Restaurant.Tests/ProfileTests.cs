using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Moq;
using Cognito = Amazon.CognitoIdentityProvider.Model;
using Dynamo = Amazon.DynamoDBv2.Model;
using Lambda = APIHandler.Function;

namespace Restaurant.Tests;

public class ProfileTests
{
    private const string Pool = "us-west-2_fixture";
    private const string Client = "fixture-client";
    private const string Table = "fixture-profile-images";
    private const string Bucket = "private-fixture-images";
    private const string NewPassword = "Changed2!";
    private const string Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=";
    private const string PriorPng = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNgYAAAAAMAASsJTYQAAAAASUVORK5CYII=";
    private const string DataUrl = "data:image/png;base64," + Png;
    private const string Uploaded = "Photo was uploaded successfully!";
    private const string Update = "AdminUpdateUserAttributes";
    private const string Change = "ChangePassword";
    private const string Sign = "GetPreSignedURL";

    private sealed record Account(string Subject, string Email, string First, string Last, string Password)
    {
        public string Key => "profile-img/user_" + Subject;
        public string IdToken => "fixture-id-" + Subject;
        public string AccessToken => "fixture-access-" + Subject;
    }

    private static readonly Account P = new("P", "p@example.com", "Paige", "Lake", "Fixture1!");
    private static readonly Account Q = new("Q", "q@example.com", "Robin", "Wood", "Other3!");
    private static readonly Account Edited = P with { First = "Jo-Anne", Last = "O'Neil" };
    private static readonly Account Changed = Edited with { Password = NewPassword };

    private static APIGatewayProxyRequest Request(string method, string path, object? body = null) => new()
    {
        HttpMethod = method,
        Path = path,
        Headers = new Dictionary<string, string>(),
        Body = body == null ? null : JsonSerializer.Serialize(body)
    };

    private static APIGatewayProxyRequest AsP(APIGatewayProxyRequest request, string? omit = null, string? token = null)
    {
        var claims = new Dictionary<string, string> { ["sub"] = P.Subject };
        if (request.Path == "/me" && request.HttpMethod == "PUT") claims["email"] = P.Email;
        if (request.HttpMethod == "GET")
        {
            claims["cognito:username"] = P.Email;
            claims["cognito:groups"] = "Customer";
        }
        if (omit != null) claims.Remove(omit);
        request.Headers["Authorization"] = "Bearer " + (token ?? P.IdToken);
        request.RequestContext = new APIGatewayProxyRequest.ProxyRequestContext
        {
            Authorizer = new APIGatewayCustomAuthorizerContext { Claims = claims }
        };
        return request;
    }

    private static APIGatewayProxyRequest Put(string path, object? fields, string? omit = null) =>
        AsP(Request("PUT", path, fields), omit);

    private static APIGatewayProxyRequest Names(Account person, string? omit = null) =>
        Put("/me", new { firstName = person.First, lastName = person.Last }, omit);

    private static APIGatewayProxyRequest Password(object? fields) => Put("/me/change-password", fields);

    private static APIGatewayProxyRequest ValidPassword() =>
        Password(new { oldPassword = P.Password, newPassword = NewPassword, accessToken = P.AccessToken });

    private static APIGatewayProxyRequest Image(string? data, string? omit = null) =>
        Put("/me/profile-image", new { base64Image = data }, omit);

    private static APIGatewayProxyRequest AnonymousImageGet(Account account) =>
        Request("GET", $"/users/{Uri.EscapeDataString(account.Subject)}/profile-image");

    private static APIGatewayProxyRequest NameGet(string id) =>
        AsP(Request("GET", $"/users/{Uri.EscapeDataString(id)}/name"));

    private static void Fields(JsonElement body, params string[] keys)
    {
        Assert.Equal(JsonValueKind.Object, body.ValueKind);
        Assert.True(keys.Order().SequenceEqual(body.EnumerateObject().Select(p => p.Name).Order()));
        foreach (var key in keys)
        {
            Assert.Equal(JsonValueKind.String, body.GetProperty(key).ValueKind);
            Assert.False(string.IsNullOrWhiteSpace(body.GetProperty(key).GetString()));
        }
    }

    private static JsonElement Check(APIGatewayProxyResponse response, int status, bool direct)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        if (!direct) Assert.Equal("*", response.Headers["Access-Control-Allow-Origin"]);
        Assert.False(response.IsBase64Encoded);
        using var document = JsonDocument.Parse(response.Body);
        var body = document.RootElement;
        if (status is 404 or 500)
        {
            Fields(body, "error");
            Assert.True(body.GetProperty("error").GetString() == (status == 404 ? "Not Found" : "Internal server error"));
        }
        if (status is 400 or 401)
        {
            if (body.ValueKind == JsonValueKind.String)
                Assert.False(string.IsNullOrWhiteSpace(body.GetString()));
            else if (body.ValueKind == JsonValueKind.Object && body.TryGetProperty("errors", out var errors))
            {
                Assert.Equal(400, status);
                Assert.Equal(JsonValueKind.Object, errors.ValueKind);
                Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("title").GetString()));
                Assert.NotEmpty(errors.EnumerateObject());
                foreach (var field in errors.EnumerateObject())
                {
                    Assert.Equal(JsonValueKind.Array, field.Value.ValueKind);
                    Assert.NotEmpty(field.Value.EnumerateArray());
                    foreach (var value in field.Value.EnumerateArray())
                        Assert.False(string.IsNullOrWhiteSpace(value.GetString()));
                }
            }
            else Fields(body, body.ValueKind == JsonValueKind.Object && body.TryGetProperty("message", out _)
                ? "message" : "error");
        }
        return body.Clone();
    }

    private static void Scalar(JsonElement body, string expected)
    {
        Assert.Equal(JsonValueKind.String, body.ValueKind);
        Assert.True(body.GetString() == expected);
    }

    private static async Task SaveNames(ProfileFixture fixture, Account account)
    {
        var body = await fixture.Invoke(Names(account), 200, required: Update, after: account);
        Fields(body, "message");
    }

    private static async Task ReadMe(ProfileFixture fixture, string? token = null)
    {
        var body = await fixture.Invoke(AsP(Request("GET", "/me"), token: token), 200, required: "ListUsers");
        Fields(body, "id", "firstName", "lastName", "email", "role");
        Assert.True(body.GetProperty("id").GetString() == P.Subject);
        Assert.True(body.GetProperty("firstName").GetString() == Edited.First);
        Assert.True(body.GetProperty("lastName").GetString() == Edited.Last);
        Assert.True(body.GetProperty("email").GetString() == P.Email);
        Assert.True(body.GetProperty("role").GetString() == "Customer");
    }

    [Fact, Trait("CaseId", "API-M3B-NAME-SAVE")]
    public Task SaveBothNames() => SaveNames(new ProfileFixture(), Edited);

    [Fact, Trait("CaseId", "API-M3B-NAME-MIN")]
    public Task MinimumNames() => SaveNames(new ProfileFixture(), P with { First = "Al", Last = "Li" });

    [Fact, Trait("CaseId", "API-M3B-NAME-MAX")]
    public Task MaximumNames() => SaveNames(new ProfileFixture(), P with
    {
        First = new string('A', 50), Last = new string('b', 50)
    });

    [Fact, Trait("CaseId", "API-M3B-NAME-READBACK")]
    public async Task ReadBackNames()
    {
        var fixture = new ProfileFixture();
        await SaveNames(fixture, Edited);
        await ReadMe(fixture);
    }

    private static async Task InvalidNames(bool first, params string[] values)
    {
        foreach (var value in values)
        {
            var invalid = first ? Edited with { First = value } : Edited with { Last = value };
            await new ProfileFixture().Invoke(Names(invalid), 400);
        }
    }

    [Fact, Trait("CaseId", "API-M3B-NAME-FIRST-SHORT")]
    public Task ShortFirst() => InvalidNames(true, "A");

    [Fact, Trait("CaseId", "API-M3B-NAME-LAST-SHORT")]
    public Task ShortLast() => InvalidNames(false, "B");

    [Fact, Trait("CaseId", "API-M3B-NAME-FIRST-LONG")]
    public Task LongFirst() => InvalidNames(true, new string('A', 51));

    [Fact, Trait("CaseId", "API-M3B-NAME-LAST-LONG")]
    public Task LongLast() => InvalidNames(false, new string('B', 51));

    [Fact, Trait("CaseId", "API-M3B-NAME-FIRST-CHARS")]
    public Task InvalidFirst() => InvalidNames(true, "A1", "A B", "Aé");

    [Fact, Trait("CaseId", "API-M3B-NAME-LAST-CHARS")]
    public Task InvalidLast() => InvalidNames(false, "B2", "B A", "Bé");

    [Fact, Trait("CaseId", "API-M3B-NAME-NO-SUB")]
    public Task MissingEditSubject() => new ProfileFixture().Invoke(Names(Edited, "sub"), 401);

    [Fact, Trait("CaseId", "API-M3B-NAME-NO-EMAIL")]
    public Task MissingEditEmail() => new ProfileFixture().Invoke(Names(Edited, "email"), 401);

    [Fact, Trait("CaseId", "API-M3B-NAME-FAULT")]
    public Task EditRejected() => new ProfileFixture().Invoke(Names(Edited), 500, fault: Update);

    private static async Task ChangePassword(ProfileFixture fixture)
    {
        await SaveNames(fixture, Edited);
        Fields(await fixture.Invoke(ValidPassword(), 200, required: Change, after: Changed), "message");
    }

    private static async Task<string?> SignIn(ProfileFixture fixture, string password, int status)
    {
        var request = Request("POST", "/signin", new { email = P.Email, password });
        var body = await fixture.Invoke(request, status, required: "InitiateAuth");
        if (status != 200) return null;
        Fields(body, "message", "idToken", "accessToken");
        var token = body.GetProperty("idToken").GetString();
        Assert.True(token == fixture.FreshId);
        Assert.True(body.GetProperty("accessToken").GetString() == fixture.FreshAccess);
        return token;
    }

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-SAVE")]
    public Task SavePassword() => ChangePassword(new ProfileFixture());

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-BODY")]
    public Task MissingPasswordBody() => new ProfileFixture().Invoke(Password(null), 400);

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-OLD")]
    public Task EmptyOldPassword() => new ProfileFixture().Invoke(
        Password(new { oldPassword = "", newPassword = NewPassword, accessToken = P.AccessToken }), 400);

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-NEW")]
    public Task MissingNewPassword() => new ProfileFixture().Invoke(
        Password(new { oldPassword = P.Password, accessToken = P.AccessToken }), 400);

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-TOKEN")]
    public Task MissingAccessToken() => new ProfileFixture().Invoke(
        Password(new { oldPassword = P.Password, newPassword = NewPassword }), 400);

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-FAULT")]
    public async Task PasswordRejected()
    {
        var fixture = new ProfileFixture();
        await fixture.Invoke(ValidPassword(), 500, fault: Change);
        await SignIn(fixture, P.Password, 200);
        await SignIn(fixture, NewPassword, 401);
    }

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-SIGNIN")]
    public async Task NewPasswordWorks()
    {
        var fixture = new ProfileFixture();
        await ChangePassword(fixture);
        await SignIn(fixture, NewPassword, 200);
    }

    [Fact, Trait("CaseId", "API-M3B-PASSWORD-ME")]
    public async Task FreshSessionKeepsProfile()
    {
        var fixture = new ProfileFixture();
        await ChangePassword(fixture);
        var token = await SignIn(fixture, NewPassword, 200);
        await ReadMe(fixture, token);
    }

    [Theory]
    [InlineData("userId")]
    [InlineData("imageKey")]
    public void RecorderRejectsExplicitFalse(string field)
    {
        var value = field == "userId" ? P.Subject : P.Key;
        Assert.Equal(value, ProfileFixture.Text(new() { S = value }));
        Assert.Throws<InvalidOperationException>(() =>
            ProfileFixture.Text(new() { S = value, BOOL = false }));
    }

    [Fact, Trait("CaseId", "API-M3B-IMAGE-EMPTY")]
    public async Task AnonymousImageWithoutMapping()
    {
        var fixture = ProfileFixture.ForEmptyImage();
        var body = await fixture.Invoke(AnonymousImageGet(P), 200, required: "GetItem");
        Scalar(body, "Profile image is not uploaded so far.");
    }

    [Fact, Trait("CaseId", "API-M3B-IMAGE-READ")]
    public Task AnonymousMappedImage() =>
        new ProfileFixture().Invoke(AnonymousImageGet(P), 200, required: "GetItem", signed: true);

    [Fact, Trait("CaseId", "API-M3B-IMAGE-ID")]
    public Task MissingImageId() => new ProfileFixture().Invoke(
        Request("GET", "/users/{id}/profile-image"), 400, direct: "HandleProfileImageReadAsync");

    [Fact, Trait("CaseId", "API-M3B-IMAGE-PATH")]
    public Task EmptyImageSegment() => new ProfileFixture().Invoke(Request("GET", "/users//profile-image"), 404);

    [Fact, Trait("CaseId", "API-M3B-IMAGE-LOOKUP-FAULT")]
    public Task MappingReadFailed() =>
        new ProfileFixture().Invoke(AnonymousImageGet(P), 500, fault: "GetItem");

    [Fact, Trait("CaseId", "API-M3B-IMAGE-SIGN-FAULT")]
    public Task SigningFailed() =>
        new ProfileFixture().Invoke(AnonymousImageGet(P), 500, required: "GetItem", fault: Sign);

    private static async Task Upload(ProfileFixture fixture, string data)
    {
        var body = await fixture.Invoke(Image(data), 200, required: "PutObject", upload: Png);
        Scalar(body, Uploaded);
    }

    [Fact, Trait("CaseId", "API-M3B-IMAGE-RAW")]
    public Task FirstRawUpload() => Upload(new ProfileFixture(withImage: false), Png);

    [Fact, Trait("CaseId", "API-M3B-IMAGE-DATA")]
    public Task FirstDataUrlUpload() => Upload(new ProfileFixture(withImage: false), DataUrl);

    [Fact, Trait("CaseId", "API-M3B-IMAGE-REPLACE")]
    public Task ReplaceDifferentImage() => Upload(new ProfileFixture(), Png);

    [Fact, Trait("CaseId", "API-M3B-IMAGE-IDENTICAL")]
    public async Task SameBytesInDataUrl()
    {
        var fixture = new ProfileFixture(withImage: false);
        await Upload(fixture, Png);
        await fixture.Invoke(Image(DataUrl), 200, upload: Png, signed: true);
    }

    [Fact, Trait("CaseId", "API-M3B-IMAGE-NULL")]
    public async Task NullImagePayload()
    {
        await new ProfileFixture().Invoke(Put("/me/profile-image", null), 400);
        await new ProfileFixture().Invoke(Image(null), 400);
    }

    [Fact, Trait("CaseId", "API-M3B-IMAGE-NO-SUB")]
    public Task MissingImageSubject() => new ProfileFixture().Invoke(Image(Png, "sub"), 401);

    [Fact, Trait("CaseId", "API-M3B-IMAGE-MALFORMED")]
    public Task MalformedBase64() => new ProfileFixture().Invoke(Image("%%%invalid%%%"), 500);

    [Fact, Trait("CaseId", "API-M3B-IMAGE-WRITE-FAULT")]
    public Task ObjectWriteFailed() =>
        new ProfileFixture(withImage: false).Invoke(Image(Png), 500, fault: "PutObject");

    [Fact, Trait("CaseId", "API-M3B-LOOKUP-NAME")]
    public async Task RequestedSubjectName()
    {
        var body = await new ProfileFixture().Invoke(NameGet(Q.Subject), 200, required: "ListUsers");
        Fields(body, "name");
        Assert.True(body.GetProperty("name").GetString() == $"{Q.First} {Q.Last}");
    }

    [Fact, Trait("CaseId", "API-M3B-LOOKUP-FALLBACK")]
    public async Task UnknownSubject()
    {
        var body = await new ProfileFixture().Invoke(NameGet("absent"), 200, required: "ListUsers");
        Fields(body, "name");
        Assert.True(body.GetProperty("name").GetString() == "Anonymous User");
    }

    [Fact, Trait("CaseId", "API-M3B-LOOKUP-ID")]
    public Task MissingNameId() => new ProfileFixture().Invoke(
        AsP(Request("GET", "/users/{id}/name")), 400, direct: "HandleNameReadAsync");

    [Fact, Trait("CaseId", "API-M3B-LOOKUP-PATH")]
    public Task EmptyNameSegment() => new ProfileFixture().Invoke(NameGet(""), 404);

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2030, 1, 7, 10, 0, 0, TimeSpan.Zero);
    }

    // Only the SDK boundary is substituted. Leave serialization, routing, storage mapping
    // and identity handling in the Lambda. DispatchProxy also works before the S3 package exists.
    public class RecordingClient : DispatchProxy
    {
        internal Func<MethodInfo, object?[], object?> Call { get; set; } = null!;
        protected override object? Invoke(MethodInfo? method, object?[]? args) => Call(method!, args!);
    }

    private sealed class ProfileFixture
    {
        private readonly Lambda function;
        private readonly Dictionary<string, Account> accounts = new() { [P.Subject] = P, [Q.Subject] = Q };
        private readonly Dictionary<string, string> mappings = new() { [Q.Subject] = Q.Key };
        private readonly Dictionary<string, string> objects = new() { [Q.Key] = Png };
        private readonly List<string> attempts = [];
        private readonly List<string> accepted = [];
        private readonly List<string> allowed = [];
        private readonly List<string> injected = [];
        private string? faultAt;
        private string? fixtureError;
        private string? signedUrl;
        private string? expectedUpload;
        private Account? expectedEdit;
        private string? expectedLogin;
        public string FreshId { get; } = "fresh-id-" + Guid.NewGuid().ToString("N");
        public string FreshAccess { get; } = "fresh-access-" + Guid.NewGuid().ToString("N");

        public static ProfileFixture ForEmptyImage() => new(withImage: false, firstAssertion: true);

        public ProfileFixture(bool withImage = true, bool firstAssertion = false)
        {
            if (withImage)
            {
                mappings.Add(P.Subject, P.Key);
                objects.Add(P.Key, PriorPng);
            }

            var cognito = (IAmazonCognitoIdentityProvider)ClientFor(typeof(IAmazonCognitoIdentityProvider));
            var s3 = Type.GetType("Amazon.S3.IAmazonS3, AWSSDK.S3");
            if (firstAssertion && s3 == null)
            {
                // The unbound route can already be exercised. A 200 alone cannot pass,
                // since the mapping read below must also have reached the recording table.
                function = new Lambda(cognito, Pool, Client);
                return;
            }

            if (s3 == null) throw new InvalidOperationException("The profile fixture requires the S3 SDK.");
            var constructor = typeof(Lambda).GetConstructor(
                [typeof(IAmazonCognitoIdentityProvider), typeof(string), typeof(string), typeof(IAmazonDynamoDB),
                 s3, typeof(string), typeof(string), typeof(TimeProvider)])
                ?? throw new InvalidOperationException("Missing public profile injection constructor.");
            function = (Lambda)constructor.Invoke(
                [cognito, Pool, Client, ClientFor(typeof(IAmazonDynamoDB)), ClientFor(s3), Table, Bucket, new FixedClock()]);
        }

        private object ClientFor(Type type)
        {
            var proxy = (RecordingClient)DispatchProxy.Create(type, typeof(RecordingClient));
            proxy.Call = Record;
            return proxy;
        }

        private Task<APIGatewayProxyResponse> Direct(string method, APIGatewayProxyRequest request)
        {
            var handler = typeof(Lambda).GetMethod(method, [typeof(APIGatewayProxyRequest)])
                ?? throw new InvalidOperationException($"Missing public {method} handler.");
            return (Task<APIGatewayProxyResponse>)handler.Invoke(function, [request])!;
        }

        public async Task<JsonElement> Invoke(APIGatewayProxyRequest request, int status, string? required = null,
            string? fault = null, Account? after = null, string? upload = null, bool signed = false, string? direct = null)
        {
            var before = accounts[P.Subject];
            var prior = objects.GetValueOrDefault(P.Key);
            attempts.Clear();
            accepted.Clear();
            injected.Clear();
            allowed.Clear();
            faultAt = fault;
            signedUrl = null;
            expectedUpload = fault == "PutObject" ? Png : upload;
            expectedEdit = fault == Update ? Edited : after;
            if (request.Body != null) request.Headers["Content-Type"] = "application/json";
            if (required != null) allowed.Add(required);
            if (fault != null) allowed.Add(fault);
            if (signed) allowed.Add(Sign);
            if (required == "GetItem" && (signed || fault == Sign)) allowed.Add("GetObject");
            if (upload != null || fault == "PutObject")
            {
                allowed.AddRange(["GetItem", "GetObject", "PutObject", "PutItem"]);
            }
            if (request.Path == "/signin")
            {
                using var input = JsonDocument.Parse(request.Body
                    ?? throw new InvalidOperationException("The sign-in fixture requires a request body."));
                expectedLogin = input.RootElement.GetProperty("password").GetString();
            }

            var response = direct == null
                ? await function.FunctionHandler(request, Mock.Of<ILambdaContext>())
                : await Direct(direct, request);
            // Dispatch can translate exceptions into a generic 500. Check the recorder independently.
            Assert.Null(fixtureError);
            var body = Check(response, status, direct != null);
            if (required != null) Assert.Contains(required, attempts);
            if (fault == null) Assert.Empty(injected);
            else Assert.Equal(fault, Assert.Single(injected));

            if (signed)
            {
                Fields(body, "presignedUrl");
                Assert.NotNull(signedUrl);
                Assert.True(body.GetProperty("presignedUrl").GetString() == signedUrl);
            }
            else Assert.Null(signedUrl);

            if (after != null) Assert.Equal(required, Assert.Single(accepted));
            else if (upload != null)
            {
                // A same-key write with the original bytes is permitted for an identical upload.
                if (prior != upload) Assert.Contains("PutObject", accepted);
                if (prior == null) Assert.Contains("PutItem", accepted);
                Assert.All(accepted, operation => Assert.Contains(operation, new[] { "PutObject", "PutItem" }));
            }
            else Assert.Empty(accepted);

            Assert.True(accounts[P.Subject] == (after ?? before));
            Assert.True(accounts[Q.Subject] == Q);
            Assert.True(accounts.Keys.Order().SequenceEqual(new[] { P.Subject, Q.Subject }));
            var expected = upload ?? prior;
            var subjects = expected == null ? new[] { Q.Subject } : new[] { P.Subject, Q.Subject };
            Assert.True(mappings.Keys.Order().SequenceEqual(subjects));
            Assert.True(objects.Keys.Order().SequenceEqual(subjects.Select(id => accounts[id].Key)));
            Assert.True(mappings.GetValueOrDefault(P.Subject) == (expected == null ? null : P.Key));
            Assert.True(objects.GetValueOrDefault(P.Key) == expected);
            Assert.True(mappings[Q.Subject] == Q.Key && objects[Q.Key] == Png);
            return body;
        }

        private sealed class Rejection(Exception cause) : Exception
        {
            public Exception Cause { get; } = cause;
        }

        private static void Require(bool valid)
        {
            if (!valid) throw new InvalidOperationException("Unexpected provider input.");
        }

        private void BeforeAcceptance(string operation)
        {
            if (operation != faultAt) return;
            injected.Add(operation);
            throw new Rejection(new InvalidOperationException("Private provider failure."));
        }

        private object? Record(MethodInfo method, object?[] args)
        {
            var operation = method.Name.EndsWith("Async", StringComparison.Ordinal) ? method.Name[..^5] : method.Name;
            attempts.Add(operation);
            try
            {
                Require(allowed.Contains(operation));
                var asyncResult = method.ReturnType.IsGenericType &&
                    method.ReturnType.GetGenericTypeDefinition() == typeof(Task<>);
                var resultType = asyncResult ? method.ReturnType.GenericTypeArguments[0] : method.ReturnType;
                object result = operation switch
                {
                    Update or Change or "InitiateAuth" or "ListUsers" => Identity(operation, args[0]!),
                    "GetItem" or "PutItem" => TableRequest(operation, args),
                    "GetObject" or "PutObject" or Sign => Storage(operation, args, resultType),
                    _ => throw new InvalidOperationException("Unexpected provider operation.")
                };
                Require(resultType.IsInstanceOfType(result));
                return asyncResult
                    ? typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, [result])
                    : result;
            }
            catch (Rejection rejection)
            {
                throw rejection.Cause;
            }
            catch (Exception error)
            {
                fixtureError ??= $"Unexpected {operation} request or response ({error.GetType().Name}).";
                throw;
            }
        }

        private object Identity(string operation, object request)
        {
            var current = accounts[P.Subject];
            switch (request)
            {
                case Cognito.AdminUpdateUserAttributesRequest edit:
                {
                    Require(edit.UserPoolId == Pool && edit.Username == current.Email);
                    var values = edit.UserAttributes.ToDictionary(a => a.Name, a => a.Value);
                    Require(values.Count == 2 && values["given_name"] == expectedEdit!.First &&
                        values["family_name"] == expectedEdit!.Last);
                    BeforeAcceptance(operation);
                    accounts[P.Subject] = current with { First = values["given_name"], Last = values["family_name"] };
                    accepted.Add(operation);
                    return new Cognito.AdminUpdateUserAttributesResponse();
                }
                case Cognito.ChangePasswordRequest change:
                {
                    Require(change.AccessToken == current.AccessToken && change.PreviousPassword == current.Password &&
                        change.ProposedPassword == NewPassword);
                    BeforeAcceptance(operation);
                    accounts[P.Subject] = current with { Password = change.ProposedPassword };
                    accepted.Add(operation);
                    return new Cognito.ChangePasswordResponse();
                }
                case Cognito.InitiateAuthRequest login:
                {
                    Require(login.ClientId == Client && login.AuthFlow == AuthFlowType.USER_PASSWORD_AUTH);
                    Require(login.AuthParameters["USERNAME"] == current.Email &&
                        login.AuthParameters["PASSWORD"] == expectedLogin);
                    if (expectedLogin != current.Password)
                        throw new Rejection(new Cognito.NotAuthorizedException("Rejected fixture credential."));
                    return new Cognito.InitiateAuthResponse
                    {
                        AuthenticationResult = new Cognito.AuthenticationResultType
                        {
                            IdToken = FreshId, AccessToken = FreshAccess
                        }
                    };
                }
                case Cognito.ListUsersRequest list:
                {
                    Require(list.UserPoolId == Pool && string.IsNullOrEmpty(list.PaginationToken));
                    IEnumerable<Account> found = accounts.Values;
                    if (!string.IsNullOrEmpty(list.Filter))
                    {
                        var filter = Regex.Match(list.Filter.Trim(), "^([a-z]+)\\s*=\\s*\"([^\"]+)\"$");
                        var field = filter.Groups[1].Value;
                        var value = filter.Groups[2].Value;
                        Require(filter.Success && field is "username" or "sub" or "email");
                        found = found.Where(a => (field == "sub" ? a.Subject : a.Email) == value);
                    }
                    return new Cognito.ListUsersResponse
                    {
                        Users = found.Select(account => new Cognito.UserType
                        {
                            Username = account.Email, Enabled = true, UserStatus = UserStatusType.CONFIRMED,
                            Attributes =
                            [
                                new() { Name = "sub", Value = account.Subject },
                                new() { Name = "email", Value = account.Email },
                                new() { Name = "given_name", Value = account.First },
                                new() { Name = "family_name", Value = account.Last }
                            ]
                        }).ToList()
                    };
                }
                default: throw new InvalidOperationException("Unexpected identity request.");
            }
        }

        public static string Text(Dynamo.AttributeValue attribute)
        {
            Require(attribute.S != null && attribute.N == null && attribute.B == null &&
                attribute.BOOL is null && attribute.NULL != true &&
                attribute.BS is not { Count: > 0 } && attribute.SS is not { Count: > 0 } &&
                attribute.NS is not { Count: > 0 } && attribute.L is not { Count: > 0 } &&
                attribute.M is not { Count: > 0 });
            return attribute.S!;
        }

        private object TableRequest(string operation, object?[] args)
        {
            var (table, data) = args[0] switch
            {
                Dynamo.GetItemRequest get => (get.TableName, get.Key),
                Dynamo.PutItemRequest put => (put.TableName, put.Item),
                string name => (name, (Dictionary<string, Dynamo.AttributeValue>)args[1]!),
                _ => throw new InvalidOperationException("Unexpected table request.")
            };
            Require(table == Table && Text(data["userId"]) == P.Subject);
            if (operation == "GetItem")
            {
                Require(data.Count == 1);
                BeforeAcceptance(operation);
                var result = new Dynamo.GetItemResponse();
                if (mappings.TryGetValue(P.Subject, out var key))
                {
                    result.Item = new Dictionary<string, Dynamo.AttributeValue>
                    {
                        ["userId"] = new() { S = P.Subject }, ["imageKey"] = new() { S = key }
                    };
                }
                return result;
            }

            var mappedKey = Text(data["imageKey"]);
            Require(data.Count == 2 && mappedKey == P.Key);
            mappings[P.Subject] = mappedKey;
            accepted.Add(operation);
            return new Dynamo.PutItemResponse();
        }

        private object Storage(string operation, object?[] args, Type resultType)
        {
            var request = args[0]!;
            object? Read(string name) => request.GetType().GetProperty(name)?.GetValue(request);
            var bucket = request as string ?? (string?)Read("BucketName");
            var key = request is string ? (string?)args[1] : (string?)Read("Key");
            Require(bucket == Bucket && key == P.Key);

            if (operation == Sign)
            {
                Require(Read("Verb")?.ToString() == "GET" && mappings[P.Subject] == key && objects.ContainsKey(key!));
                var expiration = (DateTime)Read("Expires")!;
                Require(expiration.ToUniversalTime() == new DateTime(2030, 1, 7, 11, 0, 0, DateTimeKind.Utc));
                BeforeAcceptance(operation);
                signedUrl = $"https://fixture.invalid/{Guid.NewGuid():N}";
                return signedUrl;
            }

            if (operation == "GetObject" && !objects.ContainsKey(key!))
            {
                var errorType = resultType.Assembly.GetType("Amazon.S3.AmazonS3Exception", throwOnError: true)!;
                var error = (Exception)Activator.CreateInstance(errorType, ["Missing fixture object."])!;
                errorType.GetProperty("StatusCode")!.SetValue(error, HttpStatusCode.NotFound);
                errorType.GetProperty("ErrorCode")!.SetValue(error, "NoSuchKey");
                throw new Rejection(error);
            }

            var response = Activator.CreateInstance(resultType)!;
            resultType.GetProperty("HttpStatusCode")!.SetValue(response, HttpStatusCode.OK);
            if (operation == "GetObject")
            {
                var stream = new MemoryStream(Convert.FromBase64String(objects[key!]), writable: false);
                resultType.GetProperty("ResponseStream")!.SetValue(response, stream);
                return response;
            }

            Require(Read("CannedACL")?.ToString() is null or "" or "private");
            if (Read("Grants") is System.Collections.IEnumerable grants) Require(!grants.Cast<object>().Any());
            using var buffer = new MemoryStream();
            ((Stream)Read("InputStream")!).CopyTo(buffer);
            var bytes = Convert.ToBase64String(buffer.ToArray());
            Require(bytes == expectedUpload);
            BeforeAcceptance(operation);
            objects[key!] = bytes;
            accepted.Add(operation);
            return response;
        }
    }
}
