using System.Reflection;
using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Moq;
using Lambda = APIHandler.Function;

namespace Restaurant.Tests;

public class AccountSessionTests
{
    private const string Secret = "Fixture1!";
    private const string OtherSecret = "Fixture2!";
    private const string WeakPassword = "weakfixturepwd";
    private const string Pool = "us-west-2_fixture";
    private const string Client = "fixture-client";
    private static readonly DateTimeOffset Now = new(2030, 1, 7, 10, 0, 0, TimeSpan.Zero);

    internal sealed record Account(string Subject, string Username, string Email, string First, string Last,
        string Status, string Groups)
    {
        public string IdToken => $"fixture-id-{Subject}-{Now.ToUnixTimeSeconds()}";
        public string AccessToken => $"fixture-access-{Subject}-{Now.ToUnixTimeSeconds()}";
    }

    private static readonly Account Fresh = new("R1A", "fresh@example.com", "fresh@example.com",
        "Jo-Anne", "O'Neil", "CONFIRMED", "Customer");
    private static readonly Account Customer = new("C", "customer-c", "c@example.com",
        "Casey", "Spring", "CONFIRMED", "Customer");
    private static readonly Account Waiter = new("W", "waiter-w", "w@example.com",
        "Will", "Lake", "CONFIRMED", "Waiter");
    private static readonly Account Admin = new("A", "admin-a", "a@example.com",
        "Alex", "Winter", "CONFIRMED", "Admin");

    private static Dictionary<string, string> Registration(Account account, string password = Secret) => new()
    {
        ["firstName"] = account.First, ["lastName"] = account.Last, ["email"] = account.Email,
        ["password"] = password, ["confirmPassword"] = password
    };

    private static Dictionary<string, string> SignIn(Account account, string password = Secret) => new()
    {
        ["email"] = account.Email, ["password"] = password
    };

    private static APIGatewayProxyRequest Post(string path, Dictionary<string, string> fields) => new()
    {
        HttpMethod = "POST", Path = path,
        Headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" },
        Body = JsonSerializer.Serialize(fields)
    };

    private static APIGatewayProxyRequest Me(Account account, string? omit = null, string? token = null)
    {
        var claims = new Dictionary<string, string>
        {
            ["sub"] = account.Subject, ["cognito:username"] = account.Username, ["cognito:groups"] = account.Groups
        };
        if (omit != null) claims.Remove(omit);
        return new APIGatewayProxyRequest
        {
            HttpMethod = "GET", Path = "/me",
            Headers = new Dictionary<string, string> { ["Authorization"] = "Bearer " + (token ?? account.IdToken) },
            RequestContext = new APIGatewayProxyRequest.ProxyRequestContext
            {
                Authorizer = new APIGatewayCustomAuthorizerContext { Claims = claims }
            }
        };
    }

    private static async Task<JsonElement> Invoke(Lambda function, APIGatewayProxyRequest request, int status,
        params string[] fields)
    {
        var response = await function.FunctionHandler(request, Mock.Of<ILambdaContext>());
        Assert.Equal(status, response.StatusCode);
        return CheckResponse(response, status == 200 ? fields : ["error"]);
    }

    private static JsonElement CheckResponse(APIGatewayProxyResponse response, string[] expected)
    {
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        Assert.Equal("*", response.Headers["Access-Control-Allow-Origin"]);
        Assert.False(response.IsBase64Encoded);
        using var document = JsonDocument.Parse(response.Body);
        var body = document.RootElement;
        Assert.Equal(JsonValueKind.Object, body.ValueKind);
        Assert.True(expected.Order().SequenceEqual(body.EnumerateObject().Select(field => field.Name).Order()));
        foreach (var field in expected)
        {
            Assert.Equal(JsonValueKind.String, body.GetProperty(field).ValueKind);
            Assert.False(string.IsNullOrWhiteSpace(body.GetProperty(field).GetString()));
        }
        return body.Clone();
    }

    private static void AssertSafeError(JsonElement body, params string[] sensitiveValues)
    {
        var error = body.GetProperty("error").GetString()!;
        foreach (var value in sensitiveValues.Concat(new[] { "private fixture failure", "UsernameExistsException",
            "InvalidPasswordException", "Amazon.CognitoIdentityProvider", Secret, WeakPassword, Pool, Client }))
            Assert.False(error.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    private static async Task ExpectServerError(Lambda function, APIGatewayProxyRequest request,
        bool unexpectedFault, params string[] sensitiveValues)
    {
        var body = await Invoke(function, request, 500);
        if (unexpectedFault) Assert.True(body.GetProperty("error").GetString() == "Internal server error");
        AssertSafeError(body, sensitiveValues);
    }

    [Fact, Trait("CaseId", "API-M3A-REGISTER-MISMATCH")]
    public async Task RegistrationMismatchThroughDefaultLambda()
    {
        var fields = Registration(Fresh);
        fields["confirmPassword"] = OtherSecret;
        await Invoke(new Lambda(), Post("/register", fields), 400);
    }

    [Fact, Trait("CaseId", "API-M3A-REGISTER-MISMATCH")]
    public async Task MismatchHasNoProviderEffects()
    {
        var fields = Registration(Fresh);
        fields["confirmPassword"] = OtherSecret;
        await RejectBeforeIdentity(Post("/register", fields));
    }

    private static async Task RejectBeforeIdentity(APIGatewayProxyRequest request, int status = 400)
    {
        var provider = Identity.Create(Customer);
        var before = provider.Snapshot();
        await Invoke(provider.Handler, request, status);
        provider.ExpectCalls();
        Assert.Empty(provider.Writes);
        Assert.True(before.SequenceEqual(provider.Snapshot()));
    }

    private static async Task CheckInvalidFields(string key, IEnumerable<string?> values, bool signingIn = false)
    {
        foreach (var value in values)
        {
            var fields = signingIn ? SignIn(Fresh) : Registration(Fresh);
            if (value == null) fields.Remove(key);
            else fields[key] = value;
            await RejectBeforeIdentity(Post(signingIn ? "/signin" : "/register", fields));
        }
    }

    private static string?[] InvalidNames => [null, "", "A", new string('A', 51), "A B", "B7", "Éva"];
    private static string Email(int length) => new string('a', length - "@example.com".Length) + "@example.com";
    private static string?[] InvalidEmails => [null, "", "missing", "@example.com", "x@example", "x@a.b",
        "a@bad domain.com", "a@domain.toolong", Email(255)];

    [Fact, Trait("CaseId", "API-M3A-REGISTER-FIRST")]
    public Task FirstNameValidation() => CheckInvalidFields("firstName", InvalidNames);

    [Fact, Trait("CaseId", "API-M3A-REGISTER-LAST")]
    public Task LastNameValidation() => CheckInvalidFields("lastName", InvalidNames);

    [Fact, Trait("CaseId", "API-M3A-REGISTER-EMAIL")]
    public Task RegistrationEmailValidation() => CheckInvalidFields("email", InvalidEmails);

    [Fact, Trait("CaseId", "API-M3A-REGISTER-PASSWORD")]
    public async Task BothPasswordsAreRequiredAndBounded()
    {
        foreach (var key in new[] { "password", "confirmPassword" })
            await CheckInvalidFields(key, [null, ""]);
        foreach (var length in new[] { 7, 17 })
            await RejectBeforeIdentity(Post("/register", Registration(Fresh, "Aa1!" + new string('b', length - 4))));
    }

    [Fact, Trait("CaseId", "API-M3A-REGISTER-OK")]
    public async Task RegistrationBoundariesAndLinkedSession()
    {
        foreach (var (account, password) in new[]
        {
            (Fresh, Secret),
            (Fresh with { First = "Al", Last = new string('B', 50) }, "Aa1!bbbb"),
            (Fresh with { First = new string('A', 50), Last = "Li", Username = Email(254), Email = Email(254) },
                "Aa1!" + new string('b', 12))
        })
        {
            var provider = Identity.Create();
            provider.Password = password;
            await Invoke(provider.Handler, Post("/register", Registration(account, password)), 200, "message");
            provider.ExpectCalls("SignUp", "AdminConfirmSignUp", "AdminAddUserToGroup");
            Assert.Equal(provider.Calls, provider.Writes);
            Assert.True(provider.Snapshot().SequenceEqual(new[] { account }));
            provider.ClearHistory();
            var idToken = await Authenticate(provider, account, password);
            provider.ClearHistory();
            await ReadProfile(provider, account, "Customer", idToken);
        }
    }

    [Fact, Trait("CaseId", "API-M3A-REGISTER-DUPLICATE")]
    public async Task DuplicatePreservesExistingIdentity()
    {
        var provider = Identity.Create(Fresh);
        var before = provider.Snapshot();
        var changed = Fresh with { First = "Dana", Last = "Summers" };
        await ExpectServerError(provider.Handler, Post("/register", Registration(changed)), false,
            Fresh.Subject, Fresh.Email, Fresh.First, Fresh.Last, changed.First, changed.Last);
        provider.ExpectCalls("SignUp");
        Assert.Empty(provider.Writes);
        Assert.True(before.SequenceEqual(provider.Snapshot()));
    }

    [Fact, Trait("CaseId", "API-M3A-REGISTER-SIGNUP")]
    public async Task RejectedSignup()
    {
        await SignupFailure("SignUp", Secret, null);
        await SignupFailure("SignUp", WeakPassword, null, unexpectedFault: false);
    }

    [Fact, Trait("CaseId", "API-M3A-REGISTER-CONFIRM")]
    public Task RejectedConfirmation() =>
        SignupFailure("AdminConfirmSignUp", Secret, Fresh with { Status = "UNCONFIRMED", Groups = "" });

    [Fact, Trait("CaseId", "API-M3A-REGISTER-GROUP")]
    public Task RejectedMembership() =>
        SignupFailure("AdminAddUserToGroup", Secret, Fresh with { Groups = "" });

    private static async Task SignupFailure(string step, string password, Account? remaining, bool unexpectedFault = true)
    {
        var provider = Identity.Create();
        provider.Password = password;
        provider.FailAt = step;
        await ExpectServerError(provider.Handler, Post("/register", Registration(Fresh, password)), unexpectedFault,
            Fresh.Subject, Fresh.Email, Fresh.First, Fresh.Last, password);
        string[] sequence = ["SignUp", "AdminConfirmSignUp", "AdminAddUserToGroup"];
        var completed = Array.IndexOf(sequence, step);
        provider.ExpectCalls(sequence[..(completed + 1)]);
        Assert.Equal(sequence[..completed], provider.Writes);
        if (remaining == null) Assert.Empty(provider.Snapshot());
        else Assert.True(provider.Snapshot().SequenceEqual(new[] { remaining }));
    }

    [Fact, Trait("CaseId", "API-M3A-SIGNIN-EMAIL")]
    public Task SignInEmailValidation() => CheckInvalidFields("email", InvalidEmails, true);

    [Fact, Trait("CaseId", "API-M3A-SIGNIN-BLANK")]
    public Task SignInNeedsPassword() => CheckInvalidFields("password", [null, "", "  \t "], true);

    [Fact, Trait("CaseId", "API-M3A-SIGNIN-OK")]
    public async Task SignInReturnsBothTokens()
    {
        await Authenticate(Identity.Create(Fresh), Fresh, Secret);
        var longest = Fresh with { Email = Email(254), Username = Email(254) };
        await Authenticate(Identity.Create(longest), longest, Secret);
    }

    private static async Task<string> Authenticate(Identity provider, Account account, string password)
    {
        var before = provider.Snapshot();
        var body = await Invoke(provider.Handler, Post("/signin", SignIn(account, password)), 200,
            "message", "idToken", "accessToken");
        provider.ExpectCalls("InitiateAuth");
        Assert.Empty(provider.Writes);
        Assert.True(before.SequenceEqual(provider.Snapshot()));
        Assert.True(body.GetProperty("idToken").GetString() == account.IdToken);
        Assert.True(body.GetProperty("accessToken").GetString() == account.AccessToken);
        return body.GetProperty("idToken").GetString()!;
    }

    [Fact, Trait("CaseId", "API-M3A-SIGNIN-BAD")]
    public Task WrongPassword() => RejectAuthentication(OtherSecret, 401);

    [Fact, Trait("CaseId", "API-M3A-SIGNIN-FAULT")]
    public Task AuthenticationFault() => RejectAuthentication(Secret, 500);

    private static async Task RejectAuthentication(string password, int status)
    {
        var provider = Identity.Create(Fresh);
        provider.ExpectedCredential = password;
        if (status == 500) provider.FailAt = "InitiateAuth";
        var before = provider.Snapshot();
        var request = Post("/signin", SignIn(Fresh, password));
        if (status == 500) await ExpectServerError(provider.Handler, request, unexpectedFault: true);
        else await Invoke(provider.Handler, request, status);
        provider.ExpectCalls("InitiateAuth");
        Assert.Empty(provider.Writes);
        Assert.True(before.SequenceEqual(provider.Snapshot()));
    }

    [Fact, Trait("CaseId", "API-M3A-ME-NO-SUB")]
    public Task MissingSubject() => RejectBeforeIdentity(Me(Customer, "sub"), 401);

    [Fact, Trait("CaseId", "API-M3A-ME-NO-USERNAME")]
    public Task MissingUsername() => RejectBeforeIdentity(Me(Customer, "cognito:username"), 401);

    [Fact, Trait("CaseId", "API-M3A-ME-FAULT")]
    public async Task FailedLookup()
    {
        var provider = Identity.Create(Customer);
        provider.FailAt = "ListUsers";
        var before = provider.Snapshot();
        await ExpectServerError(provider.Handler, Me(Customer), unexpectedFault: true);
        provider.ExpectCalls("ListUsers");
        Assert.Empty(provider.Writes);
        Assert.True(before.SequenceEqual(provider.Snapshot()));
    }

    [Fact, Trait("CaseId", "API-M3A-ME-CUSTOMER")]
    public async Task CustomerOnLaterPageAndSubjectAgreement()
    {
        var lookupAccount = Customer with { Subject = "lookup-subject-204" };
        var provider = Identity.Create(lookupAccount);
        provider.LaterPage = true;
        await ReadProfile(provider, lookupAccount, "Customer");
        provider.ClearHistory();
        provider.LaterPage = false;
        var before = provider.Snapshot();
        var caller = lookupAccount with { Subject = "different-subject" };
        var mismatch = Me(caller);
        var response = await provider.Handler.FunctionHandler(mismatch, Mock.Of<ILambdaContext>());
        provider.ExpectCalls("ListUsers");
        Assert.Empty(provider.Writes);
        Assert.True(before.SequenceEqual(provider.Snapshot()));
        Assert.False(response.StatusCode is >= 200 and < 300);
        AssertSafeError(CheckResponse(response, ["error"]), lookupAccount.Subject, lookupAccount.Username,
            lookupAccount.First, lookupAccount.Last, lookupAccount.Email, lookupAccount.Groups, caller.Subject,
            caller.IdToken, caller.AccessToken);
    }

    [Fact, Trait("CaseId", "API-M3A-ME-WAITER")]
    public async Task WaiterPriority()
    {
        foreach (var groups in new[] { "Waiter", "Customer,Waiter", "Waiter,Customer" })
            await ReadProfile(Identity.Create(Waiter), Waiter with { Groups = groups }, "Waiter");
    }

    [Fact, Trait("CaseId", "API-M3A-ME-ADMIN")]
    public async Task AdminPriorityAndWarmRequestIsolation()
    {
        foreach (var groups in new[] { "Admin", "Waiter,Admin,Customer", "Admin,Customer,Waiter", "Customer,Waiter,Admin" })
        {
            var provider = Identity.Create(Admin, Customer, Waiter);
            await ReadProfile(provider, Admin with { Groups = groups }, "Admin");
            provider.ClearHistory();
            await ReadProfile(provider, Customer, "Customer");
            provider.ClearHistory();
            await ReadProfile(provider, Waiter, "Waiter");
        }
    }

    private static async Task ReadProfile(Identity provider, Account account, string role, string? token = null)
    {
        var before = provider.Snapshot();
        var body = await Invoke(provider.Handler, Me(account, token: token), 200,
            "id", "firstName", "lastName", "email", "role");
        provider.ExpectCalls(provider.LaterPage ? ["ListUsers", "ListUsers"] : ["ListUsers"]);
        Assert.Empty(provider.Writes);
        Assert.True(before.SequenceEqual(provider.Snapshot()));
        Assert.True(body.GetProperty("id").GetString() == account.Subject);
        Assert.True(body.GetProperty("email").GetString() == account.Email);
        Assert.True(body.GetProperty("firstName").GetString() == account.First);
        Assert.True(body.GetProperty("lastName").GetString() == account.Last);
        Assert.Equal(role, body.GetProperty("role").GetString());
    }

    // The test project has no Cognito dependency before BUILD. Resolve only the public SDK
    // boundary at runtime, leaving validation, dispatch and provider mapping in production.
    public class Identity : DispatchProxy
    {
        private const string Sdk = "Amazon.CognitoIdentityProvider";
        private const string Next = "next-fixture-page";
        private readonly Dictionary<string, Account> accounts = new();
        private string? setupFailure;
        internal Lambda Handler { get; private set; } = null!;
        internal List<string> Calls { get; } = [];
        internal List<string> Writes { get; } = [];
        internal string? FailAt { get; set; }
        internal string Password { get; set; } = Secret;
        internal string? ExpectedCredential { get; set; }
        internal bool LaterPage { get; set; }

        internal static Identity Create(params Account[] seed)
        {
            var sdk = Type.GetType($"{Sdk}.IAmazonCognitoIdentityProvider, AWSSDK.CognitoIdentityProvider")
                ?? throw new InvalidOperationException("The Cognito SDK is required for the identity fixture.");
            var constructor = typeof(Lambda).GetConstructor([sdk, typeof(string), typeof(string)])
                ?? throw new InvalidOperationException("The public Cognito client, pool and app client constructor is missing.");
            var proxy = (Identity)DispatchProxy.Create(sdk, typeof(Identity));
            foreach (var account in seed) proxy.accounts.Add(account.Username, account);
            proxy.Handler = (Lambda)constructor.Invoke([proxy, Pool, Client]);
            return proxy;
        }

        internal Account[] Snapshot() => accounts.Values.OrderBy(a => a.Subject).ToArray();

        internal void ExpectCalls(params string[] expected)
        {
            Assert.Null(setupFailure);
            Assert.Equal(expected, Calls);
        }

        internal void ClearHistory()
        {
            Calls.Clear();
            Writes.Clear();
        }

        private sealed class Rejection(Exception cause) : Exception
        {
            public Exception Cause { get; } = cause;
        }

        private static Rejection Reject(Type request, string exception)
        {
            var type = request.Assembly.GetType($"{Sdk}.Model.{exception}", throwOnError: true)!;
            return new Rejection((Exception)Activator.CreateInstance(type, "private fixture failure")!);
        }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            var operation = targetMethod!.Name.Replace("Async", "", StringComparison.Ordinal);
            Calls.Add(operation);
            try
            {
                var responseType = targetMethod.ReturnType.GetGenericArguments().Single();
                var request = args![0]!;
                try
                {
                    var result = Respond(operation, request);
                    var response = JsonSerializer.Deserialize(JsonSerializer.Serialize(result), responseType);
                    return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(responseType)
                        .Invoke(null, [response]);
                }
                catch (Rejection rejected)
                {
                    return typeof(Task).GetMethods().Single(m => m.Name == nameof(Task.FromException) && m.IsGenericMethod)
                        .MakeGenericMethod(responseType).Invoke(null, [rejected.Cause]);
                }
            }
            catch (Exception exception)
            {
                // A proxy 500 must never conceal a malformed call or unsupported fixture.
                setupFailure = $"Unexpected {operation} request or response ({exception.GetType().Name}).";
                throw;
            }
        }

        private object Respond(string operation, object request)
        {
            object? Read(string key) => request.GetType().GetProperty(key)!.GetValue(request);
            string Value(string key) => Read(key)!.ToString()!;
            static void Require(bool condition)
            {
                if (!condition) throw new InvalidOperationException("Unexpected identity request.");
            }
            void BeforeWriteOrRead()
            {
                if (FailAt != operation) return;
                if (operation == "SignUp" && Password == WeakPassword)
                    throw Reject(request.GetType(), "InvalidPasswordException");
                throw new Rejection(new InvalidOperationException("private fixture failure"));
            }

            switch (operation)
            {
                case "SignUp":
                {
                    var username = Value("Username");
                    Require(Value("ClientId") == Client && Value("Password") == Password);
                    var attributes = ((System.Collections.IEnumerable)Read("UserAttributes")!).Cast<object>()
                        .ToDictionary(item => (string)item.GetType().GetProperty("Name")!.GetValue(item)!,
                            item => (string)item.GetType().GetProperty("Value")!.GetValue(item)!);
                    Require(attributes.Count == 3 && attributes["email"] == username);
                    if (accounts.ContainsKey(username)) throw Reject(request.GetType(), "UsernameExistsException");
                    BeforeWriteOrRead();
                    accounts.Add(username, new Account(Fresh.Subject, username, attributes["email"],
                        attributes["given_name"], attributes["family_name"], "UNCONFIRMED", ""));
                    Writes.Add(operation);
                    return new { UserSub = Fresh.Subject, UserConfirmed = false };
                }
                case "AdminConfirmSignUp":
                case "AdminAddUserToGroup":
                {
                    Require(Value("UserPoolId") == Pool);
                    var username = Value("Username");
                    var account = accounts[username];
                    var confirm = operation == "AdminConfirmSignUp";
                    Require(confirm ? account.Status == "UNCONFIRMED" :
                        account.Status == "CONFIRMED" && Value("GroupName") == "Customer");
                    BeforeWriteOrRead();
                    accounts[username] = confirm
                        ? account with { Status = "CONFIRMED" }
                        : account with { Groups = Value("GroupName") };
                    Writes.Add(operation);
                    return new { };
                }
                case "InitiateAuth":
                {
                    Require(Value("ClientId") == Client && Value("AuthFlow") == "USER_PASSWORD_AUTH");
                    var parameters = (IDictionary<string, string>)Read("AuthParameters")!;
                    var account = accounts[parameters["USERNAME"]];
                    Require(parameters["USERNAME"] == account.Email && parameters["PASSWORD"] == (ExpectedCredential ?? Password));
                    if (parameters["PASSWORD"] != Password) throw Reject(request.GetType(), "NotAuthorizedException");
                    BeforeWriteOrRead();
                    return new { AuthenticationResult = new { account.IdToken, account.AccessToken } };
                }
                case "ListUsers":
                {
                    Require(Value("UserPoolId") == Pool);
                    var filter = Value("Filter").Trim();
                    var account = accounts.Values.Single(a =>
                        System.Text.RegularExpressions.Regex.IsMatch(filter,
                            "^username\\s*=\\s*\"" + System.Text.RegularExpressions.Regex.Escape(a.Username) + "\"$"));
                    var first = Calls.Count == 1;
                    var token = (string?)Read("PaginationToken");
                    Require(first ? string.IsNullOrEmpty(token) : LaterPage && token == Next);
                    BeforeWriteOrRead();
                    if (LaterPage && first) return new { Users = Array.Empty<object>(), PaginationToken = Next };
                    var attributes = new[]
                    {
                        new { Name = "sub", Value = account.Subject },
                        new { Name = "email", Value = account.Email },
                        new { Name = "given_name", Value = account.First },
                        new { Name = "family_name", Value = account.Last }
                    };
                    return new { Users = new[] { new { account.Username, Attributes = attributes } } };
                }
                default:
                    throw new InvalidOperationException("Unplanned provider operation.");
            }
        }
    }
}
