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
        var doc = OpenApi.Load();
        var path = doc.Root["paths"]![row.PublicPath]!;
        var op = path[row.Method.ToLowerInvariant()]!;
        CheckSecurity(row, op);
        CheckParameters(row, doc, path, op);
        if (row.Body == "")
            Assert.Null(op["requestBody"]);
        else
        {
            var body = doc.Resolve(op["requestBody"]);
            Assert.True((bool?)body["required"] == true, row.Pair);
            doc.RequireShape(body["content"]!["application/json"]!["schema"], row.Body);
        }

        var responses = op["responses"]!.AsObject();
        var statuses = row.Errors.Split(',').Append(row.Status.ToString()).Order();
        Assert.Equal(statuses, responses.Select(r => r.Key).Order());
        var success = doc.Resolve(responses[row.Status.ToString()])["content"]!;
        Assert.True(MatchesSuccessContent(doc, row.Success, success), $"{row.Pair} HTTP {row.Status} expects {row.Success}.");
        foreach (var status in row.Errors.Split(','))
            CheckError(doc, row, status, doc.Resolve(responses[status])["content"]!);
    }

    private static bool MatchesSuccessContent(OpenApi doc, string expected, JsonNode content)
    {
        var expectedShapes = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var alternative in expected.Split('|'))
        {
            var isMedia = alternative.StartsWith("text/") || alternative.StartsWith("application/");
            var separator = isMedia ? alternative.IndexOf(':') : -1;
            var media = isMedia ? alternative[..separator] : "application/json";
            var shape = isMedia ? alternative[(separator + 1)..] : alternative;
            if (!expectedShapes.TryGetValue(media, out var shapes))
                expectedShapes.Add(media, shapes = []);
            shapes.Add(shape);
        }

        return content is JsonObject mediaTypes && mediaTypes.Count == expectedShapes.Count &&
            expectedShapes.All(group => doc.MatchesSuccessShapes(mediaTypes[group.Key]?["schema"], group.Value));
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

        JsonNode MessageWith(JsonNode property)
        {
            var schema = doc.Resolve(message).DeepClone();
            schema["properties"]!["message"] = property.DeepClone();
            return schema;
        }

        bool Accepts(string pair, JsonNode json, bool includePlainText = false)
        {
            var expected = Operations.Single(row => row.Pair == pair).Success;
            var content = new JsonObject { ["application/json"] = new JsonObject { ["schema"] = json.DeepClone() } };
            if (includePlainText)
                content["text/plain"] = new JsonObject { ["schema"] = text.DeepClone() };
            return MatchesSuccessContent(doc, expected, content);
        }

        Assert.True(Accepts("POST /register", message));
        Assert.False(Accepts("POST /register", Union(message, boolean)));
        Assert.False(Accepts("POST /register", Union(message, Union(boolean))));
        Assert.False(Accepts("POST /register", Union(message, Union())));
        Assert.True(Accepts("POST /register", MessageWith(text)));
        Assert.True(Accepts("POST /register", MessageWith(Union(text))));
        Assert.False(Accepts("POST /register", MessageWith(Union(text, boolean))));
        Assert.False(Accepts("POST /register", MessageWith(Union(boolean, text))));
        Assert.False(Accepts("POST /register", MessageWith(Union(text, Union(boolean)))));
        Assert.False(Accepts("POST /register", MessageWith(Union())));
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
    [InlineData("oneOf", "message", "boolean", false)]
    [InlineData("oneOf", "message", "string", true)]
    [InlineData("anyOf", "message", "boolean", false)]
    [InlineData("anyOf", "message", "string", true)]
    [InlineData("oneOf", "root", "boolean", false)]
    [InlineData("oneOf", "root", "object", true)]
    [InlineData("anyOf", "root", "boolean", false)]
    [InlineData("anyOf", "root", "object", true)]
    public void RegistrationSuccessUnionParentType(string keyword, string location, string parentType, bool expected)
    {
        var message = JsonNode.Parse("""
            { "type": "object", "required": ["message"], "properties": { "message": { "type": "string" } } }
            """)!;
        var schemas = new JsonObject { ["Message"] = message };
        var doc = new OpenApi(new JsonObject { ["components"] = new JsonObject { ["schemas"] = schemas } });
        var union = new JsonObject { ["type"] = parentType };
        JsonNode responseSchema;
        if (location == "message")
        {
            union[keyword] = new JsonArray(new JsonObject { ["type"] = "string" });
            responseSchema = message.DeepClone();
            responseSchema["properties"]!["message"] = union;
        }
        else
        {
            union[keyword] = new JsonArray(new JsonObject { ["$ref"] = "#/components/schemas/Message" });
            responseSchema = union;
        }

        var content = new JsonObject { ["application/json"] = new JsonObject { ["schema"] = responseSchema } };
        var registration = Operations.Single(row => row.Pair == "POST /register");
        Assert.Equal(expected, MatchesSuccessContent(doc, registration.Success, content));
    }

    [Theory]
    [InlineData("boolean", "string", null, null, false)]
    [InlineData("string", "boolean", null, null, false)]
    [InlineData("string", "string", null, null, true)]
    [InlineData("string", "string", false, true, true)]
    [InlineData("string", "string", true, false, true)]
    [InlineData("string", "string", true, true, false)]
    public void RegistrationSuccessAllOf(
        string firstType, string secondType, bool? firstNullable, bool? secondNullable, bool expected)
    {
        static JsonObject Message(string propertyType, bool? nullable)
        {
            var property = new JsonObject { ["type"] = propertyType };
            if (nullable.HasValue) property["nullable"] = nullable.Value;
            return new JsonObject
            {
                ["type"] = "object",
                ["required"] = new JsonArray("message"),
                ["properties"] = new JsonObject { ["message"] = property }
            };
        }

        var schemas = new JsonObject { ["FirstMessage"] = Message(firstType, firstNullable) };
        var doc = new OpenApi(new JsonObject { ["components"] = new JsonObject { ["schemas"] = schemas } });
        var reference = new JsonObject { ["$ref"] = "#/components/schemas/FirstMessage" };
        var schema = new JsonObject { ["allOf"] = new JsonArray(reference, Message(secondType, secondNullable)) };
        var content = new JsonObject { ["application/json"] = new JsonObject { ["schema"] = schema } };
        var registration = Operations.Single(row => row.Pair == "POST /register");

        Assert.Equal(expected, MatchesSuccessContent(doc, registration.Success, content));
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
        var paths = doc.Root["paths"]!.AsObject().Where(p => !p.Key.StartsWith("x-")).ToArray();
        Assert.Equal(51, paths.Length);
        var actual = new List<string>();
        foreach (var (path, item) in paths)
        {
            foreach (var entry in doc.Resolve(item).AsObject())
            {
                if (entry.Key is "summary" or "description" or "parameters" or "servers" or "options" || entry.Key.StartsWith("x-")) continue;
                Assert.Contains(entry.Key, new[] { "get", "post", "put", "patch", "delete" });
                actual.Add($"{entry.Key.ToUpperInvariant()} {path}");
            }
        }
        Assert.Equal(69, actual.Count);
        Assert.Equal(Operations.Select(r => $"{r.Method} {r.PublicPath}").Order(), actual.Order());
        var sectionCounts = Operations.GroupBy(r => r.Section)
            .Select(section => section.Count(r => actual.Contains($"{r.Method} {r.PublicPath}")));
        Assert.Equal(new[] { 9, 16, 6, 8, 9, 13, 3, 5 }, sectionCounts);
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
            var operation = doc.Root["paths"]![row.PublicPath]![row.Method.ToLowerInvariant()]!;
            CheckSecurity(row, operation);
            if (operation["security"]!.AsArray().Count > 0) protectedCount++;
        }
        Assert.Equal(41, protectedCount);
        Assert.Equal(28, Operations.Length - protectedCount);
    }

    private static void CheckSecurity(Operation row, JsonNode operation)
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
                var documentation = $"{operation["summary"]} {operation["description"]} {operation["parameters"]}";
                Assert.Contains("bearer", documentation, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("session", documentation, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    [Fact]
    [Trait("CaseId", "API-OPENAPI-SCHEMAS")]
    public void ResolvesAllReferencesAndChecksAllPublicSchemas()
    {
        var doc = OpenApi.Load();
        doc.CheckReferences(doc.Root);
        foreach (var row in Operations) PublicOperationHasItsSourceContract(row.CaseId);
    }

    [Theory]
    [InlineData("API-MAP-LOCATION-DISH", "DELETE /locations/{locationId}/dishes/{dishId}")]
    [InlineData("API-MAP-LOCATION-TABLES", "GET /locations/{locationId}/tables/all")]
    public void PublicLocationParameterIsRequiredId(string caseId, string pair)
    {
        var row = Operations.Single(r => r.Pair == pair);
        var doc = OpenApi.Load();
        var path = doc.Root["paths"]![row.PublicPath];
        Assert.True(path != null, caseId);
        CheckParameters(row, doc, path!, path![row.Method.ToLowerInvariant()]!);
    }

    private static void CheckParameters(Operation row, OpenApi doc, JsonNode path, JsonNode operation)
    {
        // Operation parameters override inherited parameters with the same (in, name) pair.
        Dictionary<(string Location, string Name), JsonNode> Read(JsonNode owner) =>
            (owner["parameters"]?.AsArray() ?? []).Select(doc.Resolve)
                .ToDictionary(p => ((string)p["in"]!, (string)p["name"]!), p => p);
        var parameters = Read(path);
        foreach (var entry in Read(operation)) parameters[entry.Key] = entry.Value;

        var pathNames = Regex.Matches(row.PublicPath, @"\{([^}]+)\}").Select(m => m.Groups[1].Value).ToArray();
        var queryFields = Fields(row.Query);
        Assert.Equal(pathNames.Order(), parameters.Keys.Where(k => k.Location == "path").Select(k => k.Name).Order());
        Assert.Equal(queryFields.Select(q => q.Name).Order(), parameters.Keys.Where(k => k.Location == "query").Select(k => k.Name).Order());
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
        if (status == "400" && row.Pair is "POST /tables" or "GET /reports/generate")
        {
            doc.RequireShape(content["text/plain"]?["schema"], "string");
            return;
        }
        var schema = content["application/json"]?["schema"];
        if (status == "400" && row.Pair == "GET /available-tables")
            doc.RequireShape(schema, "Message");
        else if (status == "404" && row.Pair == "GET /guest/sessions/{guestSessionId}")
            doc.RequireShape(schema, "string");
        else if (status == "400" && (row.Pair.Contains("invite-token") || row.Pair.StartsWith("GET /guest/invites/") ||
                 row.Pair == "POST /guest/sessions" || row.Template.StartsWith("/guest/sessions/{guestSessionId}/") ||
                 row.Pair.StartsWith("DELETE /guest/groups/")))
            doc.RequireShape(schema, "GuestError");
        else
            Assert.True(new[] { "{error}", "Message", "ValidationError", "GuestError", "string" }.Any(s => doc.Matches(schema, s)),
                $"{row.Pair} HTTP {status} needs a documented error representation.");
    }

    private sealed record Field(string Name, bool Required, string Shape);

    private static Field[] Fields(string spec) => spec.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(part =>
    {
        var pair = part.Split(':', 2);
        return new Field(pair[0].TrimEnd('?'), !pair[0].EndsWith('?'), pair.Length == 1 ? "string" : pair[1]);
    }).ToArray();

    private const string DishFields = "id,name,description,dishType:DishDisplay,price:number,weight,calories,proteins,fats,carbohydrates,vitamins,imageUrl:string?,state:DishStateDisplay";
    private const string ReportFields = "startDate:date,endDate:date,userId,locationId,locationName,reportType:ReportType";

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
        ["ReportKey"] = ReportFields,
        ["ServiceRow"] = ReportFields + ",waiterId,waiterName,waiterEmail,workingHours:number,totalOrders:int,avgServiceFeedback:number,minServiceFeedback:number,deltaAvgServiceFeedback:number,deltaTotalOrders:number",
        ["SalesRow"] = ReportFields + ",totalOrders:int,avgCuisineFeedback:number,minCuisineFeedback:number,revenue:number,deltaAvgCuisineFeedback:number,deltaRevenue:number",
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

        internal bool MatchesSuccessShapes(JsonNode? schema, List<string> expected)
        {
            var leaves = new List<JsonObject>();
            return CollectSuccessLeaves(schema, leaves) &&
                leaves.All(leaf => expected.Any(shape => Matches(leaf, shape, exactSuccessAlternatives: true))) &&
                expected.All(shape => leaves.Any(leaf => Matches(leaf, shape, exactSuccessAlternatives: true)));
        }

        private bool CollectSuccessLeaves(JsonNode? node, List<JsonObject> leaves)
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
            // Every documented success body has a non-null top-level shape.
            return alternatives is JsonArray { Count: > 0 } branches &&
                (schema["type"] != null || (bool?)schema["nullable"] != true) &&
                branches.All(branch => CollectSuccessLeaves(ApplyUnionType(schema, branch), leaves));
        }

        private static JsonNode? ApplyUnionType(JsonObject parent, JsonNode? branch)
        {
            if (parent["type"] is not JsonNode type || branch is not JsonObject) return branch;
            var constraint = new JsonObject { ["type"] = type.DeepClone() };
            if (parent["nullable"] is JsonNode nullable) constraint["nullable"] = nullable.DeepClone();
            return new JsonObject { ["allOf"] = new JsonArray(constraint, branch.DeepClone()) };
        }

        internal bool Matches(JsonNode? node, string expected, bool exactSuccessAlternatives = false)
        {
            if (node is not JsonObject) return false;
            var schema = Schema(node);
            if (schema is null) return false;
            bool MatchesChild(JsonNode? child, string shape) => Matches(child, shape, exactSuccessAlternatives);

            if (expected is "DishInput" or "StateInput")
                return MatchesChild(node, "DishNumeric") && MatchesChild(node, expected == "DishInput" ? "DishNames" : "GuestDishState");

            var nullable = expected.EndsWith('?');
            var union = (schema["oneOf"] ?? schema["anyOf"])?.AsArray();
            if (union != null)
            {
                IEnumerable<JsonNode?> branches = exactSuccessAlternatives
                    ? union.Select(branch => ApplyUnionType(schema, branch)).ToArray()
                    : union;
                var allowsNull = ((!exactSuccessAlternatives || schema["type"] == null) && (bool?)schema["nullable"] == true) ||
                    branches.Any(branch => branch is JsonObject && (bool?)Schema(branch)?["nullable"] == true);
                if (nullable != allowsNull) return false;
                bool MatchesBranch(JsonNode? branch) => branch is JsonObject &&
                    MatchesChild(branch, (bool?)Schema(branch)?["nullable"] == true ? expected : expected.TrimEnd('?'));
                return exactSuccessAlternatives
                    ? union.Count > 0 && branches.All(MatchesBranch)
                    : branches.Any(MatchesBranch);
            }
            if (nullable != ((bool?)schema["nullable"] ?? false)) return false;
            expected = expected.TrimEnd('?');
            var type = (string?)schema["type"];
            if (expected.EndsWith("[]")) return type == "array" && MatchesChild(schema["items"], expected[..^2]);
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
                    return MatchesChild(value, expected == "CategoryMap" ? "GuestDish[]" : "string[]");
                return expected == "CategoryMap" && schema["properties"] is JsonObject categories &&
                    categories.Select(p => p.Key).Order().SequenceEqual(Enums["DishNames"].Order()) &&
                    categories.All(p => MatchesChild(p.Value, "GuestDish[]"));
            }
            if (expected.StartsWith('{') || Shapes.ContainsKey(expected))
            {
                if (type != "object" || schema["properties"] is not JsonObject properties) return false;
                var fields = Fields(expected.StartsWith('{') ? expected[1..^1] : Shapes[expected]);
                var required = (schema["required"]?.AsArray() ?? []).Select(n => (string)n!).Order();
                return fields.Select(f => f.Name).Order().SequenceEqual(properties.Select(p => p.Key).Order()) &&
                    fields.Where(f => f.Required).Select(f => f.Name).Order().SequenceEqual(required) &&
                    fields.All(f => MatchesChild(properties[f.Name], f.Shape));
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
