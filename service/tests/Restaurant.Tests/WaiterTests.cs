using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using static Restaurant.Tests.WaiterFixture;

namespace Restaurant.Tests;

public class WaiterTests
{
    private static APIGatewayProxyRequest Write(string method, object? body) =>
        InventoryFixture.Request(method, "/waiters", body: body);

    private static APIGatewayProxyRequest Read(Account account) =>
        InventoryFixture.Request("GET", $"/waiters/{account.Id}/location");

    private static APIGatewayProxyRequest Search(string? name, string actor = "W")
    {
        var request = InventoryFixture.Request("GET", "/users", actor);
        if (actor == "W") request.RequestContext.Authorizer.Claims["cognito:groups"] = "Customer,Waiter";
        if (name != null) request.QueryStringParameters = new Dictionary<string, string> { ["fullName"] = name };
        return request;
    }

    private static JsonElement Json(APIGatewayProxyResponse response, int status, bool direct = false)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.False(response.IsBase64Encoded);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        if (!direct) Assert.Equal("*", response.Headers["Access-Control-Allow-Origin"]);
        return JsonSerializer.Deserialize<JsonElement>(response.Body);
    }

    private static void Required(JsonElement value)
    {
        Assert.Equal(JsonValueKind.String, value.ValueKind);
        Assert.False(string.IsNullOrWhiteSpace(value.GetString()));
    }

    private static void Message(APIGatewayProxyResponse response)
    {
        var field = Assert.Single(Json(response, 200).EnumerateObject());
        Assert.Equal("message", field.Name);
        Required(field.Value);
    }

    private static async Task Reject(WaiterFixture fixture, APIGatewayProxyRequest request, int status = 400,
        bool direct = false)
    {
        var body = Json(await fixture.Invoke(request, direct), status, direct);
        fixture.Effects();
        if (status == 400 && body.TryGetProperty("errors", out var errors))
        {
            Required(body.GetProperty("title"));
            Assert.NotEmpty(errors.EnumerateObject());
            Assert.All(errors.EnumerateObject(), field =>
            {
                Assert.NotEmpty(field.Value.EnumerateArray());
                Assert.All(field.Value.EnumerateArray(), Required);
            });
            return;
        }
        var field = Assert.Single(body.EnumerateObject());
        Assert.Contains(field.Name, new[] { "error", "message" });
        Required(field.Value);
    }

    private static async Task Assign(WaiterFixture fixture, Account account, string locationId)
    {
        Message(await fixture.Invoke(Write("POST", new { email = account.Email, locationId })));
        fixture.Effects($"put {account.Id}", $"add {account.Id}");
        fixture.Saved(account, locationId);
    }

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-W")]
    public Task AssignHall() => Assign(new(staffed: false), W, "L");

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-V")]
    public async Task AssignAnnexAfterHall()
    {
        var fixture = new WaiterFixture(staffed: false);
        await Assign(fixture, W, "L");
        await Assign(fixture, V, "M");
        fixture.Saved(W, "L");
    }

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-DUPLICATE")]
    public Task RejectDuplicate() =>
        Reject(new(), Write("POST", new { email = W.Email, locationId = "L" }), 409);

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-OTHER")]
    public Task RejectReassignment() =>
        Reject(new(), Write("POST", new { email = W.Email, locationId = "M" }), 409);

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-BODY")]
    public Task RequireAssignmentBody() => Reject(new(staffed: false), Write("POST", null));

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-EMAIL")]
    public async Task RequireValidAssignmentEmail()
    {
        await Reject(new(staffed: false), Write("POST", new { locationId = "L" }));
        await Reject(new(staffed: false), Write("POST", new { email = "invalid", locationId = "L" }));
    }

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-LOCATION")]
    public Task RequireAssignmentLocation() =>
        Reject(new(staffed: false), Write("POST", new { email = W.Email }));

    [Fact, Trait("CaseId", "API-M3D-ASSIGN-UNKNOWN")]
    public Task RejectUnknownUser() =>
        Reject(new(staffed: false), Write("POST", new { email = "unknown@example.com", locationId = "L" }), 404);

    private static async Task Location(Account account, string locationId)
    {
        var fixture = new WaiterFixture();
        var body = Json(await fixture.Invoke(Read(account)), 200);
        Assert.True(JsonElement.DeepEquals(JsonSerializer.SerializeToElement(new { locationId }), body));
        fixture.Effects();
    }

    [Fact, Trait("CaseId", "API-M3D-READ-W")]
    public Task ReadHall() => Location(W, "L");

    [Fact, Trait("CaseId", "API-M3D-READ-V")]
    public Task ReadAnnex() => Location(V, "M");

    [Fact, Trait("CaseId", "API-M3D-READ-ID")]
    public Task RequireSubject() =>
        Reject(new(), InventoryFixture.Request("GET", "/waiters//location"), direct: true);

    [Fact, Trait("CaseId", "API-M3D-READ-REMOVED")]
    public async Task RemovedWaiterHasNoAssignment()
    {
        var fixture = new WaiterFixture();
        await Remove(fixture, "L");
        await Reject(fixture, Read(W), 404);
    }

    private static async Task Remove(WaiterFixture fixture, string locationId)
    {
        Message(await fixture.Invoke(Write("DELETE", new { email = W.Email, locationId })));
        fixture.Effects("delete W", "remove W");
    }

    [Fact, Trait("CaseId", "API-M3D-REMOVE-W")]
    public Task RemoveHallWaiter() => Remove(new(), "L");

    [Fact, Trait("CaseId", "API-M3D-REMOVE-EMAIL")]
    public Task SelectWaiterByEmailEvenWhenLocationDiffers() => Remove(new(), "M");

    [Fact, Trait("CaseId", "API-M3D-REMOVE-BODY")]
    public Task RequireRemovalBody() => Reject(new(), Write("DELETE", null));

    [Fact, Trait("CaseId", "API-M3D-REMOVE-INVALID")]
    public async Task RequireValidRemovalEmail()
    {
        await Reject(new(), Write("DELETE", new { locationId = "L" }));
        await Reject(new(), Write("DELETE", new { email = "invalid", locationId = "L" }));
    }

    [Fact, Trait("CaseId", "API-M3D-REMOVE-LOCATION")]
    public Task RequireRemovalLocation() => Reject(new(), Write("DELETE", new { email = W.Email }));

    [Fact, Trait("CaseId", "API-M3D-REMOVE-UNKNOWN")]
    public Task RejectUnknownRemovalEmail() =>
        Reject(new(), Write("DELETE", new { email = "unknown@example.com", locationId = "L" }), 404);

    [Fact, Trait("CaseId", "API-M3D-REMOVE-ABSENT")]
    public Task RejectUnassignedCustomer() =>
        Reject(new(), Write("DELETE", new { email = C.Email, locationId = "L" }), 404);

    private static async Task Matches(string name, params Account[] expected)
    {
        var fixture = new WaiterFixture();
        var body = Json(await fixture.Invoke(Search(name)), 200);
        fixture.Effects();
        Assert.Equal(expected.Length, body.GetArrayLength());
        foreach (var account in expected)
        {
            var user = JsonSerializer.SerializeToElement(new
            {
                id = account.Id, firstName = account.First, lastName = account.Last,
                email = account.Email, role = "Customer"
            });
            Assert.Contains(body.EnumerateArray(), item => JsonElement.DeepEquals(user, item));
        }
    }

    [Fact, Trait("CaseId", "API-M3D-SEARCH-PREFIX")]
    public Task SearchByPrefixAcrossPages() => Matches("Sta", W, V, C);

    [Fact, Trait("CaseId", "API-M3D-SEARCH-SURNAME")]
    public Task RequireExactCaseInsensitiveSurname() => Matches("Sta bAkEr", W);

    [Fact, Trait("CaseId", "API-M3D-SEARCH-EMPTY")]
    public Task ReturnEmptyArray() => Matches("Zzz");

    [Fact, Trait("CaseId", "API-M3D-SEARCH-MISSING")]
    public Task RequireFullName() => Reject(new(), Search(null));

    [Fact, Trait("CaseId", "API-M3D-SEARCH-BLANK")]
    public Task RejectBlankName() => Reject(new(), Search("   "));

    [Fact, Trait("CaseId", "API-M3D-SEARCH-INVALID")]
    public Task RejectInvalidName() => Reject(new(), Search("123"));

    [Fact, Trait("CaseId", "API-M3D-SEARCH-CUSTOMER")]
    public Task DenyCustomer() => Reject(new(), Search("Sta", "C"), 403);

    [Fact, Trait("CaseId", "API-M3D-SEARCH-ADMIN")]
    public Task DenyAdminWithoutWaiterMembership() => Reject(new(), Search("Sta", "A"), 403);
}
