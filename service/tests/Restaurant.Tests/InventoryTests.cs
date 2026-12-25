using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using static Restaurant.Tests.InventoryFixture;

namespace Restaurant.Tests;

public class InventoryTests
{
    private const string Garden = "Test Garden", Hall = "Test Hall", Annex = "Test Annex";

    private static object GardenBody(string occupancy = "65") => new
    {
        address = Garden, description = Garden, totalCapacity = 8, rating = 4, averageOccupancy = occupancy
    };

    private static object EditTable(int number = 7, int capacity = 6) => new { tableNumber = number, capacity };

    private static void EqualJson(object expected, JsonElement actual)
    {
        var wanted = JsonSerializer.SerializeToElement(expected);
        Assert.True(JsonElement.DeepEquals(wanted, actual), $"Expected {wanted}, received {actual}.");
    }

    private static string Required(JsonElement element)
    {
        Assert.Equal(JsonValueKind.String, element.ValueKind);
        var value = element.GetString();
        Assert.False(string.IsNullOrWhiteSpace(value));
        return value;
    }

    private static JsonElement Json(APIGatewayProxyResponse response, int status, bool direct = false)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.False(response.IsBase64Encoded);
        if (!direct) Assert.Equal("*", response.Headers["Access-Control-Allow-Origin"]);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        return JsonSerializer.Deserialize<JsonElement>(response.Body);
    }

    private static async Task Reject(InventoryFixture fixture, APIGatewayProxyRequest request, int status = 400,
        string? direct = null)
    {
        var response = await fixture.Invoke(request, direct);
        var body = Json(response, status, direct != null);
        fixture.Effects(false);
        if (status == 500)
        {
            EqualJson(new { error = "Internal server error" }, body);
            return;
        }

        Assert.DoesNotContain("fixture ", response.Body);
        if (status == 400 && body.TryGetProperty("errors", out var errors))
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
        var error = Assert.Single(body.EnumerateObject());
        Assert.Contains(error.Name, new[] { "error", "message" });
        Required(error.Value);
    }

    private static async Task<JsonElement> Read(InventoryFixture fixture, string path, string? actor = null)
    {
        var body = Json(await fixture.Invoke(Request("GET", path, actor)), 200);
        fixture.Effects(false);
        return body;
    }

    private static async Task Delete(InventoryFixture fixture, APIGatewayProxyRequest request, params string[] keys)
    {
        var body = Json(await fixture.Invoke(request), 200);
        EqualJson(new { message = Required(body.GetProperty("message")) }, body);
        fixture.Effects(false, keys.Select(key => "delete " + key).ToArray());
    }

    private static object Location(string id, string address, string description, int totalCapacity,
        string averageOccupancy, decimal rating, string? imageUrl) =>
        new { id, address, description, totalCapacity, averageOccupancy, rating, imageUrl };

    private static object Table(string id, string locationId, int capacity, int tableNumber) =>
        new { id, locationId, capacity, tableNumber };

    private static void SavedLocation(InventoryFixture fixture, JsonElement body, string id, string address,
        string description, int capacity, string occupancy, int rating, bool image = false)
    {
        fixture.Effects(image, $"save {Locations}/{id}");
        var row = fixture.Row(Locations, id);
        var url = image ? Required(body.GetProperty("imageUrl")) : id == "L" ? HallUrl : null;
        if (image) fixture.Image(url!);
        EqualJson(Location(id, address, description, capacity, occupancy, rating, url), body);

        Assert.Equal(id, Text(row["id"]));
        Assert.Equal(address, Text(row["address"]));
        Assert.Equal(description, Text(row["description"]));
        Assert.Equal(capacity, Number(row["totalCapacity"]));
        Assert.Equal(occupancy, Text(row["averageOccupancy"]));
        Assert.Equal(rating, Number(row["rating"]));
        Assert.Equal(id == "L" ? Specialties : [], row["specialtyDishIds"].L.Select(Text));
        if (url != null) Assert.Equal(url, Text(row["imageUrl"]));
        else if (row.TryGetValue("imageUrl", out var absent)) Assert.True(absent.NULL);
        Assert.Equal(row.ContainsKey("imageUrl") ? 8 : 7, row.Count);
    }

    private static void SavedTable(InventoryFixture fixture, JsonElement body, string id, string location,
        int capacity, int number)
    {
        EqualJson(Table(id, location, capacity, number), body);
        fixture.Effects(false, $"save {Tables}/{id}");
        var row = fixture.Row(Tables, id);
        Assert.Equal(4, row.Count);
        Assert.Equal(id, Text(row["id"]));
        Assert.Equal(location, Text(row["locationId"]));
        Assert.Equal(capacity, Number(row["capacity"]));
        Assert.Equal(number, Number(row["tableNumber"]));
    }

    private static async Task<string> CreateGarden(InventoryFixture fixture)
    {
        var body = Json(await fixture.Invoke(Request("POST", "/locations", body: GardenBody())), 201);
        var id = Required(body.GetProperty("id"));
        Assert.DoesNotContain(id, new[] { "L", "M" });
        SavedLocation(fixture, body, id, Garden, Garden, 8, "65%", 4);
        return id;
    }

    private static async Task<string> CreateGardenTable(InventoryFixture fixture, string locationId)
    {
        var request = Request("POST", "/tables", body: new { locationId, capacity = 4, tableNumber = 7 });
        var body = Json(await fixture.Invoke(request), 201);
        var id = Required(body.GetProperty("id"));
        Assert.DoesNotContain(id, new[] { "T1", "T4", "T5", "TM" });
        SavedTable(fixture, body, id, locationId, 4, 7);
        return id;
    }

    [Fact, Trait("CaseId", "API-M3C-LOC-CREATE")]
    public async Task AnonymousLocationCreationPersistsInput() => await CreateGarden(new InventoryFixture());

    [Fact]
    [Trait("CaseId", "API-M3C-TABLE-CREATE")]
    [Trait("CaseId", "API-M3C-DETAIL-GARDEN")]
    [Trait("CaseId", "API-M3C-TABLES-GARDEN")]
    [Trait("CaseId", "API-M3C-UPDATE-GARDEN")]
    [Trait("CaseId", "API-M3C-TABLES-AFTER")]
    [Trait("CaseId", "API-M3C-REMOVE-BOTH")]
    [Trait("CaseId", "API-M3C-DELETE-FREE")]
    [Trait("CaseId", "API-M3C-REMOVE-FREE")]
    [Trait("CaseId", "API-M3C-DETAIL-ABSENT")]
    public async Task ProvisionGardenUsingGeneratedIdsAndFreshClaims()
    {
        var fixture = new InventoryFixture();
        var garden = await CreateGarden(fixture);
        var id = await CreateGardenTable(fixture, garden);
        var detail = "/locations/" + Uri.EscapeDataString(garden);
        var list = detail + "/tables/all";
        var table = "/tables/" + Uri.EscapeDataString(id);
        EqualJson(Location(garden, Garden, Garden, 1, "65%", 0, null), await Read(fixture, detail));
        Assert.Equal(8, Number(fixture.Row(Locations, garden)["totalCapacity"]));
        Assert.Equal(4, Number(fixture.Row(Locations, garden)["rating"]));

        fixture.Assign("P", garden);
        EqualJson(new[] { Table(id, garden, 4, 7) }, await Read(fixture, list, "P"));
        var result = Json(await fixture.Invoke(Request("PUT", table, "P", EditTable())), 200);
        SavedTable(fixture, result, id, garden, 6, 7);
        EqualJson(new[] { Table(id, garden, 6, 7) }, await Read(fixture, list, "P"));

        await Reject(fixture, Request("DELETE", detail, "C"));
        await Delete(fixture, Request("DELETE", table, "P"), $"{Tables}/{id}");
        fixture.Unassign("P");
        await Delete(fixture, Request("DELETE", detail, "C"), $"{Locations}/{garden}");
        await Reject(fixture, Request("GET", detail), 404);
    }

    [Fact, Trait("CaseId", "API-M3C-LOC-DEFAULT")]
    public async Task CreationDefaultsBothNumbers()
    {
        var fixture = new InventoryFixture();
        var input = new { address = Garden, description = Garden, averageOccupancy = "0" };
        var body = Json(await fixture.Invoke(Request("POST", "/locations", body: input)), 201);
        SavedLocation(fixture, body, Required(body.GetProperty("id")), Garden, Garden, 0, "0%", 0);
    }

    [Fact, Trait("CaseId", "API-M3C-LOC-IMAGE")]
    public async Task CreationStoresGreenPngAndPublicUrl()
    {
        var fixture = new InventoryFixture();
        var input = new { address = Garden, description = Garden, averageOccupancy = "100%", imageBase64 = Png };
        var body = Json(await fixture.Invoke(Request("POST", "/locations", body: input)), 201);
        SavedLocation(fixture, body, Required(body.GetProperty("id")), Garden, Garden, 0, "100%", 0, image: true);
    }

    [Fact, Trait("CaseId", "API-M3C-LOC-BODY")]
    public Task CreationNeedsBody() => Reject(new InventoryFixture(), Request("POST", "/locations"));

    private static readonly object[] IncompleteLocations =
    [
        new { description = Garden, averageOccupancy = "45" },
        new { address = Garden, averageOccupancy = "45" },
        new { address = Garden, description = Garden }
    ];

    [Fact, Trait("CaseId", "API-M3C-LOC-REQUIRED")]
    public async Task CreationRequiresThreeFields()
    {
        foreach (var input in IncompleteLocations)
            await Reject(new InventoryFixture(), Request("POST", "/locations", body: input));
    }

    [Theory, InlineData("-1"), InlineData("101%"), InlineData("High"), InlineData("6.5%")]
    [Trait("CaseId", "API-M3C-LOC-LOW")]
    [Trait("CaseId", "API-M3C-LOC-HIGH")]
    [Trait("CaseId", "API-M3C-LOC-FORMAT")]
    public Task CreationRejectsInvalidOccupancy(string occupancy) =>
        Reject(new InventoryFixture(), Request("POST", "/locations", body: GardenBody(occupancy)));

    private static void Catalog(JsonElement response, string occupancy, decimal rating)
    {
        var locations = response.EnumerateArray().ToDictionary(item => Required(item.GetProperty("id")));
        Assert.Equal(2, locations.Count);
        EqualJson(Location("L", Hall, Hall, 3, occupancy, rating, HallUrl), locations["L"]);
        EqualJson(Location("M", Annex, Annex, 1, "0%", 0, AnnexUrl), locations["M"]);
    }

    [Fact, Trait("CaseId", "API-M3C-LIST-SEED")]
    public async Task CatalogReturnsTableCountsAndZeroRatings() =>
        Catalog(await Read(new InventoryFixture(), "/locations"), "0%", 0);

    [Theory]
    [Trait("CaseId", "API-M3C-LIST-RATINGS")]
    [Trait("CaseId", "API-M3C-DETAIL-OCCUPANCY")]
    [InlineData("about 42%", "42%")]
    [InlineData("150", "100%")]
    [InlineData("hIgH", "75%")]
    [InlineData("mEdIuM", "50%")]
    [InlineData("lOW", "25%")]
    [InlineData("unknown", "0%")]
    public async Task ListAndDetailNormalizeLegacyOccupancyAndAggregateBothFeedbackTypes(string stored, string expected)
    {
        var fixture = new InventoryFixture();
        fixture.SeedHall(stored);
        fixture.AddRatings();
        Catalog(await Read(fixture, "/locations"), expected, 3.67m);
        EqualJson(Location("L", Hall, Hall, 3, expected, 3.67m, HallUrl), await Read(fixture, "/locations/L"));
        Assert.Equal(stored, Text(fixture.Row(Locations, "L")["averageOccupancy"]));
    }

    [Fact, Trait("CaseId", "API-M3C-DETAIL-SEED")]
    public async Task DetailCountsAllTablesAndRoundsMean()
    {
        var fixture = new InventoryFixture();
        fixture.AddRatings();
        EqualJson(Location("L", Hall, Hall, 3, "0%", 3.67m, HallUrl), await Read(fixture, "/locations/L"));
    }

    [Fact, Trait("CaseId", "API-M3C-LIST-SERIALIZE")]
    public async Task SerializationFailureReturnsBadRequest()
    {
        var fixture = new InventoryFixture(serializationFault: true);
        await Reject(fixture, Request("GET", "/locations"));
        Assert.True(fixture.FaultReached);
    }

    [Fact, Trait("CaseId", "API-M3C-LIST-DB")]
    public async Task DatabaseFailureReturnsServiceUnavailable()
    {
        var fixture = new InventoryFixture { DatabaseFault = true };
        await Reject(fixture, Request("GET", "/locations"), 503);
        Assert.True(fixture.FaultReached);
    }

    [Fact, Trait("CaseId", "API-M3C-DETAIL-ID")]
    public Task DetailNeedsId() => Reject(new InventoryFixture(), Request("GET", "/locations/{id}"),
        direct: "HandleLocationReadAsync");

    [Fact, Trait("CaseId", "API-M3C-EDIT-SAVE")]
    public async Task CustomerEditPreservesRatingAndSpecialties()
    {
        var fixture = new InventoryFixture();
        fixture.SeedHall(rating: 4);
        var input = new { address = "A", description = "B", totalCapacity = 12, averageOccupancy = "25%", rating = 1 };
        var body = Json(await fixture.Invoke(Request("PUT", "/locations/L", "C", input)), 200);
        SavedLocation(fixture, body, "L", "A", "B", 12, "25%", 4);
    }

    [Fact, Trait("CaseId", "API-M3C-EDIT-DEFAULT")]
    public async Task WaiterAtOtherLocationCanEditWithoutOptionalNumbers()
    {
        var fixture = new InventoryFixture();
        fixture.SeedHall(rating: 4);
        var input = new { address = Garden, description = Hall, averageOccupancy = "50" };
        var body = Json(await fixture.Invoke(Request("PUT", "/locations/L", "V", input)), 200);
        SavedLocation(fixture, body, "L", Garden, Hall, 0, "50%", 4);
    }

    [Fact, Trait("CaseId", "API-M3C-EDIT-IMAGE")]
    public async Task AdminEditStoresPublicImage()
    {
        var fixture = new InventoryFixture();
        fixture.SeedHall(rating: 4);
        var input = new { address = Hall, description = Hall, averageOccupancy = "60", imageBase64 = Png };
        var body = Json(await fixture.Invoke(Request("PUT", "/locations/L", "A", input)), 200);
        SavedLocation(fixture, body, "L", Hall, Hall, 0, "60%", 4, image: true);
    }

    [Fact, Trait("CaseId", "API-M3C-EDIT-INVALID")]
    public async Task EditNeedsBodyAndAllRequiredFields()
    {
        await Reject(new InventoryFixture(), Request("PUT", "/locations/L", "C"));
        foreach (var input in IncompleteLocations)
            await Reject(new InventoryFixture(), Request("PUT", "/locations/L", "C", input));
    }

    [Fact, Trait("CaseId", "API-M3C-EDIT-OCCUPANCY")]
    public Task EditRejectsInvalidOccupancy() =>
        Reject(new InventoryFixture(), Request("PUT", "/locations/L", "C", GardenBody("101")));

    [Fact, Trait("CaseId", "API-M3C-EDIT-ABSENT")]
    public Task EditNeedsExistingLocation() =>
        Reject(new InventoryFixture(), Request("PUT", "/locations/missing", "C", GardenBody()));

    [Fact, Trait("CaseId", "API-M3C-REMOVE-ABSENT")]
    public Task RemoveNeedsExistingLocation() =>
        Reject(new InventoryFixture(), Request("DELETE", "/locations/missing", "C"));

    [Fact, Trait("CaseId", "API-M3C-REMOVE-TABLE")]
    public async Task TableAloneBlocksRemovalWhenForceIsFalse()
    {
        var fixture = new InventoryFixture();
        var garden = await CreateGarden(fixture);
        await CreateGardenTable(fixture, garden);
        await Reject(fixture, Request("DELETE", "/locations/" + Uri.EscapeDataString(garden), "C", force: "false"));
    }

    [Fact, Trait("CaseId", "API-M3C-REMOVE-WAITER")]
    public async Task AssignmentAloneBlocksRemovalByDefault()
    {
        var fixture = new InventoryFixture();
        var garden = await CreateGarden(fixture);
        fixture.Assign("P", garden);
        await Reject(fixture, Request("DELETE", "/locations/" + Uri.EscapeDataString(garden), "C"));
    }

    [Fact, Trait("CaseId", "API-M3C-REMOVE-FORCE")]
    public async Task ForcedLocationRemovalDeletesOnlyItsOwnTablesAndAssignments()
    {
        var fixture = new InventoryFixture();
        await Delete(fixture, Request("DELETE", "/locations/L", "C", force: "true"),
            $"{Locations}/L", $"{Tables}/T1", $"{Tables}/T4", $"{Tables}/T5", $"{Waiters}/W");
        Assert.Equal(Annex, Text(fixture.Row(Locations, "M")["address"]));
        Assert.Equal("M", Text(fixture.Row(Tables, "TM")["locationId"]));
        Assert.Equal("M", Text(fixture.Row(Waiters, "V")["locationId"]));
    }

    [Theory, InlineData(null), InlineData("{")]
    [Trait("CaseId", "API-M3C-TABLE-BODY")]
    public Task TableCreationRequiresBody(string? body) => InvalidTable(body);

    [Fact, Trait("CaseId", "API-M3C-TABLE-LOCATION")]
    public Task TableCreationRequiresLocation() => InvalidTable(new { locationId = " ", capacity = 2, tableNumber = 7 });

    [Theory, InlineData(0), InlineData(-1)]
    [Trait("CaseId", "API-M3C-TABLE-CAPACITY")]
    public Task TableCreationRequiresPositiveCapacity(int capacity) =>
        InvalidTable(new { locationId = "L", capacity, tableNumber = 7 });

    [Theory, InlineData(0), InlineData(-1)]
    [Trait("CaseId", "API-M3C-TABLE-NUMBER")]
    public Task TableCreationRequiresPositiveNumber(int number) =>
        InvalidTable(new { locationId = "L", capacity = 4, tableNumber = number });

    private static async Task InvalidTable(object? input)
    {
        var fixture = new InventoryFixture();
        var response = await fixture.Invoke(Request("POST", "/tables", body: input));
        Assert.Equal(400, response.StatusCode);
        Assert.Equal("*", response.Headers["Access-Control-Allow-Origin"]);
        Assert.Equal("text/plain", response.Headers["Content-Type"]);
        Assert.False(response.IsBase64Encoded);
        Assert.False(string.IsNullOrWhiteSpace(response.Body));
        Assert.DoesNotMatch("^[\"{\\[]", response.Body.Trim());
        fixture.Effects(false);
    }

    [Fact, Trait("CaseId", "API-M3C-TABLES-OTHER")]
    public async Task WaiterCanListAllTablesAtAnotherLocation()
    {
        var body = await Read(new InventoryFixture(), "/locations/L/tables/all", "V");
        var tables = body.EnumerateArray().ToDictionary(item => Required(item.GetProperty("id")));
        Assert.Equal(3, tables.Count);
        EqualJson(Table("T1", "L", 2, 1), tables["T1"]);
        EqualJson(Table("T4", "L", 4, 4), tables["T4"]);
        EqualJson(Table("T5", "L", 4, 5), tables["T5"]);
    }

    [Fact, Trait("CaseId", "API-M3C-TABLES-ID")]
    public Task TableListingNeedsLocationId() =>
        Reject(new InventoryFixture(), Request("GET", "/locations/{locationId}/tables/all", "W"),
            direct: "HandleTableListAsync");

    [Fact, Trait("CaseId", "API-M3C-UPDATE-ID")]
    public Task TableEditNeedsId() =>
        Reject(new InventoryFixture(), Request("PUT", "/tables/{id}", "W", EditTable()), direct: "HandleTableUpdateAsync");

    [Theory, InlineData("C"), InlineData("A")]
    [Trait("CaseId", "API-M3C-TABLES-ROLE")]
    [Trait("CaseId", "API-M3C-UPDATE-ROLE")]
    [Trait("CaseId", "API-M3C-DELETE-ROLE")]
    public async Task OnlyWaitersCanManageTables(string account)
    {
        var fixture = new InventoryFixture();
        await Reject(fixture, Request("GET", "/locations/L/tables/all", account), 403);
        await Reject(fixture, Request("PUT", "/tables/T4", account, EditTable()), 403);
        await Reject(fixture, Request("DELETE", "/tables/T4", account), 403);
    }

    [Fact, Trait("CaseId", "API-M3C-UPDATE-OTHER")]
    public async Task WaiterCanEditTableAtAnotherLocation()
    {
        var fixture = new InventoryFixture();
        var body = Json(await fixture.Invoke(Request("PUT", "/tables/T4", "V", EditTable(8, 5))), 200);
        SavedTable(fixture, body, "T4", "L", 5, 8);
    }

    [Theory, InlineData(null), InlineData("")]
    [Trait("CaseId", "API-M3C-UPDATE-BODY")]
    public Task TableEditNeedsBody(string? body) =>
        Reject(new InventoryFixture(), Request("PUT", "/tables/T4", "W", body));

    [Fact, Trait("CaseId", "API-M3C-UPDATE-ABSENT")]
    public Task TableEditNeedsExistingTable() =>
        Reject(new InventoryFixture(), Request("PUT", "/tables/missing", "W", EditTable()));

    [Fact, Trait("CaseId", "API-M3C-UPDATE-JSON")]
    public async Task MalformedTableEditMakesNoChange()
    {
        var fixture = new InventoryFixture();
        var result = await fixture.Invoke(Request("PUT", "/tables/T4", "W", "{"));
        Assert.Contains(result.StatusCode, new[] { 400, 500 });
        var body = Json(result, result.StatusCode);
        if (result.StatusCode == 500) EqualJson(new { error = "Internal server error" }, body);
        fixture.Effects(false);
    }

    [Fact, Trait("CaseId", "API-M3C-DELETE-OTHER")]
    public Task WaiterCanRemoveUnusedTableAtAnotherLocation() =>
        Delete(new InventoryFixture(), Request("DELETE", "/tables/T4", "V"), $"{Tables}/T4");

    [Fact, Trait("CaseId", "API-M3C-DELETE-ABSENT")]
    public Task RemovalNeedsExistingTable() =>
        Reject(new InventoryFixture(), Request("DELETE", "/tables/missing", "W"));

    [Fact, Trait("CaseId", "API-M3C-DELETE-UPCOMING")]
    public async Task UpcomingReservedBookingOnLaterPageBlocksRemoval()
    {
        var fixture = new InventoryFixture();
        fixture.AddBooking("R", 0);
        await Reject(fixture, Request("DELETE", "/tables/T4", "W"));
        Assert.Equal(0, Number(fixture.Row(Reservations, "R")["status"]));
    }

    [Fact, Trait("CaseId", "API-M3C-DELETE-INACTIVE")]
    public async Task RemovalRetainsCancelledAndCompletedReservations()
    {
        var fixture = new InventoryFixture();
        fixture.AddBooking("Cancelled", 1);
        fixture.AddBooking("Completed", 3, past: true);
        await Delete(fixture, Request("DELETE", "/tables/T4", "W"), $"{Tables}/T4");
        Assert.Equal(1, Number(fixture.Row(Reservations, "Cancelled")["status"]));
        Assert.Equal(3, Number(fixture.Row(Reservations, "Completed")["status"]));
    }
}
