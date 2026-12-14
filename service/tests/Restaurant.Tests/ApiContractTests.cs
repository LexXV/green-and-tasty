using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Restaurant.Tests;

public class ApiContractTests
{
    // Each row is an independent expectation from one of the eight HTTP tables.
    // Request/response fields use the same optional, nullable and array notation as the packet.
    private sealed record Operation(string CaseId, string Pair, bool Cognito, string Query, string Body,
        int Status, string Success, string Errors, string Section)
    {
        internal string Method => Pair.Split(' ')[0];
        internal string Template => Pair.Split(' ')[1];
        internal string PublicPath => Pair switch
        {
            "DELETE /locations/{locationId}/dishes/{dishId}" => "/locations/{id}/dishes/{dishId}",
            "GET /locations/{locationId}/tables/all" => "/locations/{id}/tables/all",
            _ => Template
        };
    }

    private static readonly Operation[] Operations =
    [
        // Accounts and profiles
        new("API-DECL-POST-REGISTER", "POST /register", false, "", "{firstName,lastName,email,password,confirmPassword}", 200, "Message", "400,500", "Accounts and profiles"),
        new("API-DECL-POST-SIGNIN", "POST /signin", false, "", "{email,password}", 200, "{message,idToken,accessToken}", "400,401,500", "Accounts and profiles"),
        new("API-DECL-GET-ME", "GET /me", true, "", "", 200, "User", "401,500", "Accounts and profiles"),
        new("API-DECL-PUT-ME", "PUT /me", true, "", "{firstName,lastName}", 200, "Message", "400,401,500", "Accounts and profiles"),
        new("API-DECL-PUT-ME-CHANGE-PASSWORD", "PUT /me/change-password", true, "", "{oldPassword,newPassword,accessToken}", 200, "Message", "400,401,500", "Accounts and profiles"),
        new("API-DECL-GET-USERS", "GET /users", true, "fullName", "", 200, "User[]", "400,401,403,500", "Accounts and profiles"),
        new("API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE", "GET /users/{id}/profile-image", false, "", "", 200, "{presignedUrl}|string", "400,500", "Accounts and profiles"),
        new("API-DECL-PUT-ME-PROFILE-IMAGE", "PUT /me/profile-image", true, "", "{base64Image}", 200, "string|{presignedUrl}", "400,401,500", "Accounts and profiles"),
        new("API-DECL-GET-USERS-BY-ID-NAME", "GET /users/{id}/name", true, "", "", 200, "{name}", "400,401,500", "Accounts and profiles"),
        // Locations, tables and waiters
        new("API-DECL-POST-LOCATIONS", "POST /locations", false, "", "LocationWrite", 201, "Location", "400,500", "Locations, tables and waiters"),
        new("API-DECL-GET-LOCATIONS", "GET /locations", false, "", "", 200, "Location[]", "400,500,503", "Locations, tables and waiters"),
        new("API-DECL-GET-LOCATIONS-BY-ID-DISHES", "GET /locations/{id}/dishes", false, "", "", 200, "DishListItem[]", "400,404,500", "Locations, tables and waiters"),
        new("API-DECL-GET-LOCATIONS-BY-ID", "GET /locations/{id}", false, "", "", 200, "Location", "400,404,500", "Locations, tables and waiters"),
        new("API-DECL-PUT-LOCATIONS-BY-ID", "PUT /locations/{id}", true, "", "LocationWrite", 200, "Location", "400,401,500", "Locations, tables and waiters"),
        new("API-DECL-DELETE-LOCATIONS-BY-ID", "DELETE /locations/{id}", true, "force?:bool", "", 200, "Message", "400,401,500", "Locations, tables and waiters"),
        new("API-DECL-DELETE-LOCATIONS-BY-LOCATION-ID-DISHES-BY-DISH-ID", "DELETE /locations/{locationId}/dishes/{dishId}", true, "", "", 200, "Message", "400,401,403,500", "Locations, tables and waiters"),
        new("API-DECL-POST-TABLES", "POST /tables", false, "", "{locationId,capacity:int,tableNumber:int}", 201, "Table", "400,500", "Locations, tables and waiters"),
        new("API-DECL-GET-AVAILABLE-TABLES", "GET /available-tables", false, "locationId?,capacity?:int,startTime?:time", "", 200, "Table[]", "400,500", "Locations, tables and waiters"),
        new("API-DECL-GET-TABLES-BY-ID-AVAILABLE-TIME-SLOTS", "GET /tables/{id}/available-time-slots", false, "startTime:time", "", 200, "{start:time,end:time}[]", "400,500", "Locations, tables and waiters"),
        new("API-DECL-GET-LOCATIONS-BY-LOCATION-ID-TABLES-ALL", "GET /locations/{locationId}/tables/all", true, "", "", 200, "Table[]", "400,401,403,500", "Locations, tables and waiters"),
        new("API-DECL-PUT-TABLES-BY-ID", "PUT /tables/{id}", true, "", "{tableNumber:int,capacity:int}", 200, "Table", "400,401,403,500", "Locations, tables and waiters"),
        new("API-DECL-DELETE-TABLES-BY-ID", "DELETE /tables/{id}", true, "", "", 200, "Message", "400,401,403,500", "Locations, tables and waiters"),
        new("API-DECL-POST-WAITERS", "POST /waiters", false, "", "{email,locationId}", 200, "Message", "400,404,409,500", "Locations, tables and waiters"),
        new("API-DECL-GET-WAITERS-BY-USER-ID-LOCATION", "GET /waiters/{userId}/location", false, "", "", 200, "{locationId}", "400,404,500", "Locations, tables and waiters"),
        new("API-DECL-DELETE-WAITERS", "DELETE /waiters", false, "", "{email,locationId}", 200, "Message", "400,404,500", "Locations, tables and waiters"),
        // Dishes
        new("API-DECL-POST-DISHES", "POST /dishes", false, "", "DishWrite", 201, "Dish", "400,404,500", "Dishes"),
        new("API-DECL-GET-DISHES", "GET /dishes", false, "dishType?,sortBy?:SortBy,name?", "", 200, "DishListItem[]", "500", "Dishes"),
        new("API-DECL-GET-DISHES-POPULAR", "GET /dishes/popular", false, "", "", 200, "DishListItem[]", "500", "Dishes"),
        new("API-DECL-GET-DISHES-BY-ID", "GET /dishes/{id}", false, "", "", 200, "Dish", "400,404,500", "Dishes"),
        new("API-DECL-PUT-DISHES-BY-ID", "PUT /dishes/{id}", true, "", "DishWrite", 200, "Dish", "400,401,500", "Dishes"),
        new("API-DECL-DELETE-DISHES-BY-ID", "DELETE /dishes/{id}", true, "force?:bool", "", 200, "Message", "400,401,500", "Dishes"),
        // Reservations
        new("API-DECL-POST-RESERVATIONS", "POST /reservations", true, "", "Booking", 201, "Reservation", "400,401,403,500", "Reservations"),
        new("API-DECL-GET-RESERVATIONS", "GET /reservations", true, "", "", 200, "Reservation[]", "401,403,500", "Reservations"),
        new("API-DECL-GET-RESERVATIONS-BY-RESERVATION-ID", "GET /reservations/{reservationId}", true, "", "", 200, "Reservation", "400,401,404,500", "Reservations"),
        new("API-DECL-PATCH-RESERVATIONS-BY-RESERVATION-ID-STATUS", "PATCH /reservations/{reservationId}/status", true, "", "{newStatus:ReservationStatus}", 200, "Message", "400,401,403,404,500", "Reservations"),
        new("API-DECL-GET-RESERVATIONS-BY-RESERVATION-ID-FEEDBACK", "GET /reservations/{reservationId}/feedback", false, "", "", 200, "{service:FeedbackItem?,cuisineExperience:FeedbackItem?}", "400,500", "Reservations"),
        new("API-DECL-DELETE-RESERVATIONS", "DELETE /reservations", true, "", "{id}", 200, "Message", "400,401,403,404,500,503", "Reservations"),
        new("API-DECL-PUT-RESERVATIONS", "PUT /reservations", true, "", "{reservationId,startTime:time,endTime:time,guestCount?:int}", 200, "Reservation", "400,401,403,404,409,500", "Reservations"),
        new("API-DECL-PATCH-RESERVATIONS-BY-RESERVATION-ID-TABLE", "PATCH /reservations/{reservationId}/table", true, "", "{tableId}", 200, "Reservation", "400,401,403,404,500", "Reservations"),
        // Personal orders and waiter actions
        new("API-DECL-GET-ORDERS", "GET /orders", true, "", "", 200, "Order[]", "401,500", "Personal orders and waiter actions"),
        new("API-DECL-GET-ORDERS-BY-RESERVATION-ID", "GET /orders/{reservationId}", true, "", "", 200, "Order", "400,401,403,404,500", "Personal orders and waiter actions"),
        new("API-DECL-POST-ORDERS", "POST /orders", true, "", "{reservationId,orderItems:ItemWrite[]}", 201, "Order", "400,401,403,500", "Personal orders and waiter actions"),
        new("API-DECL-PUT-ORDERS-BY-RESERVATION-ID", "PUT /orders/{reservationId}", true, "", "{orderItems:ItemWrite[]}", 200, "string", "400,401,403,404,500", "Personal orders and waiter actions"),
        new("API-DECL-DELETE-ORDERS-BY-RESERVATION-ID", "DELETE /orders/{reservationId}", true, "", "", 200, "string", "400,401,403,404,500", "Personal orders and waiter actions"),
        new("API-DECL-POST-ORDERS-BY-RESERVATION-ID-SUBMIT", "POST /orders/{reservationId}/submit", true, "", "", 200, "string", "400,401,403,404,500", "Personal orders and waiter actions"),
        new("API-DECL-POST-ORDERS-BY-RESERVATION-ID-UNSUBMIT", "POST /orders/{reservationId}/unsubmit", true, "", "", 200, "string", "400,401,403,404,500", "Personal orders and waiter actions"),
        new("API-DECL-PATCH-RESERVATIONS-BY-RESERVATION-ID-ORDER-CONFIRMATIONS-BY-DISH-ID", "PATCH /reservations/{reservationId}/order/confirmations/{dishId}", true, "", "", 200, "Message", "400,401,403,404,500", "Personal orders and waiter actions"),
        new("API-DECL-PATCH-RESERVATIONS-BY-RESERVATION-ID-ORDER-CANCELLATIONS-BY-DISH-ID", "PATCH /reservations/{reservationId}/order/cancellations/{dishId}", true, "", "", 200, "Message", "400,401,403,404,500", "Personal orders and waiter actions"),
        // Group invitations and guest carts
        new("API-DECL-GET-RESERVATIONS-BY-RESERVATION-ID-INVITE-TOKEN", "GET /reservations/{reservationId}/invite-token", true, "", "", 200, "{token}", "400,401,404,500", "Group invitations and guest carts"),
        new("API-DECL-GET-GUEST-INVITES-BY-TOKEN", "GET /guest/invites/{token}", false, "", "", 200, "Invite", "400,404,500", "Group invitations and guest carts"),
        new("API-DECL-POST-GUEST-SESSIONS", "POST /guest/sessions", false, "", "{groupReservationId,guestName}", 200, "{SessionId,SessionToken}", "400,500", "Group invitations and guest carts"),
        new("API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID", "GET /guest/sessions/{guestSessionId}", false, "", "", 200, "Cart", "401,404,500", "Group invitations and guest carts"),
        new("API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID-MENU", "GET /guest/sessions/{guestSessionId}/menu", false, "", "", 200, "GuestMenu", "400,401,403,404,500", "Group invitations and guest carts"),
        new("API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES", "POST /guest/sessions/{guestSessionId}/dishes", false, "", "Delta", 200, "Message", "400,401,409,500", "Group invitations and guest carts"),
        new("API-DECL-DELETE-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES", "DELETE /guest/sessions/{guestSessionId}/dishes", false, "", "Delta", 200, "Message", "400,401,409,500", "Group invitations and guest carts"),
        new("API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-SUBMIT", "POST /guest/sessions/{guestSessionId}/submit", false, "", "", 200, "Message", "400,401,404,409,500", "Group invitations and guest carts"),
        new("API-DECL-GET-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-STATUS", "GET /guest/groups/{groupReservationId}/status", false, "", "", 200, "GroupStatus", "400,404,500", "Group invitations and guest carts"),
        new("API-DECL-GET-RESERVATIONS-BY-RESERVATION-ID-GUEST-SESSION-ID", "GET /reservations/{reservationId}/guest-session-id", true, "", "", 200, "{guestSessionId}", "400,401,403,404,500", "Group invitations and guest carts"),
        new("API-DECL-GET-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS", "GET /guest/groups/{groupReservationId}/sessions", true, "", "", 200, "Snapshot", "400,401,403,404,500", "Group invitations and guest carts"),
        new("API-DECL-DELETE-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SESSIONS-BY-GUEST-SESSION-ID", "DELETE /guest/groups/{groupReservationId}/sessions/{guestSessionId}", true, "", "", 200, "Snapshot", "400,401,403,404,500", "Group invitations and guest carts"),
        new("API-DECL-POST-GUEST-GROUPS-BY-GROUP-RESERVATION-ID-SUBMIT", "POST /guest/groups/{groupReservationId}/submit", true, "", "{reservationId}", 200, "{dishId,quantity:int}[]", "400,401,403,404,500", "Group invitations and guest carts"),
        // Feedback
        new("API-DECL-GET-FEEDBACK", "GET /feedback", false, "locationId,type,sort,page:int", "", 200, "{items:FeedbackItem[],totalPages:int,currentPage:int}", "400,500", "Feedback"),
        new("API-DECL-POST-FEEDBACK", "POST /feedback", false, "", "FeedbackWrite", 200, "FeedbackItem", "400,403,409,500", "Feedback"),
        new("API-DECL-PUT-FEEDBACK", "PUT /feedback", true, "", "FeedbackWrite", 200, "Message", "400,401,403,500", "Feedback"),
        // Reports and notifications
        new("API-DECL-GET-REPORTS-GENERATE", "GET /reports/generate", true, "locationId,startDate:date,endDate:date,type?", "", 200, "ServiceRow[]|SalesRow[]|text/plain:string", "400,401,404,500", "Reports and notifications"),
        new("API-DECL-GET-REPORTS-DOWNLOAD", "GET /reports/download", true, "locationId,type?,startDate?:date,endDate?:date,format?", "", 200, "text/csv:string|application/pdf:binary|application/vnd.ms-excel:binary", "400,401,500", "Reports and notifications"),
        new("API-DECL-GET-REPORTS", "GET /reports", true, "", "", 200, "ReportKey[]", "401,500", "Reports and notifications"),
        new("API-DECL-GET-NOTIFICATIONS", "GET /notifications", true, "", "", 200, "Notification[]", "401,403,500", "Reports and notifications"),
        new("API-DECL-PATCH-NOTIFICATIONS-BY-ID-READ", "PATCH /notifications/{id}/read", true, "", "", 200, "Message", "400,401,403,404,500", "Reports and notifications"),

    ];

    public static IEnumerable<object[]> OperationCases =>
        Operations.Select(r => new object[] { r.CaseId });

    [Theory]
    [MemberData(nameof(OperationCases))]
    public void RegistryDeclaresSourceOperation(string caseId)
    {
        var row = Operations.Single(r => r.CaseId == caseId);
        var actual = Assert.Single(Production.Registry().Where(r => r.Method == row.Method && r.Template == row.Template));
        Assert.Equal(row.Cognito ? "Cognito" : "NONE", actual.Gateway, ignoreCase: true);
    }

    [Theory]
    [MemberData(nameof(OperationCases))]
    public void PublicOperationHasItsSourceContract(string caseId)
    {
        var row = Operations.Single(r => r.CaseId == caseId);
        CheckPublicOperation(OpenApi.Load(), row);
    }

    private static void CheckPublicOperation(OpenApi doc, Operation row)
    {
        var path = doc.PathItem(row.PublicPath);
        var op = path[row.Method.ToLowerInvariant()]!;
        var parameters = EffectiveParameters(doc, path, op);
        CheckSecurity(row, op, parameters.Values);
        CheckParameters(row, doc, parameters);
        CheckOperationSchemas(doc, row, op);
    }

    private static void CheckOperationSchemas(OpenApi doc, Operation row, JsonNode op)
    {
        if (row.Body == "")
            Assert.Null(op["requestBody"]);
        else
        {
            var body = doc.Resolve(op["requestBody"]);
            Assert.True((bool?)body["required"] == true, row.Pair);
            CheckRequestContent(doc, row, body["content"]!);
        }

        var responses = op["responses"]!.AsObject();
        var statuses = row.Errors.Split(',').Append(row.Status.ToString()).Order();
        Assert.Equal(statuses, responses.Select(r => r.Key).Order());
        var success = doc.Resolve(responses[row.Status.ToString()])["content"]!;
        Assert.True(MatchesSuccessContent(doc, row, success), $"{row.Pair} HTTP {row.Status} expects {row.Success}.");
        foreach (var status in row.Errors.Split(','))
            CheckError(doc, row, status, doc.Resolve(responses[status])["content"]!);
    }

    private static void CheckRequestContent(OpenApi doc, Operation row, JsonNode content)
    {
        Assert.Equal("application/json", Assert.Single(content.AsObject()).Key);
        var schema = content["application/json"]!["schema"];
        doc.RequireShape(schema, row.Body);
        if (row.Pair == "POST /register")
            Assert.Null(doc.InstanceError(schema, RegistrationRequestBody()));
    }

    private static JsonObject FixtureType(string type) => new() { ["type"] = type };

    private static JsonObject FixtureUnion(string keyword, params JsonNode[] branches) =>
        new() { [keyword] = new JsonArray(branches.Select(b => b.DeepClone()).ToArray()) };

    private static JsonObject FixtureContent(string media, JsonNode schema) =>
        new() { [media] = new JsonObject { ["schema"] = schema } };

    private static JsonObject RequiredStrings(params string[] names)
    {
        var properties = new JsonObject();
        foreach (var name in names) properties.Add(name, FixtureType("string"));
        return new JsonObject
        {
            ["type"] = "object", ["properties"] = properties, ["required"] = JsonSerializer.SerializeToNode(names)
        };
    }

    private static JsonObject DishWriteFixture()
    {
        JsonObject InputEnum(params string[] names) => FixtureUnion("oneOf",
            new JsonObject { ["type"] = "integer", ["enum"] = new JsonArray(0, 1, 2) },
            new JsonObject { ["type"] = "string", ["enum"] = JsonSerializer.SerializeToNode(names) });
        var schema = RequiredStrings("name", "description", "weight", "calories", "proteins", "fats",
            "carbohydrates", "vitamins", "locationIds");
        var fields = schema["properties"]!;
        fields["locationIds"] = new JsonObject { ["type"] = "array", ["items"] = FixtureType("string") };
        fields["dishType"] = InputEnum("Appetizer", "MainCourse", "Dessert");
        fields["state"] = InputEnum("OnStop", "Available", "OutOfStock");
        fields["price"] = FixtureType("number");
        fields["imageBase64"] = new JsonObject { ["type"] = "string", ["nullable"] = true };
        return schema;
    }

    private static JsonElement[] DishEnumValues(string field)
    {
        var names = field == "dishType" ? Enums["DishNames"] : Enums["GuestDishState"];
        return new[] { 0, 1, 2 }.Select(value => JsonSerializer.SerializeToElement(value))
            .Concat(names.Select(name => JsonSerializer.SerializeToElement(name))).ToArray();
    }

    [Theory]
    [InlineData("API-DECL-POST-DISHES", "dishType", false)]
    [InlineData("API-DECL-POST-DISHES", "dishType", true)]
    [InlineData("API-DECL-POST-DISHES", "state", false)]
    [InlineData("API-DECL-POST-DISHES", "state", true)]
    [InlineData("API-DECL-PUT-DISHES-BY-ID", "dishType", false)]
    [InlineData("API-DECL-PUT-DISHES-BY-ID", "dishType", true)]
    [InlineData("API-DECL-PUT-DISHES-BY-ID", "state", false)]
    [InlineData("API-DECL-PUT-DISHES-BY-ID", "state", true)]
    public void DishRequestOneOfCardinality(string caseId, string field, bool duplicateNames)
    {
        var row = Operations.Single(operation => operation.CaseId == caseId);
        var doc = new OpenApi(new JsonObject());
        var dish = DishWriteFixture();
        var content = FixtureContent("application/json", dish);
        var fieldSchema = dish["properties"]![field]!;
        var values = DishEnumValues(field);
        CheckRequestContent(doc, row, content);
        Assert.All(values, value => Assert.Null(doc.InstanceError(fieldSchema, value)));

        var branches = fieldSchema["oneOf"]!.AsArray();
        branches.Add(branches[duplicateNames ? 1 : 0]!.DeepClone());
        var failure = Record.Exception(() => CheckRequestContent(doc, row, content));
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(failure);
        foreach (var value in values)
        {
            var matchesDuplicate = (value.ValueKind == JsonValueKind.String) == duplicateNames;
            Assert.Equal(matchesDuplicate ? "2 matching oneOf alternatives at $." : null,
                doc.InstanceError(fieldSchema, value));
        }
    }

    private static JsonElement ReportRows(bool service)
    {
        var row = JsonNode.Parse("""
            {"startDate":"2030-01-01","endDate":"2030-01-07","userId":"A","locationId":"L",
             "locationName":"Test Hall","totalOrders":1}
            """)!.AsObject();
        var fields = JsonNode.Parse(service ? """
            {"reportType":0,"waiterId":"W","waiterName":"Alex","waiterEmail":"alex@example.test",
             "workingHours":1.5,"avgServiceFeedback":4,"minServiceFeedback":4,
             "deltaAvgServiceFeedback":0,"deltaTotalOrders":0}
            """ : """
            {"reportType":1,"avgCuisineFeedback":5,"minCuisineFeedback":5,"revenue":0,
             "deltaAvgCuisineFeedback":0,"deltaRevenue":0}
            """)!.AsObject();
        foreach (var (key, value) in fields) row.Add(key, value!.DeepClone());
        return JsonSerializer.SerializeToElement(new JsonArray(row));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("CaseId", "API-DECL-GET-REPORTS-GENERATE")]
    public void ReportRowsOneOfCardinality(bool duplicateService)
    {
        var row = Operations.Single(operation => operation.Pair == "GET /reports/generate");
        var doc = new OpenApi(new JsonObject());
        var union = FixtureUnion("oneOf", ReportArraySchema(true), ReportArraySchema(false));
        var content = FixtureContent("application/json", union);
        content.Add("text/plain", new JsonObject { ["schema"] = FixtureType("string") });
        var validContent = content.DeepClone();
        Assert.True(MatchesSuccessContent(doc, row, validContent));

        var branches = union["oneOf"]!.AsArray();
        branches.Add(branches[duplicateService ? 0 : 1]!.DeepClone());
        Assert.False(MatchesSuccessContent(doc, row, content));
        foreach (var service in new[] { true, false })
        {
            var instance = ReportRows(service);
            Assert.Null(doc.InstanceError(validContent["application/json"]!["schema"], instance));
            Assert.Equal(service == duplicateService ? "2 matching oneOf alternatives at $." : null,
                doc.InstanceError(union, instance));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("CaseId", "API-DECL-GET-REPORTS-GENERATE")]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void ReportRowDiscriminators(bool swapped)
    {
        var doc = new OpenApi(new JsonObject());
        var row = Operations.Single(operation => operation.Pair == "GET /reports/generate");
        var union = FixtureUnion("oneOf", ReportArraySchema(true), ReportArraySchema(false));
        var content = FixtureContent("application/json", union);
        content.Add("text/plain", new JsonObject { ["schema"] = FixtureType("string") });
        Assert.True(MatchesSuccessContent(doc, row, content));

        var branches = union["oneOf"]!.AsArray();
        for (var index = 0; index < branches.Count; index++)
        {
            var field = branches[index]!["items"]!["properties"]!["reportType"]!;
            field["enum"] = new JsonArray(swapped ? 1 - index : index);
        }
        for (var index = 0; index < branches.Count; index++)
        {
            var instance = ReportRows(service: index == 0);
            Assert.Equal(swapped, doc.InstanceError(branches[index], instance) != null);
            Assert.Equal(swapped, doc.InstanceError(union, instance) != null);
        }
        Assert.Equal(!swapped, MatchesSuccessContent(doc, row, content));
    }

    [Theory]
    [InlineData("API-DECL-GET-REPORTS-GENERATE", "API-WIRE-PLAIN-TEXT", "text/plain", "Reports were not found")]
    [InlineData("API-DECL-DELETE-ORDERS-BY-RESERVATION-ID", "API-WIRE-JSON-STRING", "application/json", "Pre-order canceled successfully.")]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void ExactSuccessStringAgreesWithSchema(string caseId, string wireCase, string media, string message)
    {
        var row = Operations.Single(operation => operation.CaseId == caseId);
        var doc = new OpenApi(new JsonObject());
        var schema = FixtureType("string");
        schema["enum"] = new JsonArray(message);
        var content = FixtureContent(media, schema);
        if (wireCase == "API-WIRE-PLAIN-TEXT")
            content.Add("application/json", new JsonObject
            {
                ["schema"] = FixtureUnion("oneOf", ReportArraySchema(true), ReportArraySchema(false))
            });
        var body = JsonSerializer.SerializeToElement(message);
        Assert.True(MatchesSuccessContent(doc, row, content));
        Assert.Null(ResponseInstanceError(doc, content, media, body));
        schema["enum"] = new JsonArray("wrong");
        Assert.Equal("Value outside enum at $.", ResponseInstanceError(doc, content, media, body));
        Assert.False(MatchesSuccessContent(doc, row, content));
    }

    [Theory]
    [InlineData("API-DECL-GET-REPORTS-GENERATE", "API-WIRE-PLAIN-TEXT", "text/plain", "Reports were not found", "were not")]
    [InlineData("API-DECL-DELETE-ORDERS-BY-RESERVATION-ID", "API-WIRE-JSON-STRING", "application/json", "Pre-order canceled successfully.", "canceled")]
    [Trait("Revision", "M2aTESTr17")]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void SuccessStringPattern(string caseId, string wireCase, string media, string message, string matchingPattern)
    {
        var row = Operations.Single(operation => operation.CaseId == caseId);
        var doc = new OpenApi(new JsonObject());
        var schema = FixtureType("string");
        var content = FixtureContent(media, schema);
        if (wireCase == "API-WIRE-PLAIN-TEXT")
            content["application/json"] = new JsonObject
            {
                ["schema"] = FixtureUnion("oneOf", ReportArraySchema(true), ReportArraySchema(false))
            };
        var body = JsonSerializer.SerializeToElement(message);
        schema["pattern"] = matchingPattern;
        Assert.True(MatchesSuccessContent(doc, row, content));
        Assert.Null(ResponseInstanceError(doc, content, media, body));
        schema["pattern"] = "^wrong$";
        var accepted = MatchesSuccessContent(doc, row, content);
        var error = ResponseInstanceError(doc, content, media, body);
        Assert.Equal((false, "String does not match pattern at $."), (accepted, error));
    }

    [Theory]
    [InlineData("API-DECL-GET-DISHES-BY-ID", "Dish not found.", 15)]
    [InlineData("API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE", "Profile image is not uploaded so far.", 37)]
    [InlineData("API-DECL-PUT-ME-PROFILE-IMAGE", "Photo was uploaded successfully!", 32)]
    public void DocumentedStringMaxLength(string caseId, string message, int exactLength) =>
        CheckStringLengthBoundary(caseId, message, "maxLength", exactLength, exactLength - 1);

    [Theory]
    [InlineData("API-DECL-GET-DISHES-BY-ID", "Dish not found.", 15)]
    [InlineData("API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE", "Profile image is not uploaded so far.", 37)]
    [InlineData("API-DECL-PUT-ME-PROFILE-IMAGE", "Photo was uploaded successfully!", 32)]
    public void DocumentedStringMinLength(string caseId, string message, int exactLength) =>
        CheckStringLengthBoundary(caseId, message, "minLength", exactLength, exactLength + 1);

    private static void CheckStringLengthBoundary(string caseId, string message, string keyword, int exactLength, int invalidLength)
    {
        var row = Operations.Single(operation => operation.CaseId == caseId);
        var doc = new OpenApi(new JsonObject());
        var text = FixtureType("string");
        var dish = row.Pair == "GET /dishes/{id}";
        var schema = dish ? RequiredStrings("error") : FixtureUnion("oneOf", RequiredStrings("presignedUrl"), text);
        var limitedString = dish ? schema["properties"]!["error"]! : schema["oneOf"]![1]!;
        var content = FixtureContent("application/json", schema);
        var instance = dish ? JsonSerializer.SerializeToElement(new { error = message }) : JsonSerializer.SerializeToElement(message);
        void Check()
        {
            if (dish) CheckError(doc, row, "404", content);
            else Assert.True(MatchesSuccessContent(doc, row, content));
        }
        limitedString[keyword] = exactLength;
        Check();
        Assert.Null(doc.InstanceError(schema, instance));
        limitedString[keyword] = invalidLength;
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(Check));
        Assert.NotNull(doc.InstanceError(schema, instance));
        if (!dish)
            Assert.Null(doc.InstanceError(schema, JsonSerializer.SerializeToElement(new { presignedUrl = "https://example.test/image" })));
    }

    private static JsonElement RegistrationValidationBody() => JsonSerializer.SerializeToElement(new
    {
        title = "Required field", errors = new Dictionary<string, string[]> { ["email"] = ["Email is required."] }
    });

    private static JsonElement RegistrationRequestBody() => JsonSerializer.SerializeToElement(new
    {
        firstName = "Alex", lastName = "Lane", email = "alex@example.com",
        password = "Green87!Meal", confirmPassword = "Green87!Meal"
    });

    [Fact]
    [Trait("CaseId", "API-DECL-POST-REGISTER")]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void RegistrationRequestOneOfCardinality()
    {
        var doc = new OpenApi(new JsonObject());
        var row = Operations.Single(operation => operation.Pair == "POST /register");
        var schema = RequiredStrings("firstName", "lastName", "email", "password", "confirmPassword");
        var content = FixtureContent("application/json", schema);
        var instance = RegistrationRequestBody();
        CheckRequestContent(doc, row, content);
        Assert.Null(doc.InstanceError(schema, instance));
        schema["properties"]!["firstName"] = FixtureUnion("oneOf", FixtureType("string"), FixtureType("string"));
        Assert.Equal("2 matching oneOf alternatives at $.firstName.", doc.InstanceError(schema, instance));
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => CheckRequestContent(doc, row, content)));
    }

    [Fact]
    [Trait("CaseId", "API-DECL-POST-REGISTER")]
    [Trait("CaseId", "API-WIRE-ERROR-VALIDATION")]
    public void Registration400AgreesWithWireBody()
    {
        var row = Operations.Single(operation => operation.Pair == "POST /register");
        var doc = new OpenApi(JsonNode.Parse("""
            {"paths":{"/register":{"post":{"responses":{"400":{"$ref":"#/components/responses/BadRegister"}}}}},
             "components":{"responses":{"BadRegister":{"content":{"application/json":{
                 "schema":{"$ref":"#/components/schemas/Validation"}}}}},"schemas":{}}}
            """)!);
        var schemas = doc.Root["components"]!["schemas"]!;
        schemas["Validation"] = ValidationErrorSchema();
        var content = ResponseContent(doc, "/register", "post", "400");
        var body = RegistrationValidationBody();
        CheckError(doc, row, "400", content);
        Assert.Null(ResponseInstanceError(doc, "/register", "post", "400", body));
        schemas["Validation"] = FixtureType("string");
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => CheckError(doc, row, "400", content)));
        Assert.Equal("Expected string at $.", ResponseInstanceError(doc, "/register", "post", "400", body));
    }

    [Fact]
    [Trait("Revision", "M2aTESTr17")]
    [Trait("CaseId", "API-DECL-GET-GUEST-INVITES-BY-TOKEN")]
    [Trait("CaseId", "API-WIRE-ERROR-GUEST")]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void FullInviteErrorSchema()
    {
        var row = Operations.Single(operation => operation.CaseId == "API-DECL-GET-GUEST-INVITES-BY-TOKEN");
        var doc = new OpenApi(JsonNode.Parse("""
            {"paths":{"/guest/invites/{token}":{"get":{"responses":{"400":{"$ref":"#/components/responses/Full"}}}}},
             "components":{"responses":{"Full":{"content":{"application/json":{
                 "schema":{"$ref":"#/components/schemas/GuestError"}}}}},"schemas":{}}}
            """)!);
        var guestSchema = RequiredStrings("message", "errorCode");
        guestSchema["properties"]!["errorCode"]!["enum"] = JsonSerializer.SerializeToNode(Enums["GuestCode"]);
        doc.Root["components"]!["schemas"]!["GuestError"] = guestSchema;
        var body = JsonSerializer.SerializeToElement(new
        {
            message = "Guest limit exceeded for this reservation.", errorCode = "GuestLimitExceeded"
        });
        var content = ResponseContent(doc, row.PublicPath, "get", "400");
        CheckError(doc, row, "400", content);
        Assert.Null(ResponseInstanceError(doc, row.PublicPath, "get", "400", body));
        guestSchema["properties"]!["message"]!["enum"] = new JsonArray("wrong");
        Assert.Equal("Value outside enum at $.message.", ResponseInstanceError(doc, row.PublicPath, "get", "400", body));
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(Record.Exception(() => CheckError(doc, row, "400", content)));
    }

    [Theory]
    [InlineData("API-DECL-POST-REGISTER", "firstName")]
    [InlineData("API-DECL-POST-DISHES", "dishType")]
    [InlineData("API-DECL-PUT-DISHES-BY-ID", "state")]
    [InlineData("API-DECL-POST-REGISTER", "error field")]
    [InlineData("API-DECL-POST-REGISTER", "error body")]
    [InlineData("API-DECL-GET-USERS-BY-ID-PROFILE-IMAGE", "duplicate string")]
    [InlineData("API-DECL-PUT-ME-PROFILE-IMAGE", "duplicate string")]
    [InlineData("API-DECL-GET-LOCATIONS", "header")]
    [InlineData("API-DECL-GET-LOCATIONS", "cookie")]
    [InlineData("API-DECL-POST-REGISTER", "request XML")]
    [InlineData("API-DECL-POST-TABLES", "error JSON")]
    [InlineData("API-DECL-GET-DISHES-BY-ID", "string")]
    [InlineData("API-DECL-GET-DISHES-BY-ID", "message")]
    [InlineData("API-DECL-GET-DISHES-BY-ID", "validation")]
    [InlineData("API-DECL-GET-DISHES-BY-ID", "coded guest")]
    [InlineData("API-DECL-GET-DISHES-BY-ID", "error or string")]
    public void ReviewedDeclarationRejectsMutation(string caseId, string mutation)
    {
        var row = Operations.Single(operation => operation.CaseId == caseId);
        CheckReviewedFixture(row, mutation, mutate: false);
        var failure = Record.Exception(() => CheckReviewedFixture(row, mutation, mutate: true));
        Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(failure);
    }

    private static void CheckReviewedFixture(Operation row, string mutation, bool mutate)
    {
        var doc = new OpenApi(new JsonObject());
        var text = FixtureType("string");
        var boolean = FixtureType("boolean");
        switch (mutation)
        {
            case "firstName":
            case "request XML":
                var registration = RequiredStrings("firstName", "lastName", "email", "password", "confirmPassword");
                var body = FixtureContent("application/json", registration);
                if (mutate && mutation == "firstName")
                    registration["properties"]!["firstName"] = FixtureUnion("anyOf", text, boolean);
                if (mutate && mutation == "request XML")
                    body["application/xml"] = body["application/json"]!.DeepClone();
                CheckRequestContent(doc, row, body);
                return;
            case "dishType":
            case "state":
                var dish = DishWriteFixture();
                if (mutate) dish["properties"]![mutation]!["oneOf"]!.AsArray().Add(boolean);
                CheckRequestContent(doc, row, FixtureContent("application/json", dish));
                return;
            case "error field":
            case "error body":
                var error = RequiredStrings("error");
                if (mutate && mutation == "error field")
                    error["properties"]!["error"] = FixtureUnion("oneOf", text, boolean);
                var errorBranch = mutate && mutation == "error body" ? FixtureUnion("anyOf", error, boolean) : error;
                var registrationErrors = FixtureUnion("anyOf", errorBranch, ValidationErrorSchema());
                CheckError(doc, row, "400", FixtureContent("application/json", registrationErrors));
                return;
            case "duplicate string":
                var image = RequiredStrings("presignedUrl");
                var inclusive = FixtureUnion("anyOf", image, text, text);
                Assert.True(MatchesSuccessContent(doc, row, FixtureContent("application/json", inclusive)));
                var exclusive = mutate ? FixtureUnion("oneOf", image, text, text) : FixtureUnion("oneOf", image, text);
                Assert.True(MatchesSuccessContent(doc, row, FixtureContent("application/json", exclusive)));
                return;
            case "header":
            case "cookie":
                var path = new JsonObject();
                var operation = new JsonObject();
                if (mutate)
                {
                    var owner = mutation == "cookie" ? path : operation;
                    owner["parameters"] = new JsonArray(ParameterFixture(mutation, "probe", true, "string"));
                }
                CheckParameters(row, doc, path, operation);
                return;
            case "error JSON":
                var content = FixtureContent("text/plain", text);
                if (mutate) content["application/json"] = new JsonObject { ["schema"] = RequiredStrings("error") };
                CheckError(doc, row, "400", content);
                return;
            default:
                var missingDish = mutate ? AlternateDishError(mutation) : RequiredStrings("error");
                CheckError(doc, row, "404", FixtureContent("application/json", missingDish));
                return;
        }
    }

    private static JsonObject AlternateDishError(string mutation)
    {
        switch (mutation)
        {
            case "string": return FixtureType("string");
            case "message": return RequiredStrings("message");
            case "error or string": return FixtureUnion("oneOf", RequiredStrings("error"), FixtureType("string"));
            case "validation": return ValidationErrorSchema();
            case "coded guest":
                var guest = RequiredStrings("message", "errorCode");
                guest["properties"]!["errorCode"]!["enum"] = new JsonArray("GroupReservationExpired",
                    "GroupReservationSubmitted", "GuestLimitExceeded", "GuestSessionExpired", "OwnerSessionNotDeletable", "Unknown");
                return guest;
            default: throw new ArgumentOutOfRangeException(nameof(mutation), mutation, "Unknown dish error fixture.");
        }
    }

    private static JsonObject ValidationErrorSchema()
    {
        var validation = RequiredStrings("title", "errors");
        validation["properties"]!["errors"] = new JsonObject
        {
            ["type"] = "object", ["additionalProperties"] = new JsonObject
            {
                ["type"] = "array", ["items"] = FixtureType("string")
            }
        };
        return validation;
    }

    private static JsonObject ParameterFixture(string location, string name, bool required, string type) =>
        new() { ["in"] = location, ["name"] = name, ["required"] = required, ["schema"] = FixtureType(type) };

    [Theory]
    [InlineData("GET /dishes/{id}", "path", "id", true, true, true)]
    [InlineData("GET /dishes/{id}", "path", "id", true, false, false)]
    [InlineData("GET /users", "query", "fullName", false, true, true)]
    [InlineData("GET /users", "query", "fullName", true, false, false)]
    [InlineData("DELETE /dishes/{id}", "query", "force", true, false, true)]
    [InlineData("DELETE /dishes/{id}", "query", "force", false, true, false)]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void EffectiveParameterOverrideRequiredness(string pair, string location, string name,
        bool inherited, bool overridden, bool valid)
    {
        var row = Operations.Single(operation => operation.Pair == pair);
        var type = name == "force" ? "boolean" : "string";
        var inheritedParameters = new JsonArray(ParameterFixture(location, name, inherited, type));
        if (name == "force") inheritedParameters.Add(ParameterFixture("path", "id", true, "string"));
        var path = new JsonObject { ["parameters"] = inheritedParameters };
        var operation = new JsonObject { ["parameters"] = new JsonArray(ParameterFixture(location, name, overridden, type)) };
        var failure = Record.Exception(() => CheckParameters(row, new OpenApi(new JsonObject()), path, operation));
        if (valid) Assert.Null(failure);
        else Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(failure);
    }

    private static bool MatchesSuccessContent(OpenApi doc, Operation row, JsonNode content)
    {
        var expectedShapes = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var alternative in row.Success.Split('|'))
        {
            var isMedia = alternative.StartsWith("text/") || alternative.StartsWith("application/");
            var separator = isMedia ? alternative.IndexOf(':') : -1;
            var media = isMedia ? alternative[..separator] : "application/json";
            var shape = isMedia ? alternative[(separator + 1)..] : alternative;
            if (!expectedShapes.TryGetValue(media, out var shapes))
                expectedShapes.Add(media, shapes = []);
            shapes.Add(shape);
        }

        if (content is not JsonObject mediaTypes || mediaTypes.Count != expectedShapes.Count) return false;
        if (row.Pair == "POST /register" && row.Status == 200 &&
            !HasRegistrationMessageReference(doc, mediaTypes["application/json"]?["schema"])) return false;

        if (row.Pair is "GET /users/{id}/profile-image" or "PUT /me/profile-image")
        {
            var schema = mediaTypes["application/json"]?["schema"];
            var message = row.Method == "GET" ? "Profile image is not uploaded so far." : "Photo was uploaded successfully!";
            var url = JsonSerializer.SerializeToElement(new { presignedUrl = "https://example.test/profile.jpg" });
            if (doc.InstanceError(schema, JsonSerializer.SerializeToElement(message)) != null ||
                doc.InstanceError(schema, url) != null) return false;
        }
        if (row.Pair == "GET /reports/generate")
        {
            var schema = mediaTypes["application/json"]?["schema"];
            if (doc.InstanceError(schema, ReportRows(true)) != null ||
                doc.InstanceError(schema, ReportRows(false)) != null ||
                ResponseInstanceError(doc, mediaTypes, "text/plain", JsonSerializer.SerializeToElement("Reports were not found")) != null)
                return false;
        }
        if (row.Pair == "DELETE /orders/{reservationId}" && ResponseInstanceError(doc, mediaTypes,
            "application/json", JsonSerializer.SerializeToElement("Pre-order canceled successfully.")) != null)
            return false;
        return expectedShapes.All(group => doc.MatchesAllowedShapes(mediaTypes[group.Key]?["schema"], group.Value, requireEveryShape: true));
    }

    private static bool HasRegistrationMessageReference(OpenApi doc, JsonNode? schema)
    {
        if (schema is not JsonObject { Count: 1 } reference ||
            !JsonNode.DeepEquals(reference["$ref"], "#/components/schemas/Message")) return false;

        var target = doc.Root["components"]?["schemas"]?["Message"];
        return target is JsonObject && JsonNode.DeepEquals(target["type"], "object") &&
            target["required"] is JsonArray required && required.Any(name => JsonNode.DeepEquals(name, "message")) &&
            target["properties"] is JsonObject properties && properties["message"] is JsonObject message &&
            JsonNode.DeepEquals(message["type"], "string") &&
            (!message.TryGetPropertyValue("nullable", out var nullable) || nullable?.GetValueKind() == JsonValueKind.False);
    }

    [Theory]
    [InlineData("oneOf")]
    [InlineData("anyOf")]
    public void PublicSuccessSchemaAlternatives(string keyword)
    {
        var doc = new OpenApi(JsonNode.Parse("""
            { "components": { "schemas": { "Message": {
                "type": "object", "required": ["message"], "properties": { "message": { "type": "string" } }
            } } } }
            """)!);
        var message = new JsonObject { ["$ref"] = "#/components/schemas/Message" };
        var image = JsonNode.Parse("""
            { "type": "object", "required": ["presignedUrl"], "properties": { "presignedUrl": { "type": "string" } } }
            """)!;
        var text = new JsonObject { ["type"] = "string" };
        var boolean = new JsonObject { ["type"] = "boolean" };

        JsonObject Union(params JsonNode[] branches) =>
            new() { [keyword] = new JsonArray(branches.Select(b => b.DeepClone()).ToArray()) };

        bool Accepts(string pair, JsonNode json, bool includePlainText = false)
        {
            var row = Operations.Single(operation => operation.Pair == pair);
            var content = new JsonObject { ["application/json"] = new JsonObject { ["schema"] = json.DeepClone() } };
            if (includePlainText)
                content["text/plain"] = new JsonObject { ["schema"] = text.DeepClone() };
            return MatchesSuccessContent(doc, row, content);
        }

        Assert.True(Accepts("POST /register", message));
        Assert.False(Accepts("POST /register", Union(message)));
        Assert.False(Accepts("POST /register", Union(message, boolean)));
        Assert.True(Accepts("PUT /me", doc.Resolve(message)));
        foreach (var pair in new[] { "GET /users/{id}/profile-image", "PUT /me/profile-image" })
        {
            Assert.True(Accepts(pair, Union(image, text)));
            Assert.True(Accepts(pair, Union(text, image)));
            Assert.False(Accepts(pair, image));
            Assert.False(Accepts(pair, text));
            Assert.False(Accepts(pair, Union(image, text, boolean)));
        }

        var serviceRows = ReportArraySchema(service: true);
        var salesRows = ReportArraySchema(service: false);
        Assert.True(Accepts("GET /reports/generate", Union(serviceRows, salesRows), includePlainText: true));
        Assert.False(Accepts("GET /reports/generate", Union(serviceRows, salesRows, text), includePlainText: true));
        Assert.False(Accepts("GET /reports/generate", Union(serviceRows, salesRows, text)));
    }

    [Theory]
    [InlineData("non-null string", true)]
    [InlineData("lookalike reference", false)]
    [InlineData("missing target", false)]
    [InlineData("inline object", false)]
    [InlineData("allOf wrapper", false)]
    [InlineData("non-object target", false)]
    [InlineData("optional message", false)]
    [InlineData("missing message property", false)]
    [InlineData("boolean message", false)]
    [InlineData("nullable message", false)]
    public void RegistrationSuccessDeclaration(string fixture, bool expected)
    {
        var messageProperty = new JsonObject { ["type"] = "string" };
        var properties = new JsonObject { ["message"] = messageProperty };
        var target = new JsonObject
        {
            ["type"] = "object",
            ["required"] = new JsonArray("message"),
            ["properties"] = properties
        };
        var schemas = new JsonObject { ["Message"] = target };
        var reference = new JsonObject { ["$ref"] = "#/components/schemas/Message" };
        JsonNode responseSchema = reference;

        switch (fixture)
        {
            case "non-null string":
                messageProperty["nullable"] = false;
                break;
            case "lookalike reference":
                schemas["Lookalike"] = target.DeepClone();
                reference["$ref"] = "#/components/schemas/Lookalike";
                break;
            case "missing target":
                schemas.Remove("Message");
                break;
            case "inline object":
                responseSchema = target.DeepClone();
                break;
            case "allOf wrapper":
                responseSchema = new JsonObject { ["allOf"] = new JsonArray(reference) };
                break;
            case "non-object target":
                target["type"] = "string";
                break;
            case "optional message":
                target.Remove("required");
                break;
            case "missing message property":
                properties.Remove("message");
                break;
            case "boolean message":
                messageProperty["type"] = "boolean";
                break;
            case "nullable message":
                messageProperty["nullable"] = true;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(fixture), fixture, "Unknown registration fixture.");
        }

        var doc = new OpenApi(new JsonObject { ["components"] = new JsonObject { ["schemas"] = schemas } });
        var content = new JsonObject { ["application/json"] = new JsonObject { ["schema"] = responseSchema } };
        var registration = Operations.Single(row => row.Pair == "POST /register");
        Assert.Equal(expected, MatchesSuccessContent(doc, registration, content));
    }

    private static JsonObject ReportArraySchema(bool service)
    {
        var properties = new JsonObject
        {
            ["startDate"] = new JsonObject { ["type"] = "string", ["format"] = "date" },
            ["endDate"] = new JsonObject { ["type"] = "string", ["format"] = "date" },
            ["reportType"] = new JsonObject { ["type"] = "integer", ["enum"] = new JsonArray(0, 1) },
            ["totalOrders"] = new JsonObject { ["type"] = "integer" }
        };
        string[] strings = service ? ["userId", "locationId", "locationName", "waiterId", "waiterName", "waiterEmail"]
            : ["userId", "locationId", "locationName"];
        string[] numbers = service ? ["workingHours", "avgServiceFeedback", "minServiceFeedback", "deltaAvgServiceFeedback", "deltaTotalOrders"]
            : ["avgCuisineFeedback", "minCuisineFeedback", "revenue", "deltaAvgCuisineFeedback", "deltaRevenue"];
        foreach (var name in strings) properties.Add(name, new JsonObject { ["type"] = "string" });
        foreach (var name in numbers) properties.Add(name, new JsonObject { ["type"] = "number" });
        return new JsonObject
        {
            ["type"] = "array",
            ["items"] = new JsonObject
            {
                ["type"] = "object",
                ["required"] = JsonSerializer.SerializeToNode(properties.Select(p => p.Key).ToArray()),
                ["properties"] = properties
            }
        };
    }

    [Fact]
    [Trait("CaseId", "API-REGISTRY-SET")]
    public void RegistryContainsExactlyThe69SourcePairs()
    {
        var entries = Production.Registry().Select(r => $"{r.Method} {r.Template}").ToArray();
        Assert.Equal(69, entries.Length);
        Assert.Equal(Operations.Select(r => r.Pair).Order(), entries.Order());
        Assert.Equal(69, entries.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    [Trait("CaseId", "API-OPENAPI-SET")]
    public void PublicPathsContainExactlyThe69SourceMethods()
    {
        var doc = OpenApi.Load();
        Assert.StartsWith("3.0.", doc.Root["openapi"]!.GetValue<string>());
        var actual = PublicMethodPairs(doc, 51);
        Assert.Equal(69, actual.Count);
        Assert.Equal(Operations.Select(r => $"{r.Method} {r.PublicPath}").Order(), actual.Order());
        var sectionCounts = Operations.GroupBy(r => r.Section)
            .Select(section => section.Count(r => actual.Contains($"{r.Method} {r.PublicPath}")));
        Assert.Equal(new[] { 9, 16, 6, 8, 9, 13, 3, 5 }, sectionCounts);
    }

    private static List<string> PublicMethodPairs(OpenApi doc, int expectedPaths)
    {
        var paths = doc.Root["paths"]!.AsObject().Select(p => p.Key).Where(path => !path.StartsWith("x-")).ToArray();
        Assert.Equal(expectedPaths, paths.Length);
        var actual = new List<string>();
        foreach (var path in paths)
        {
            foreach (var entry in doc.PathItem(path).AsObject())
            {
                if (entry.Key is "summary" or "description" or "parameters" or "servers" or "options" || entry.Key.StartsWith("x-")) continue;
                Assert.Contains(entry.Key, new[] { "get", "post", "put", "patch", "delete" });
                actual.Add($"{entry.Key.ToUpperInvariant()} {path}");
            }
        }
        return actual;
    }

    [Fact]
    [Trait("CaseId", "API-OPENAPI-SECURITY")]
    public void DeclaresCognitoSchemeAnd69ExplicitOverrides()
    {
        var doc = OpenApi.Load();
        var scheme = doc.Resolve(doc.Root["components"]!["securitySchemes"]!["cognito_authorizer"]);
        Assert.Equal("apiKey", (string?)scheme["type"]);
        Assert.Equal("Authorization", (string?)scheme["name"]);
        Assert.Equal("header", (string?)scheme["in"]);
        var protectedCount = 0;
        foreach (var row in Operations)
        {
            var operation = CheckOperationSecurity(doc, row);
            if (operation["security"]!.AsArray().Count > 0) protectedCount++;
        }
        Assert.Equal(41, protectedCount);
        Assert.Equal(28, Operations.Length - protectedCount);
    }

    public static IEnumerable<object[]> GuestDocumentationCases =>
        from row in Operations
        where row.Template.StartsWith("/guest/sessions/{guestSessionId}", StringComparison.Ordinal)
        from documentedTarget in new[] { true, false }
        select new object[] { row.CaseId, documentedTarget };

    [Theory]
    [MemberData(nameof(GuestDocumentationCases))]
    [Trait("CaseId", "API-OPENAPI-SECURITY")]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void GuestBearerDocumentation(string caseId, bool documentedTarget)
    {
        var row = Operations.Single(operation => operation.CaseId == caseId);
        const string documented = "Supply the guest session bearer.";
        var inherited = ParameterFixture("header", "Authorization", true, "string");
        inherited["description"] = documentedTarget ? "Header value." : documented;
        var target = ParameterFixture("header", "Authorization", true, "string");
        target["description"] = documentedTarget ? documented : "Header value.";
        var key = documentedTarget ? "P1" : "SessionBearer";
        var op = new JsonObject
        {
            ["security"] = new JsonArray(),
            ["parameters"] = new JsonArray(new JsonObject { ["$ref"] = $"#/components/parameters/{key}" })
        };
        var path = new JsonObject
        {
            ["parameters"] = new JsonArray(ParameterFixture("path", "guestSessionId", true, "string"), inherited),
            [row.Method.ToLowerInvariant()] = op
        };
        var doc = new OpenApi(new JsonObject
        {
            ["paths"] = new JsonObject { [row.PublicPath] = path },
            ["components"] = new JsonObject { ["parameters"] = new JsonObject { [key] = target } }
        });

        CheckParameters(row, doc, path, op);
        foreach (var field in new[] { "summary", "description" })
        {
            op[field] = documented;
            CheckOperationSecurity(doc, row);
            op.Remove(field);
        }
        var verdict = Record.Exception(() => CheckOperationSecurity(doc, row));
        if (documentedTarget) Assert.Null(verdict);
        else Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(verdict);

        inherited["description"] = documented;
        op.Remove("parameters");
        CheckParameters(row, doc, path, op);
        CheckOperationSecurity(doc, row);
    }

    [Theory]
    [InlineData("API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID")]
    [InlineData("API-DECL-GET-GUEST-SESSIONS-BY-GUEST-SESSION-ID-MENU")]
    [InlineData("API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES")]
    [InlineData("API-DECL-DELETE-GUEST-SESSIONS-BY-GUEST-SESSION-ID-DISHES")]
    [InlineData("API-DECL-POST-GUEST-SESSIONS-BY-GUEST-SESSION-ID-SUBMIT")]
    [Trait("Revision", "M2aTESTr17")]
    [Trait("CaseId", "API-OPENAPI-SECURITY")]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void GuestCredentialSource(string caseId)
    {
        var row = Operations.Single(operation => operation.CaseId == caseId);
        var guestId = ParameterFixture("path", "guestSessionId", true, "string");
        guestId["description"] = "Guest session identifier.";
        var header = ParameterFixture("header", "Authorization", true, "string");
        var operation = new JsonObject
        {
            ["security"] = new JsonArray(),
            ["parameters"] = new JsonArray(new JsonObject { ["$ref"] = "#/components/parameters/P1" })
        };
        var path = new JsonObject { ["parameters"] = new JsonArray(guestId), [row.Method.ToLowerInvariant()] = operation };
        var doc = new OpenApi(new JsonObject
        {
            ["paths"] = new JsonObject { [row.PublicPath] = path },
            ["components"] = new JsonObject { ["parameters"] = new JsonObject { ["P1"] = header } }
        });
        var cases = new (string Name, string Header, bool Accept)[]
        {
            ("r10 split sources", "Bearer account ID token.", false),
            ("session bearer", "Supply the guest session bearer.", true),
            ("header syntax", "Authorization: Bearer <SessionToken>", true),
            ("guest credential sent as bearer", "Send the guest session token as a bearer token", true),
            ("account selected instead of guest", "Use the account ID token instead of the guest session bearer.", false),
            ("guest selected instead of account", "Use the guest session bearer instead of the account ID token.", true)
        };

        (string Name, bool Expected, bool Actual) Observe(string name, bool expected)
        {
            var failure = Record.Exception(() => CheckOperationSecurity(doc, row));
            if (failure != null)
                Assert.IsAssignableFrom<Xunit.Sdk.XunitException>(failure);
            return (name, expected, failure == null);
        }

        CheckParameters(row, doc, path, operation);
        var verdicts = new List<(string Name, bool Expected, bool Actual)>();
        foreach (var example in cases)
        {
            header["description"] = example.Header;
            verdicts.Add(Observe(example.Name, example.Accept));
        }
        operation["summary"] = "Supply the guest session bearer.";
        header["description"] = "Bearer account ID token.";
        verdicts.Add(Observe("account header overrides guest summary", false));
        header["description"] = "Header value.";
        verdicts.Add(Observe("neutral header uses guest summary", true));
        Assert.All(verdicts, v => Assert.True(v.Expected == v.Actual,
            $"{row.CaseId}, {v.Name}: expected accept={v.Expected}, actual={v.Actual}."));
    }

    private static JsonNode CheckOperationSecurity(OpenApi doc, Operation row)
    {
        var path = doc.PathItem(row.PublicPath);
        var operation = path[row.Method.ToLowerInvariant()]!;
        CheckSecurity(row, operation, EffectiveParameters(doc, path, operation).Values);
        return operation;
    }

    private static void CheckSecurity(Operation row, JsonNode operation, IEnumerable<JsonNode> parameters)
    {
        var security = operation["security"]!.AsArray();
        if (row.Cognito)
        {
            var scheme = Assert.Single(Assert.Single(security)!.AsObject());
            Assert.Equal("cognito_authorizer", scheme.Key);
            Assert.Empty(scheme.Value!.AsArray());
        }
        else
        {
            Assert.Empty(security);
            if (row.Template.StartsWith("/guest/sessions/{guestSessionId}"))
            {
                var header = parameters.SingleOrDefault(p => (string?)p["in"] == "header" &&
                    string.Equals((string?)p["name"], "Authorization", StringComparison.OrdinalIgnoreCase));
                var documented = ClassifyCredential((string?)header?["description"]) switch
                {
                    CredentialDescription.Account => false,
                    CredentialDescription.Guest => true,
                    _ => ClassifyCredential((string?)operation["summary"]) == CredentialDescription.Guest
                      || ClassifyCredential((string?)operation["description"]) == CredentialDescription.Guest
                };
                Assert.True(documented, $"{row.CaseId} must document the guest session bearer.");
            }
        }
    }

    private enum CredentialDescription { Neutral, Guest, Account }

    private static CredentialDescription ClassifyCredential(string? description)
    {
        if (string.IsNullOrWhiteSpace(description)) return CredentialDescription.Neutral;

        const StringComparison comparison = StringComparison.OrdinalIgnoreCase;
        var alternative = description.IndexOf(" instead of ", comparison);
        var selected = alternative < 0 ? description : description[..alternative];
        if (selected.Contains("account ID token", comparison))
            return CredentialDescription.Account;

        var sessionCredential = selected.Contains("session bearer", comparison)
            || selected.Contains("session token", comparison)
            || selected.Contains("SessionToken", comparison);
        return sessionCredential && selected.Contains("bearer", comparison)
            ? CredentialDescription.Guest
            : CredentialDescription.Neutral;
    }

    [Fact]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void ResolvesAllReferencesAndChecksAllPublicSchemas()
    {
        var doc = OpenApi.Load();
        doc.CheckReferences(doc.Root);
        foreach (var row in Operations) CheckPublicOperation(doc, row);
    }

    [Theory]
    [InlineData("API-MAP-LOCATION-DISH", "DELETE /locations/{locationId}/dishes/{dishId}")]
    [InlineData("API-MAP-LOCATION-TABLES", "GET /locations/{locationId}/tables/all")]
    public void PublicLocationParameterIsRequiredId(string caseId, string pair)
    {
        var row = Operations.Single(r => r.Pair == pair);
        CheckLocationMapping(OpenApi.Load(), row, caseId);
    }

    private static void CheckLocationMapping(OpenApi doc, Operation row, string caseId)
    {
        var path = doc.PathItem(row.PublicPath);
        var operation = path[row.Method.ToLowerInvariant()];
        Assert.True(operation != null, caseId);
        CheckParameters(row, doc, path, operation!);
    }

    private static OpenApi LocationPathDocument(bool useReferences)
    {
        var root = JsonNode.Parse("""
            { "openapi":"3.0.3", "info":{"title":"Path Item fixture","version":"1"},
              "paths":{}, "x-path-items":{},
              "components":{"securitySchemes":{"cognito_authorizer":{"type":"apiKey","name":"Authorization","in":"header"}}} }
            """)!;
        var table = RequiredStrings("id", "locationId", "capacity", "tableNumber");
        table["properties"]!["capacity"] = FixtureType("integer");
        table["properties"]!["tableNumber"] = FixtureType("integer");
        AddPath("dish", "/locations/{id}/dishes/{dishId}", "delete", RequiredStrings("message"));
        AddPath("tables", "/locations/{id}/tables/all", "get", new JsonObject { ["type"] = "array", ["items"] = table });
        return new OpenApi(root);

        void AddPath(string key, string publicPath, string method, JsonNode success)
        {
            var parameters = new JsonArray(ParameterFixture("path", "id", true, "string"));
            if (key == "dish") parameters.Add(ParameterFixture("path", "dishId", true, "string"));
            var responses = new JsonObject();
            foreach (var status in new[] { "200", "400", "401", "403", "500" })
                responses[status] = new JsonObject
                {
                    ["description"] = status,
                    ["content"] = FixtureContent("application/json", status == "200" ? success : RequiredStrings("error"))
                };
            var item = new JsonObject
            {
                ["parameters"] = parameters,
                [method] = new JsonObject
                {
                    ["security"] = new JsonArray(new JsonObject { ["cognito_authorizer"] = new JsonArray() }),
                    ["responses"] = responses
                }
            };
            if (useReferences)
            {
                root["x-path-items"]![key] = item;
                root["paths"]![publicPath] = new JsonObject { ["$ref"] = $"#/x-path-items/{key}" };
            }
            else root["paths"]![publicPath] = item;
        }
    }

    [Theory]
    [InlineData("API-OPENAPI-SET")]
    [InlineData("per-operation")]
    [InlineData("API-OPENAPI-SECURITY")]
    [InlineData("API-OPENAPI-SCHEMAS")]
    [InlineData("API-MAP-LOCATION-DISH")]
    [InlineData("API-MAP-LOCATION-TABLES")]
    public void LocalPathItemEquivalence(string check)
    {
        var dish = Operations.Single(r => r.Pair == "DELETE /locations/{locationId}/dishes/{dishId}");
        var tables = Operations.Single(r => r.Pair == "GET /locations/{locationId}/tables/all");
        foreach (var useReferences in new[] { false, true })
        {
            var doc = LocationPathDocument(useReferences);
            switch (check)
            {
                case "API-OPENAPI-SET":
                    Assert.Equal(new[] { "DELETE /locations/{id}/dishes/{dishId}", "GET /locations/{id}/tables/all" },
                        PublicMethodPairs(doc, 2).Order(StringComparer.Ordinal));
                    break;
                case "per-operation":
                    CheckPublicOperation(doc, dish);
                    CheckPublicOperation(doc, tables);
                    break;
                case "API-OPENAPI-SECURITY":
                    CheckOperationSecurity(doc, dish);
                    CheckOperationSecurity(doc, tables);
                    break;
                case "API-OPENAPI-SCHEMAS":
                    doc.CheckReferences(doc.Root);
                    foreach (var row in new[] { dish, tables })
                        CheckOperationSchemas(doc, row, doc.PathItem(row.PublicPath)[row.Method.ToLowerInvariant()]!);
                    break;
                case "API-MAP-LOCATION-DISH": CheckLocationMapping(doc, dish, check); break;
                case "API-MAP-LOCATION-TABLES": CheckLocationMapping(doc, tables, check); break;
                default: throw new ArgumentOutOfRangeException(nameof(check));
            }
        }
    }

    private static Dictionary<(string Location, string Name), JsonNode> EffectiveParameters(OpenApi doc, JsonNode path, JsonNode operation)
    {
        // Operation parameters override inherited parameters with the same (in, name) pair.
        Dictionary<(string Location, string Name), JsonNode> Read(JsonNode owner) =>
            (owner["parameters"]?.AsArray() ?? []).Select(doc.Resolve)
                .ToDictionary(p => ((string)p["in"]!, (string)p["name"]!), p => p);
        var parameters = Read(path);
        foreach (var entry in Read(operation)) parameters[entry.Key] = entry.Value;
        return parameters;
    }

    private static void CheckParameters(Operation row, OpenApi doc, JsonNode path, JsonNode operation) =>
        CheckParameters(row, doc, EffectiveParameters(doc, path, operation));

    private static void CheckParameters(Operation row, OpenApi doc, Dictionary<(string Location, string Name), JsonNode> parameters)
    {
        var pathNames = Regex.Matches(row.PublicPath, @"\{([^}]+)\}").Select(m => m.Groups[1].Value).ToArray();
        var queryFields = Fields(row.Query);
        var expected = pathNames.Select(name => (Location: "path", Name: name))
            .Concat(queryFields.Select(field => (Location: "query", Name: field.Name))).ToList();
        if (row.Template.StartsWith("/guest/sessions/{guestSessionId}", StringComparison.Ordinal))
        {
            var bearer = parameters.SingleOrDefault(p => p.Key.Location == "header" &&
                p.Key.Name.Equals("Authorization", StringComparison.OrdinalIgnoreCase));
            if (bearer.Value != null)
            {
                expected.Add(bearer.Key);
                Assert.True((bool?)bearer.Value["required"] == true);
                doc.RequireShape(bearer.Value["schema"], "string");
            }
        }
        Assert.Equal(expected.Order(), parameters.Keys.Order());
        foreach (var name in pathNames)
        {
            var parameter = parameters[("path", name)];
            Assert.True((bool?)parameter["required"] == true);
            doc.RequireShape(parameter["schema"], "string");
        }
        foreach (var field in queryFields)
        {
            var parameter = parameters[("query", field.Name)];
            Assert.Equal(field.Required, (bool?)parameter["required"] ?? false);
            doc.RequireShape(parameter["schema"], field.Shape);
        }
    }

    private static void CheckError(OpenApi doc, Operation row, string status, JsonNode content)
    {
        var plain = status == "400" && row.Pair is "POST /tables" or "GET /reports/generate";
        Assert.Equal(plain ? "text/plain" : "application/json", Assert.Single(content.AsObject()).Key);
        if (plain)
        {
            doc.RequireShape(content["text/plain"]?["schema"], "string");
            return;
        }
        var schema = content["application/json"]?["schema"];
        if (status == "404" && row.Pair == "GET /dishes/{id}")
        {
            doc.RequireShape(schema, "{error}");
            Assert.Null(doc.InstanceError(schema, JsonSerializer.SerializeToElement(new { error = "Dish not found." })));
        }
        else if (status == "400" && row.Pair == "GET /available-tables")
            doc.RequireShape(schema, "Message");
        else if (status == "404" && row.Pair == "GET /guest/sessions/{guestSessionId}")
            doc.RequireShape(schema, "string");
        else if (status == "400" && (row.Pair.Contains("invite-token") || row.Pair.StartsWith("GET /guest/invites/") ||
                 row.Pair == "POST /guest/sessions" || row.Template.StartsWith("/guest/sessions/{guestSessionId}/") ||
                 row.Pair.StartsWith("DELETE /guest/groups/")))
            doc.RequireShape(schema, "GuestError");
        else
            Assert.True(doc.MatchesAllowedShapes(schema, ["{error}", "Message", "ValidationError", "GuestError", "string"],
                requireEveryShape: false),
                $"{row.Pair} HTTP {status} needs a documented error representation.");
        if (status == "400" && row.Pair == "POST /register")
            Assert.Null(doc.InstanceError(schema, RegistrationValidationBody()));
        if (status == "400" && row.Pair == "GET /guest/invites/{token}")
            Assert.Null(doc.InstanceError(schema, JsonSerializer.SerializeToElement(new
            {
                message = "Guest limit exceeded for this reservation.",
                errorCode = "GuestLimitExceeded"
            })));
    }

    internal static string? ResponseInstanceErrorFromPublicDocument(
        string publicPath, string method, string status, JsonElement body, string media = "application/json") =>
        ResponseInstanceError(OpenApi.Load(), publicPath, method, status, body, media);

    private static string? ResponseInstanceError(
        OpenApi doc, string publicPath, string method, string status, JsonElement body, string media = "application/json")
    {
        var content = ResponseContent(doc, publicPath, method, status);
        return ResponseInstanceError(doc, content, media, body);
    }

    private static string? ResponseInstanceError(OpenApi doc, JsonNode content, string media, JsonElement body) =>
        doc.InstanceError(content[media]?["schema"], body);

    private static JsonNode ResponseContent(OpenApi doc, string publicPath, string method, string status)
    {
        var path = doc.PathItem(publicPath);
        return doc.Resolve(path[method]!["responses"]![status])["content"]!;
    }

    [Theory]
    [InlineData(false, false, null)]
    [InlineData(true, false, "Missing required property 'traceId' at $.")]
    [InlineData(true, true, null)]
    [Trait("CaseId", "API-WIRE-ERROR-OBJECT")]
    public void Dish404InstanceMatchesResolvedSchema(bool requiresTraceId, bool suppliesTraceId, string? expectedError)
    {
        var root = JsonNode.Parse("""
            {
                "paths": {"/dishes/{id}": {"get": {"responses": {"404": {"$ref":"#/components/responses/DishMissing"}}}}},
                "components": {
                    "responses": {"DishMissing": {"content": {"application/json": {
                        "schema": {"$ref":"#/components/schemas/MissingBody"}
                    }}}},
                    "schemas": {"MissingBody": {
                        "type":"object", "required":["error"], "properties":{"error":{"type":"string"}}
                    }}
                }
            }
            """)!;
        if (requiresTraceId)
        {
            var schema = root["components"]!["schemas"]!["MissingBody"]!;
            schema["properties"]!["traceId"] = FixtureType("string");
            schema["required"]!.AsArray().Add("traceId");
        }
        var body = suppliesTraceId
            ? JsonSerializer.SerializeToElement(new { error = "Dish not found.", traceId = "test-trace" })
            : JsonSerializer.SerializeToElement(new { error = "Dish not found." });
        Assert.Equal(expectedError, ResponseInstanceError(new OpenApi(root), "/dishes/{id}", "get", "404", body));
    }

    private sealed record Field(string Name, bool Required, string Shape);

    private static Field[] Fields(string spec) => spec.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(part =>
    {
        var pair = part.Split(':', 2);
        return new Field(pair[0].TrimEnd('?'), !pair[0].EndsWith('?'), pair.Length == 1 ? "string" : pair[1]);
    }).ToArray();

    private const string DishFields = "id,name,description,dishType:DishDisplay,price:number,weight,calories,proteins,fats,carbohydrates,vitamins,imageUrl:string?,state:DishStateDisplay";
    private const string ReportFields = "startDate:date,endDate:date,userId,locationId,locationName";

    private static readonly Dictionary<string, string> Shapes = new()
    {
        ["Message"] = "message",
        ["User"] = "id,firstName,lastName,email,role",
        ["LocationWrite"] = "address,description,totalCapacity?:int,averageOccupancy,imageBase64?:string?,rating?:number",
        ["Location"] = "id,address,description,totalCapacity:int,averageOccupancy,imageUrl:string?,rating:number",
        ["Table"] = "id,locationId,capacity:int,tableNumber:int",
        ["DishWrite"] = "name,description,dishType?:DishInput,price?:number,weight,calories,proteins,fats,carbohydrates,vitamins,imageBase64?:string?,state?:StateInput,locationIds:string[]",
        ["Dish"] = DishFields,
        ["DishListItem"] = DishFields.Replace(",fats,", ",Fats,"),
        ["Booking"] = "tableId,startTime:time,endTime:time,guestCount?:int,customerEmail?:string?,customerId?:string?",
        ["Reservation"] = "id,tableId,tableNumber:int?,startTime:time,endTime:time,guestCount:int,status:ReservationStatus,customerId:string?,waiterId,locationAddress,restaurantName,hasSubmittedPreOrder:bool,guestInviteLinkAvailable:bool",
        ["Order"] = "orderId,reservationId,reservationAddress,reservationTime,orderItems:OrderItem[],status:OrderStatus,groupBonusTier:Tier?,discountPercent:int",
        ["ItemWrite"] = "dishId,quantity:int,state?:ItemState",
        ["OrderItem"] = "dish:Dish,quantity:int,state:ItemState",
        ["Invite"] = "GroupReservationId,LocationId,RestaurantName,LocationAddress,StartTime:time,EndTime:time,MaxGuestCount:int,TableNumber:int,InviterName",
        ["Delta"] = "dishId,quantity:int",
        ["Cart"] = "name,items:OrderItem[],total:number,isSubmitted:bool",
        ["GuestMenu"] = "dishes:CategoryMap",
        ["GuestDish"] = "id,name,description,price:number,weight,calories,proteins,fats,carbohydrates,vitamins,imageUrl:string?,state:GuestDishState,selectable:bool",
        ["GroupStatus"] = "currentParticipants:int,maxCapacity:int,status:GroupState,orderedCount:int,bonus:Bonus",
        ["Bonus"] = "state:BonusState,tier:Tier?,discountPercent:int,deadline:time?",
        ["Snapshot"] = "participants:Participant[],total:number,owner:Participant?",
        ["Participant"] = "id:string?,type:ParticipantType,name,items:OrderItem[],total:number,isSubmitted:bool",
        ["FeedbackWrite"] = "reservationId,userId?:string?,comment?:string?,rating:int,type:FeedbackType",
        ["FeedbackItem"] = "reservationId,locationId,userId:string?,comment:string?,rating:int,createdAt:time,type:FeedbackType,username:string?",
        ["ReportKey"] = ReportFields + ",reportType:ReportType",
        ["ServiceRow"] = ReportFields + ",reportType:ServiceReportType,waiterId,waiterName,waiterEmail,workingHours:number,totalOrders:int,avgServiceFeedback:number,minServiceFeedback:number,deltaAvgServiceFeedback:number,deltaTotalOrders:number",
        ["SalesRow"] = ReportFields + ",reportType:SalesReportType,totalOrders:int,avgCuisineFeedback:number,minCuisineFeedback:number,revenue:number,deltaAvgCuisineFeedback:number,deltaRevenue:number",
        ["Notification"] = "id,message,orderId:string?,reservationId:string?,createdAt:time,isRead:bool",
        ["GuestError"] = "message,errorCode:GuestCode",
        ["ValidationError"] = "title,errors:ValidationMap"
    };

    private static readonly Dictionary<string, string[]> Enums = new()
    {
        ["ReservationStatus"] = ["0", "1", "2", "3"], ["OrderStatus"] = ["0", "1", "2", "3"],
        ["ItemState"] = ["0", "1", "2"], ["ReportType"] = ["0", "1"], ["FeedbackType"] = ["0", "1"],
        ["DishNumeric"] = ["0", "1", "2"], ["DishNames"] = ["Appetizer", "MainCourse", "Dessert"],
        ["GuestDishState"] = ["OnStop", "Available", "OutOfStock"],
        ["DishDisplay"] = ["Appetizer", "Main course", "Dessert", "Unknown"],
        ["DishStateDisplay"] = ["On stop", "Available", "Out of stock", "Unknown"],
        ["Tier"] = ["TenPercentDiscount", "FreeDessert"], ["GroupState"] = ["Open", "Submitted", "Closed"],
        ["BonusState"] = ["InProgress", "Achieved", "Missed"], ["ParticipantType"] = ["Guest", "Owner"],
        ["SortBy"] = ["PriceAscending", "PriceDescending", "PopularityAscending", "PopularityDescending"],
        ["GuestCode"] = ["GroupReservationExpired", "GroupReservationSubmitted", "GuestLimitExceeded", "GuestSessionExpired", "OwnerSessionNotDeletable", "Unknown"]
    };

    private sealed class OpenApi(JsonNode root)
    {
        internal JsonNode Root { get; } = root;
        internal JsonNode PathItem(string publicPath) => Resolve(Root["paths"]![publicPath]);

        internal static OpenApi Load()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Restaurant.slnx")))
                directory = directory.Parent;
            Assert.NotNull(directory);
            var file = Path.Combine(directory!.FullName, "openapi.json");
            Assert.True(File.Exists(file), "Missing public declaration service/openapi.json.");
            var text = File.ReadAllText(file);
            using var raw = JsonDocument.Parse(text);
            CheckDuplicateMembers(raw.RootElement);
            return new OpenApi(JsonNode.Parse(text)!);
        }

        private static void CheckDuplicateMembers(JsonElement node)
        {
            if (node.ValueKind == JsonValueKind.Array)
                foreach (var item in node.EnumerateArray()) CheckDuplicateMembers(item);
            if (node.ValueKind != JsonValueKind.Object) return;
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in node.EnumerateObject())
            {
                Assert.True(names.Add(property.Name), $"Duplicate OpenAPI member {property.Name}.");
                CheckDuplicateMembers(property.Value);
            }
        }

        internal JsonNode Resolve(JsonNode? node)
        {
            Assert.NotNull(node);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            while (node!["$ref"] is JsonNode reference)
            {
                var pointer = reference.GetValue<string>();
                Assert.StartsWith("#/", pointer);
                Assert.True(seen.Add(pointer), $"Circular reference chain at {pointer}.");
                node = Root;
                foreach (var part in Uri.UnescapeDataString(pointer[2..]).Split('/'))
                {
                    node = node?[part.Replace("~1", "/").Replace("~0", "~")];
                    Assert.True(node != null, $"Missing OpenAPI reference {pointer}.");
                }
            }
            return node!;
        }

        internal void CheckReferences(JsonNode? node)
        {
            if (node is JsonArray array)
                foreach (var item in array) CheckReferences(item);
            if (node is not JsonObject obj) return;
            if (obj.ContainsKey("$ref")) Resolve(obj);
            foreach (var entry in obj) CheckReferences(entry.Value);
        }

        internal string? InstanceError(JsonNode? node, JsonElement value, string path = "$")
        {
            if (node is not JsonObject) return $"Missing schema at {path}.";
            var schema = Resolve(node);
            if (schema["allOf"] is JsonArray intersection)
            {
                foreach (var part in intersection)
                    if (InstanceError(part, value, path) is string failure) return failure;
            }
            foreach (var keyword in new[] { "oneOf", "anyOf" })
            {
                if (schema[keyword] is not JsonArray alternatives) continue;
                var count = alternatives.Count(branch => InstanceError(branch, value, path) == null);
                if (count == 0 || (keyword == "oneOf" && count != 1))
                    return $"{count} matching {keyword} alternatives at {path}.";
            }
            var type = (string?)schema["type"];
            var kind = value.ValueKind;
            if (type != null)
            {
                var compatible = kind == JsonValueKind.Null ? (bool?)schema["nullable"] == true : type switch
                {
                    "object" => kind == JsonValueKind.Object,
                    "array" => kind == JsonValueKind.Array,
                    "string" => kind == JsonValueKind.String,
                    "number" => kind == JsonValueKind.Number,
                    "integer" => kind == JsonValueKind.Number && value.TryGetInt64(out _),
                    "boolean" => kind is JsonValueKind.True or JsonValueKind.False,
                    _ => false
                };
                if (!compatible) return $"Expected {type} at {path}.";
            }
            if (schema["enum"] is JsonArray allowed && !allowed.Any(item => JsonNode.DeepEquals(item, JsonNode.Parse(value.GetRawText()))))
                return $"Value outside enum at {path}.";
            if (kind == JsonValueKind.String)
            {
                var text = value.GetString()!;
                if (schema["pattern"] is JsonValue pattern &&
                    !Regex.IsMatch(text, pattern.GetValue<string>(), RegexOptions.ECMAScript,
                        TimeSpan.FromSeconds(1)))
                    return $"String does not match pattern at {path}.";
                var length = text.EnumerateRunes().Count();
                if (schema["minLength"] is JsonNode minimum && length < minimum.GetValue<int>())
                    return $"String is shorter than minLength at {path}.";
                if (schema["maxLength"] is JsonNode maximum && length > maximum.GetValue<int>())
                    return $"String exceeds maxLength at {path}.";
            }
            if (kind == JsonValueKind.Array && schema["items"] is JsonNode items)
            {
                var index = 0;
                foreach (var item in value.EnumerateArray())
                {
                    if (InstanceError(items, item, $"{path}[{index}]") is string failure) return failure;
                    index++;
                }
            }
            if (kind != JsonValueKind.Object) return null;
            if (schema["required"] is JsonArray required)
                foreach (var field in required)
                    if (!value.TryGetProperty((string)field!, out _)) return $"Missing required property '{field}' at {path}.";
            foreach (var field in value.EnumerateObject())
            {
                var propertySchema = schema["properties"]?[field.Name];
                if (propertySchema == null && JsonNode.DeepEquals(schema["additionalProperties"], false))
                    return $"Unexpected property '{field.Name}' at {path}.";
                propertySchema ??= schema["additionalProperties"] as JsonObject;
                if (propertySchema != null && InstanceError(propertySchema, field.Value, $"{path}.{field.Name}") is string failure)
                    return failure;
            }
            return null;
        }

        private JsonObject? Schema(JsonNode node)
        {
            var schema = Resolve(node).AsObject();
            if (schema["allOf"] is not JsonArray parts) return schema;
            var combined = new JsonObject();
            var propertyDefinitions = new List<KeyValuePair<string, JsonNode?>>();
            var required = new HashSet<string>();
            var types = new HashSet<string>();
            var allTypedPartsAllowNull = true;
            foreach (var part in parts.Select(p => Schema(p!)).Append(schema))
            {
                if (part is null) return null;
                foreach (var entry in part)
                {
                    if (entry.Key == "properties")
                        propertyDefinitions.AddRange(entry.Value!.AsObject());
                    else if (entry.Key == "required")
                        foreach (var name in entry.Value!.AsArray()) required.Add((string)name!);
                    else if (entry.Key == "type")
                    {
                        types.Add((string)entry.Value!);
                        allTypedPartsAllowNull &= (bool?)part["nullable"] == true;
                    }
                    else if (entry.Key is not ("allOf" or "nullable"))
                        combined[entry.Key] = entry.Value?.DeepClone();
                }
            }
            // An integer satisfies both number and integer constraints.
            if (types.Contains("integer")) types.Remove("number");
            if (types.Count > 1) return null;
            if (types.Count == 1)
            {
                combined["type"] = types.Single();
                combined["nullable"] = allTypedPartsAllowNull;
            }
            if (propertyDefinitions.Count > 0)
            {
                var fields = new JsonObject();
                foreach (var field in propertyDefinitions.GroupBy(definition => definition.Key))
                {
                    var constraints = field.Select(definition => definition.Value?.DeepClone()).ToArray();
                    fields[field.Key] = constraints.Length == 1 ? constraints[0] :
                        new JsonObject { ["allOf"] = new JsonArray(constraints) };
                }
                combined["properties"] = fields;
            }
            if (required.Count > 0) combined["required"] = JsonSerializer.SerializeToNode(required);
            return combined;
        }

        internal void RequireShape(JsonNode? schema, string expected) =>
            Assert.True(Matches(schema, expected), $"Expected {expected} at {schema?.GetPath() ?? "(absent schema)"}.");

        internal bool MatchesAllowedShapes(JsonNode? schema, IReadOnlyList<string> expected, bool requireEveryShape)
        {
            var leaves = new List<JsonObject>();
            return CollectAlternatives(schema, leaves) &&
                leaves.All(leaf => expected.Any(shape => Matches(leaf, shape))) &&
                (!requireEveryShape || expected.All(shape => leaves.Any(leaf => Matches(leaf, shape))));
        }

        private bool CollectAlternatives(JsonNode? node, List<JsonObject> leaves)
        {
            if (node is not JsonObject) return false;
            var schema = Schema(node);
            if (schema is null) return false;
            var alternatives = schema["oneOf"] ?? schema["anyOf"];
            if (alternatives == null)
            {
                leaves.Add(schema);
                return true;
            }
            return alternatives is JsonArray { Count: > 0 } branches &&
                (schema["type"] != null || (bool?)schema["nullable"] != true) &&
                branches.All(branch => CollectAlternatives(ApplyUnionConstraints(schema, branch), leaves));
        }

        private static JsonNode? ApplyUnionConstraints(JsonObject parent, JsonNode? branch)
        {
            if (branch is not JsonObject) return null;
            var constraints = new JsonObject();
            foreach (var (key, value) in parent)
                if (key is not ("oneOf" or "anyOf")) constraints[key] = value?.DeepClone();
            return constraints.Count == 0 ? branch : new JsonObject { ["allOf"] = new JsonArray(constraints, branch.DeepClone()) };
        }

        private bool Matches(JsonNode? node, string expected)
        {
            if (node is not JsonObject) return false;
            var schema = Schema(node);
            if (schema is null) return false;
            if (expected is "DishInput" or "StateInput")
            {
                var field = expected == "DishInput" ? "dishType" : "state";
                return MatchesAllowedShapes(node, ["DishNumeric", expected == "DishInput" ? "DishNames" : "GuestDishState"],
                    requireEveryShape: true) && DishEnumValues(field).All(value => InstanceError(node, value) == null);
            }

            var nullable = expected.EndsWith('?');
            var union = (schema["oneOf"] ?? schema["anyOf"])?.AsArray();
            if (union != null)
            {
                var branches = union.Select(branch => ApplyUnionConstraints(schema, branch)).ToArray();
                var allowsNull = (schema["type"] == null && (bool?)schema["nullable"] == true) ||
                    branches.Any(branch => branch is JsonObject && (bool?)Schema(branch)?["nullable"] == true);
                if (nullable != allowsNull) return false;
                bool MatchesBranch(JsonNode? branch) => branch is JsonObject &&
                    Matches(branch, (bool?)Schema(branch)?["nullable"] == true ? expected : expected.TrimEnd('?'));
                return branches.Length > 0 && branches.All(MatchesBranch);
            }
            if (nullable != ((bool?)schema["nullable"] ?? false)) return false;
            expected = expected.TrimEnd('?');
            var type = (string?)schema["type"];
            if (expected.EndsWith("[]")) return type == "array" && Matches(schema["items"], expected[..^2]);
            if (expected is "ServiceReportType" or "SalesReportType")
            {
                var discriminator = expected == "ServiceReportType" ? 0 : 1;
                if (JsonNode.DeepEquals(schema["enum"], new JsonArray(discriminator))) return type == "integer";
                if (schema["enum"] is not JsonArray { Count: 2 }) return false;
                expected = "ReportType";
            }
            if (Enums.TryGetValue(expected, out var values))
            {
                var numbers = char.IsDigit(values[0][0]);
                var entries = schema["enum"]?.AsArray().Where(v => v != null).ToArray();
                return type == (numbers ? "integer" : "string") && entries != null &&
                    entries.All(v => v!.GetValueKind() == (numbers ? JsonValueKind.Number : JsonValueKind.String)) &&
                    entries.Select(v => v!.ToString()).Order().SequenceEqual(values.Order());
            }
            if (expected is "CategoryMap" or "ValidationMap")
            {
                if (type != "object") return false;
                if (schema["additionalProperties"] is JsonObject value)
                    return Matches(value, expected == "CategoryMap" ? "GuestDish[]" : "string[]");
                return expected == "CategoryMap" && schema["properties"] is JsonObject categories &&
                    categories.Select(p => p.Key).Order().SequenceEqual(Enums["DishNames"].Order()) &&
                    categories.All(p => Matches(p.Value, "GuestDish[]"));
            }
            if (expected.StartsWith('{') || Shapes.ContainsKey(expected))
            {
                if (type != "object" || schema["properties"] is not JsonObject properties) return false;
                if (expected is "ServiceRow" or "SalesRow" && InstanceError(node, ReportRows(expected == "ServiceRow")[0]) != null)
                    return false;
                var fields = Fields(expected.StartsWith('{') ? expected[1..^1] : Shapes[expected]);
                var required = (schema["required"]?.AsArray() ?? []).Select(n => (string)n!).Order();
                return fields.Select(f => f.Name).Order().SequenceEqual(properties.Select(p => p.Key).Order()) &&
                    fields.Where(f => f.Required).Select(f => f.Name).Order().SequenceEqual(required) &&
                    fields.All(f => Matches(properties[f.Name], f.Shape));
            }
            return expected switch
            {
                "int" => type == "integer",
                "number" => type == "number",
                "bool" => type == "boolean",
                "time" => type == "string" && (string?)schema["format"] == "date-time",
                "date" => type == "string" && (string?)schema["format"] == "date",
                "binary" => type == "string" && (string?)schema["format"] == "binary",
                "string" => type == "string",
                _ => throw new InvalidOperationException($"Unknown fixture type {expected}.")
            };
        }
    }
}
