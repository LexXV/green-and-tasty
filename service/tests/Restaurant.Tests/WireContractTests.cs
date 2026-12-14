using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;

namespace Restaurant.Tests;

public class WireContractTests
{
    // Construct production DTOs from synthetic data, then let the Lambda serialize the typed result.
    private static object Dto(string name, object values)
    {
        var type = name.EndsWith("[]") ? Production.Type(name[..^2]).MakeArrayType() : Production.Type(name);
        return JsonSerializer.Deserialize(JsonSerializer.Serialize(values), type, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        }) ?? throw new InvalidOperationException($"Could not create fixture for {name}.");
    }

    private static readonly DateTimeOffset Clock = new(2030, 1, 7, 10, 0, 0, TimeSpan.Zero);

    private static object Dish => new
    {
        id = "salad", name = "Salad", description = "Garden salad", dishType = "Appetizer",
        price = 7.50m, weight = "180g", calories = "100", proteins = "2g", fats = "4g",
        carbohydrates = "10g", vitamins = "C", imageUrl = (string?)null, state = "Available"
    };

    private static object Reservation(string? customer) => new
    {
        id = "R", tableId = "T4", tableNumber = (int?)null, startTime = Clock.AddDays(3),
        endTime = Clock.AddDays(3).AddMinutes(90), guestCount = 2, status = 0, customerId = customer,
        waiterId = "W", locationAddress = "Test Hall", restaurantName = "Green & Tasty",
        hasSubmittedPreOrder = false, guestInviteLinkAvailable = false
    };

    private static object Order => new
    {
        orderId = "O", reservationId = "R", reservationAddress = "Test Hall", reservationTime = "Jan 10, 2030, 10:00 AM - 11:30 AM",
        orderItems = new[] { new { dish = Dish, quantity = 1, state = 1 } }, status = 3,
        groupBonusTier = (string?)null, discountPercent = 0
    };

    private static async Task<APIGatewayProxyResponse> Invoke(
        string operation, APIGatewayProxyRequest request, Func<HandlerCall, object> produce)
    {
        var fixture = new RecordingRoutes();
        fixture.Register(operation, produce);
        var response = await RecordingRoutes.Invoke(fixture.CreateFunction(), request);
        Assert.Equal(operation, Assert.Single(fixture.Calls).Operation);
        return response;
    }

    private static JsonElement Json(APIGatewayProxyResponse response, int status)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/json", MediaTypeHeaderValue.Parse(response.Headers["Content-Type"]).MediaType);
        Assert.False(response.IsBase64Encoded);
        using var document = JsonDocument.Parse(response.Body);
        return document.RootElement.Clone();
    }

    [Theory]
    [InlineData("API-WIRE-BOOKING-STATUS", "GET /reservations/{reservationId}", "/reservations/R", "Reservation")]
    [InlineData("API-WIRE-ORDER-STATUS", "GET /orders/{reservationId}", "/orders/R", "Order")]
    [InlineData("API-WIRE-ITEM-STATE", "GET /orders/{reservationId}", "/orders/R", "Order")]
    public async Task SerializesNumericStatusAndItemState(string caseId, string operation, string path, string type)
    {
        var response = await Invoke(operation, RecordingRoutes.Request("GET", path, "C"),
            _ => Production.Response("Json", 200, Dto(type, type == "Order" ? Order : Reservation("C"))));
        var json = Json(response, 200);
        if (caseId == "API-WIRE-ITEM-STATE")
            Assert.Equal(1, Assert.Single(json.GetProperty("orderItems").EnumerateArray()).GetProperty("state").GetInt32());
        else
            Assert.Equal(type == "Order" ? 3 : 0, json.GetProperty("status").GetInt32());
    }

    [Fact]
    [Trait("CaseId", "API-WIRE-SESSION-CREATED")]
    public async Task SessionCreationPreservesBothCapitalizedKeys()
    {
        var request = RecordingRoutes.Request("POST", "/guest/sessions", body: """{"groupReservationId":"G","guestName":"Guest One"}""");
        var response = await Invoke("POST /guest/sessions", request, _ => Production.Response("Json", 200,
            Dto("SessionCreated", new { SessionId = "J", SessionToken = RecordingRoutes.GuestToken })));
        var json = Json(response, 200);
        Assert.Equal(new[] { "SessionId", "SessionToken" }, json.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal("J", json.GetProperty("SessionId").GetString());
        Assert.Equal(RecordingRoutes.GuestToken, json.GetProperty("SessionToken").GetString());
    }

    [Theory]
    [InlineData("API-WIRE-DISH-LIST", "GET /dishes", "/dishes", true)]
    [InlineData("API-WIRE-DISH-DETAIL", "GET /dishes/{id}", "/dishes/salad", false)]
    public async Task DishFatPropertyUsesOperationSpecificCasing(string caseId, string operation, string path, bool isList)
    {
        var response = await Invoke(operation, RecordingRoutes.Request("GET", path), _ => Production.Response("Json", 200,
            isList ? Dto("DishListItem[]", new[] { Dish }) : Dto("Dish", Dish)));
        var json = Json(response, 200);
        var item = isList ? Assert.Single(json.EnumerateArray()) : json;
        Assert.Equal("4g", item.GetProperty(isList ? "Fats" : "fats").GetString());
        Assert.False(item.TryGetProperty(isList ? "fats" : "Fats", out _), caseId);
    }

    [Fact]
    [Trait("CaseId", "API-WIRE-OMITTED")]
    public async Task LocationBindsOmittedCapacityAndRatingToZero()
    {
        var request = RecordingRoutes.Request("POST", "/locations", body: """{"address":"Test Hall","description":"Test","averageOccupancy":"25%"}""");
        var response = await Invoke("POST /locations", request, call =>
        {
            Assert.IsType(Production.Type("LocationWrite"), call.BoundBody);
            var input = JsonSerializer.SerializeToElement(call.BoundBody, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Equal("Test Hall", input.GetProperty("address").GetString());
            Assert.Equal(0, input.GetProperty("totalCapacity").GetInt32());
            Assert.Equal(0m, input.GetProperty("rating").GetDecimal());
            return Production.Response("Json", 201, Dto("Location", new
            {
                id = "L", address = "Test Hall", description = "Test", totalCapacity = 0,
                averageOccupancy = "25%", imageUrl = (string?)null, rating = 0m
            }));
        });
        Assert.Equal("L", Json(response, 201).GetProperty("id").GetString());
    }

    [Fact]
    [Trait("CaseId", "API-WIRE-NULL")]
    public async Task WalkInReservationKeepsExplicitNull()
    {
        var response = await Invoke("GET /reservations/{reservationId}", RecordingRoutes.Request("GET", "/reservations/R", "C"),
            _ => Production.Response("Json", 200, Dto("Reservation", Reservation(null))));
        Assert.Equal(JsonValueKind.Null, Json(response, 200).GetProperty("customerId").ValueKind);
    }

    [Fact]
    [Trait("CaseId", "API-WIRE-JSON-STRING")]
    public async Task CancellationUsesAJsonStringScalar()
    {
        const string message = "Pre-order canceled successfully.";
        var response = await Invoke("DELETE /orders/{reservationId}", RecordingRoutes.Request("DELETE", "/orders/R", "C"),
            _ => Production.Response("Json", 200, message));
        var received = Json(response, 200);
        Assert.Equal(message, received.GetString());
        Assert.Null(ApiContractTests.ResponseInstanceErrorFromPublicDocument(
            "/orders/{reservationId}", "delete", "200", received));
    }

    private static APIGatewayProxyRequest ReportRequest(string path, string? format = null)
    {
        var request = RecordingRoutes.Request("GET", path, "C");
        request.QueryStringParameters = new Dictionary<string, string>
        {
            ["type"] = "Sales", ["locationId"] = "L", ["startDate"] = "2030-11-30", ["endDate"] = "2030-12-10"
        };
        if (format != null) request.QueryStringParameters.Add("format", format);
        return request;
    }

    [Fact]
    [Trait("CaseId", "API-WIRE-PLAIN-TEXT")]
    public async Task EmptyReportUsesBareText()
    {
        const string message = "Reports were not found";
        var response = await Invoke("GET /reports/generate", ReportRequest("/reports/generate"), _ => Production.Response("Text", 200, message));
        Assert.Equal(200, response.StatusCode);
        Assert.Equal("text/plain", MediaTypeHeaderValue.Parse(response.Headers["Content-Type"]).MediaType);
        Assert.False(response.IsBase64Encoded);
        Assert.Equal(message, response.Body);
        Assert.Null(ApiContractTests.ResponseInstanceErrorFromPublicDocument(
            "/reports/generate", "get", "200", JsonSerializer.SerializeToElement(response.Body), "text/plain"));
    }

    [Theory]
    [InlineData("API-WIRE-ERROR-OBJECT", "GET /dishes/{id}", "/dishes/absent", 404)]
    [InlineData("API-WIRE-ERROR-MESSAGE", "GET /available-tables", "/available-tables", 400)]
    [InlineData("API-WIRE-ERROR-GUEST", "GET /guest/invites/{token}", "/guest/invites/full", 400)]
    [InlineData("API-WIRE-ERROR-VALIDATION", "POST /register", "/register", 400)]
    public async Task PreservesDocumentedErrorShape(string caseId, string operation, string path, int status)
    {
        var required = new { title = "Required field", errors = new Dictionary<string, string[]> { ["email"] = ["Email is required."] } };
        const string guestMessage = "Guest limit exceeded for this reservation.";
        var request = RecordingRoutes.Request(operation.Split(' ')[0], path, body: path == "/register" ? """{"firstName":"Guest"}""" : null);
        if (path == "/available-tables")
            request.QueryStringParameters = new Dictionary<string, string> { ["startTime"] = Clock.AddMinutes(-1).UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ") };
        var response = await Invoke(operation, request, _ =>
        {
            var body = caseId switch
            {
                "API-WIRE-ERROR-OBJECT" => Dto("ErrorBody", new { error = "Dish not found." }),
                "API-WIRE-ERROR-MESSAGE" => Dto("Message", new { message = "Start time is in the past." }),
                "API-WIRE-ERROR-GUEST" => Dto("GuestError", new { message = guestMessage, errorCode = "GuestLimitExceeded" }),
                _ => Dto("ValidationError", required)
            };
            return Production.Response("Json", status, body);
        });
        var json = Json(response, status);
        switch (caseId)
        {
            case "API-WIRE-ERROR-OBJECT":
                Assert.Equal("Dish not found.", json.GetProperty("error").GetString());
                Assert.Null(ApiContractTests.ResponseInstanceErrorFromPublicDocument("/dishes/{id}", "get", "404", json));
                break;
            case "API-WIRE-ERROR-MESSAGE": Assert.Equal("Start time is in the past.", json.GetProperty("message").GetString()); break;
            case "API-WIRE-ERROR-GUEST":
                Assert.Equal(guestMessage, json.GetProperty("message").GetString());
                Assert.Equal("GuestLimitExceeded", json.GetProperty("errorCode").GetString());
                Assert.Null(ApiContractTests.ResponseInstanceErrorFromPublicDocument(
                    "/guest/invites/{token}", "get", "400", json));
                break;
            default:
                Assert.Equal("Required field", json.GetProperty("title").GetString());
                Assert.Equal("Email is required.", Assert.Single(json.GetProperty("errors").GetProperty("email").EnumerateArray()).GetString());
                Assert.Null(ApiContractTests.ResponseInstanceErrorFromPublicDocument("/register", "post", "400", json));
                break;
        }
    }

    [Theory]
    [InlineData("API-WIRE-CSV", "csv", "text/csv", "report_2030-12-01-2030-12-07.csv")]
    [InlineData("API-WIRE-PDF", "pdf", "application/pdf", "report_2030-12-01-2030-12-07.pdf")]
    [InlineData("API-WIRE-XLS", "excel", "application/vnd.ms-excel", "report_2030-12-01-2030-12-07.xls")]
    public async Task DownloadPreservesBytesEncodingAndFirstRowFilename(string caseId, string format, string mediaType, string filename)
    {
        var firstRow = new { startDate = new DateOnly(2030, 12, 1), endDate = new DateOnly(2030, 12, 7) };
        const string csv = "Location,Revenue\r\nCafé,80.00\r\n";
        byte[] bytes = format switch
        {
            "csv" => Encoding.UTF8.GetBytes(csv),
            "pdf" => "%PDF-1.4\n% fixture\n%%EOF\n"u8.ToArray(),
            // BIFF2 worksheet BOF and EOF records.
            _ => [0x09, 0x00, 0x04, 0x00, 0x02, 0x00, 0x10, 0x00, 0x0A, 0x00, 0x00, 0x00]
        };
        var response = await Invoke("GET /reports/download", ReportRequest("/reports/download", format),
            call => Production.Response("Download", call.Request.QueryStringParameters["format"], firstRow.startDate, firstRow.endDate, bytes));
        Assert.True(response.StatusCode == 200, caseId);
        Assert.Equal(mediaType, MediaTypeHeaderValue.Parse(response.Headers["Content-Type"]).MediaType);
        var disposition = ContentDispositionHeaderValue.Parse(response.Headers["Content-Disposition"]);
        Assert.Equal("attachment", disposition.DispositionType);
        Assert.Equal(filename, disposition.FileName?.Trim('"'));
        Assert.Equal(format != "csv", response.IsBase64Encoded);
        if (format == "csv") Assert.Equal(csv, response.Body);
        else Assert.Equal(bytes, Convert.FromBase64String(response.Body));
    }
}
