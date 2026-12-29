using System.Globalization;
using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using static Restaurant.Tests.InventoryFixture;

namespace Restaurant.Tests;

public class AvailabilityTests
{
    private readonly AvailabilityFixture fixture = new();
    private const string EmptyDay = "10:00 11:45 13:30 15:15 17:00 18:45 20:30";

    private static APIGatewayProxyRequest Get(string path, string? time)
    {
        var request = Request("GET", path);
        request.QueryStringParameters = new Dictionary<string, string>();
        if (time != null) request.QueryStringParameters["startTime"] =
            time.Length == 5 ? $"2030-01-10T{time}:00Z" : time;
        return request;
    }

    private static APIGatewayProxyRequest Search(string? capacity = "3", string? time = "10:00",
        bool all = false)
    {
        var request = Get("/available-tables", time);
        if (!all) request.QueryStringParameters["locationId"] = "L";
        if (capacity != null) request.QueryStringParameters["capacity"] = capacity;
        return request;
    }

    private static APIGatewayProxyRequest Slots(string? time = "10:00", string id = "T4") =>
        Get($"/tables/{Uri.EscapeDataString(id)}/available-time-slots", time);

    private async Task<JsonElement> Call(APIGatewayProxyRequest request, int status, bool direct = false)
    {
        var response = await fixture.Invoke(request, direct);
        Assert.True(status == response.StatusCode,
            $"Expected {status}, received {response.StatusCode} with {response.Body}.");
        Assert.False(response.IsBase64Encoded);
        if (!direct) Assert.Equal("*", response.Headers["Access-Control-Allow-Origin"]);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        return JsonSerializer.Deserialize<JsonElement>(response.Body);
    }

    private static void Fields(JsonElement item, params string[] expected) =>
        Assert.Equal(expected.Order(), item.EnumerateObject().Select(p => p.Name).Order());

    private static string Required(JsonElement value)
    {
        Assert.Equal(JsonValueKind.String, value.ValueKind);
        var text = value.GetString();
        Assert.False(string.IsNullOrWhiteSpace(text));
        return text;
    }

    private async Task TablesReturned(APIGatewayProxyRequest request, string[] ids,
        params string[] occupied)
    {
        var body = await Call(request, 200);
        var tables = body.EnumerateArray().OrderBy(t => Required(t.GetProperty("id"))).ToArray();
        Assert.Equal(ids.Length, tables.Length);
        foreach (var (id, table) in ids.Order().Zip(tables))
        {
            Fields(table, "id", "locationId", "capacity", "tableNumber");
            Assert.Equal(id, Required(table.GetProperty("id")));
            var (location, capacity, number) = id switch
            {
                "T1" => ("L", 2, 1),
                "T4" => ("L", 4, 4),
                "T5" => ("L", 4, 5),
                "TM" => ("M", 4, 1),
                _ => throw new ArgumentException(id)
            };
            Assert.Equal(location, Required(table.GetProperty("locationId")));
            Assert.Equal(capacity, table.GetProperty("capacity").GetInt32());
            Assert.Equal(number, table.GetProperty("tableNumber").GetInt32());
        }

        // A start with less than 90 minutes remaining can be rejected without storage.
        if (fixture.HasReads || request.QueryStringParameters["startTime"] != "2030-01-10T20:31:00Z")
            fixture.AssertSearch(!request.QueryStringParameters.ContainsKey("locationId"), [.. ids, .. occupied]);
    }

    private static DateTimeOffset Instant(JsonElement field)
    {
        var text = Required(field);
        Assert.Matches(@"T\d\d:\d\d.*(Z|[+-]\d\d:\d\d)$", text);
        return field.GetDateTimeOffset();
    }

    private async Task SlotsReturned(string? time, string starts, string id = "T4")
    {
        var body = await Call(Slots(time, id), 200);
        var actual = body.EnumerateArray().ToArray();
        var expected = starts.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(expected.Length, actual.Length);
        foreach (var (timeOfDay, slot) in expected.Zip(actual))
        {
            Fields(slot, "start", "end");
            var start = DateTimeOffset.Parse($"2030-01-10T{timeOfDay}:00Z", CultureInfo.InvariantCulture);
            Assert.Equal(start, Instant(slot.GetProperty("start")));
            Assert.Equal(start.AddMinutes(90), Instant(slot.GetProperty("end")));
        }
        if (fixture.HasReads || expected.Length > 0) fixture.AssertSlots(id);
    }

    private async Task Past(APIGatewayProxyRequest request)
    {
        var body = await Call(request, 400);
        Fields(body, "message");
        Required(body.GetProperty("message"));
    }

    private async Task InvalidSlot(APIGatewayProxyRequest request, bool direct = false)
    {
        var body = await Call(request, 400, direct);
        if (body.TryGetProperty("errors", out var errors))
        {
            Required(body.GetProperty("title"));
            Assert.NotEmpty(errors.EnumerateObject());
            Assert.All(errors.EnumerateObject(), field =>
            {
                Assert.NotEmpty(field.Value.EnumerateArray());
                Assert.All(field.Value.EnumerateArray(), detail => Required(detail));
            });
            return;
        }
        var message = Assert.Single(body.EnumerateObject());
        Assert.Contains(message.Name, new[] { "error", "message" });
        Required(message.Value);
    }

    private async Task ProviderFailure(APIGatewayProxyRequest request)
    {
        var body = await Call(request, 500);
        Fields(body, "error");
        Assert.Equal("Internal server error", Required(body.GetProperty("error")));
        fixture.AssertFault();
    }

    [Fact(DisplayName = "BOOK-M4A-SEARCH")]
    public Task MinimumCapacityAtLocation() => TablesReturned(Search(), ["T4", "T5"]);

    [Fact(DisplayName = "BOOK-M4A-ALL")]
    public Task InclusiveMinimumAcrossLocations() =>
        TablesReturned(Search(capacity: "4", all: true), ["T4", "T5", "TM"]);

    [Fact(DisplayName = "BOOK-M4A-CAP-OMITTED")]
    public Task MissingCapacityDefaultsToZero() =>
        TablesReturned(Search(capacity: null), ["T1", "T4", "T5"]);

    [Fact(DisplayName = "BOOK-M4A-CAP-INVALID")]
    public Task InvalidCapacityDefaultsToZero() =>
        TablesReturned(Search(capacity: "abc"), ["T1", "T4", "T5"]);

    [Fact(DisplayName = "BOOK-M4A-NONE")]
    public Task NoLargeEnoughTable() => TablesReturned(Search(capacity: "5"), []);

    [Fact(DisplayName = "BOOK-M4A-PAST")]
    public Task OneSecondBeforeNow() => Past(Search(time: "2030-01-07T09:59:59Z"));

    [Fact(DisplayName = "BOOK-M4A-START-OMITTED")]
    public Task MissingStartDefaultsToPast() => Past(Search(time: null));

    [Fact(DisplayName = "BOOK-M4A-START-INVALID")]
    public Task InvalidStartDefaultsToPast() => Past(Search(time: "abc"));

    [Fact(DisplayName = "BOOK-M4A-GAP90")]
    public Task ExactGapUntilClosing() => TablesReturned(Search(time: "20:30"), ["T4", "T5"]);

    [Fact(DisplayName = "BOOK-M4A-GAP89")]
    public Task OneMinuteShort() => TablesReturned(Search(time: "20:31"), []);

    [Fact(DisplayName = "BOOK-M4A-GAP-BEFORE")]
    public Task OnlyGapBeforeFirstBookingQualifies()
    {
        fixture.Book("T4", 20, 30, 0);
        fixture.Book("T5", 20, 29, 0);
        return TablesReturned(Search(time: "19:00"), ["T4"], "T5");
    }

    [Fact(DisplayName = "BOOK-M4A-GAP-BETWEEN")]
    public Task OnlyGapBetweenBookingsQualifies()
    {
        fixture.Book("T4", 17, 30, 0);
        fixture.Book("T5", 17, 30, 0);
        fixture.Book("T4", 20, 30, 0);
        fixture.Book("T5", 20, 29, 0);
        return TablesReturned(Search(time: "17:30"), ["T4"], "T5");
    }

    [Fact(DisplayName = "BOOK-M4A-LATER")]
    public Task LaterContinuousGapCountsButSplitGapsDoNot()
    {
        fixture.Book("T4", 18, 30, 0);
        fixture.Book("T5", 19, 45, 0);
        return TablesReturned(Search(time: "18:30"), ["T4"], "T5");
    }

    [Fact(DisplayName = "BOOK-M4A-NONRESERVED")]
    public Task OnlyReservedBlocksSearch()
    {
        fixture.Book("T1", 20, 30, 0);
        fixture.Book("T4", 20, 30, 1);
        fixture.Book("T5", 20, 30, 2);
        fixture.Book("TM", 20, 30, 3);
        return TablesReturned(Search(capacity: "2", time: "20:30", all: true), ["T4", "T5", "TM"], "T1");
    }

    [Fact(DisplayName = "BOOK-M4A-FAILURE")]
    public Task TableQueryFailureIsGeneric()
    {
        fixture.FailTableQuery();
        return ProviderFailure(Search());
    }

    [Fact(DisplayName = "BOOK-M4A-SLOT-EMPTY")]
    public Task SevenSlotsEndAtClosing() => SlotsReturned("10:00", EmptyDay);

    [Fact(DisplayName = "BOOK-M4A-SLOT-EXACT")]
    public Task KeepExactBoundary() => SlotsReturned("11:30", "11:30 13:15 15:00 16:45 18:30 20:15");

    [Fact(DisplayName = "BOOK-M4A-SLOT-ROUND")]
    public Task RoundUpFromOpening() => SlotsReturned("11:31", "13:00 14:45 16:30 18:15 20:00");

    [Fact(DisplayName = "BOOK-M4A-SLOT-EARLY")]
    public Task KeepEarlyStart() => SlotsReturned("09:00", "09:00 10:45 12:30 14:15 16:00 17:45 19:30");

    [Fact(DisplayName = "BOOK-M4A-SLOT-LATE")]
    public Task NoSlotPastClosing() => SlotsReturned("20:31", "");

    [Fact(DisplayName = "BOOK-M4A-SLOT-OVERLAP")]
    public Task ResumeFifteenMinutesAfterBooking()
    {
        fixture.Book("T4", 12, 0, 0);
        return SlotsReturned("10:00", "10:00 13:45 15:30 17:15 19:00");
    }

    [Fact(DisplayName = "BOOK-M4A-SLOT-CANCELLED")]
    public Task CancelledStillBlocksSlot()
    {
        fixture.Book("T4", 17, 0, 1);
        return SlotsReturned("10:00", "10:00 11:45 13:30 15:15 18:45 20:30");
    }

    [Fact(DisplayName = "BOOK-M4A-SLOT-UNKNOWN")]
    public Task UnboundTableUsesItsOwnReservations() => SlotsReturned("10:00", EmptyDay, "unbound");

    [Fact(DisplayName = "BOOK-M4A-SLOT-ID")]
    public Task DirectCallRequiresTableId() =>
        InvalidSlot(Get("/tables/{id}/available-time-slots", "10:00"), direct: true);

    [Fact(DisplayName = "BOOK-M4A-SLOT-REQUIRED")]
    public Task SlotStartIsRequired() => InvalidSlot(Slots(time: null));

    [Fact(DisplayName = "BOOK-M4A-SLOT-INVALID")]
    public Task SlotStartMustParse() => InvalidSlot(Slots(time: "abc"));

    [Fact(DisplayName = "BOOK-M4A-SLOT-FAILURE")]
    public Task ReservationQueryFailureIsGeneric()
    {
        fixture.FailReservationQuery();
        return ProviderFailure(Slots());
    }
}
