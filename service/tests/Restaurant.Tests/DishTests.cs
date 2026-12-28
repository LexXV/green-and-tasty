using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using APIHandler.Storage;
using static Restaurant.Tests.DishFixture;
using static Restaurant.Tests.InventoryFixture;

namespace Restaurant.Tests;

public class DishTests
{
    private readonly DishFixture fixture = new();
    private const string GardenMenu = "/locations/G/dishes";

    private static Dictionary<string, object> Write(params string[] locations) => new()
    {
        ["name"] = "Spring Salad", ["description"] = "Spring Salad", ["weight"] = "100 g",
        ["calories"] = "100", ["proteins"] = "0", ["fats"] = "0", ["carbohydrates"] = "0",
        ["vitamins"] = "0", ["locationIds"] = locations, ["price"] = 12, ["dishType"] = "Appetizer",
        ["state"] = "Available"
    };

    private static string Required(JsonElement value)
    {
        Assert.Equal(JsonValueKind.String, value.ValueKind);
        var text = value.GetString();
        Assert.False(string.IsNullOrWhiteSpace(text));
        return text;
    }

    private static void Dish(JsonElement body, DishEntity expected, bool list = false)
    {
        var fields = new Dictionary<string, object?>
        {
            ["id"] = expected.Id, ["name"] = expected.Name, ["description"] = expected.Description,
            ["dishType"] = (int)expected.DishType switch
            {
                0 => "Appetizer", 1 => "Main course", 2 => "Dessert", _ => "Unknown"
            },
            ["price"] = expected.Price, ["weight"] = expected.Weight, ["calories"] = expected.Calories,
            ["proteins"] = expected.Proteins, [list ? "Fats" : "fats"] = expected.Fats,
            ["carbohydrates"] = expected.Carbohydrates, ["vitamins"] = expected.Vitamins,
            ["imageUrl"] = expected.ImageUrl,
            ["state"] = (int)expected.State switch
            {
                0 => "On stop", 1 => "Available", 2 => "Out of stock", _ => "Unknown"
            }
        };
        var wanted = JsonSerializer.SerializeToElement(fields);
        Assert.True(JsonElement.DeepEquals(wanted, body), $"Expected {wanted}, received {body}.");
    }

    private async Task<JsonElement> Call(APIGatewayProxyRequest request, int status, string? direct = null)
    {
        var response = await fixture.Invoke(request, direct);
        Assert.Equal(status, response.StatusCode);
        Assert.False(response.IsBase64Encoded);
        if (direct == null) Assert.Equal("*", response.Headers["Access-Control-Allow-Origin"]);
        Assert.Equal("application/json", response.Headers["Content-Type"]);
        var body = JsonSerializer.Deserialize<JsonElement>(response.Body);
        if (status == 200 && request.HttpMethod == "DELETE")
        {
            var message = Assert.Single(body.EnumerateObject());
            Assert.Equal("message", message.Name);
            Required(message.Value);
        }
        if (status >= 400)
        {
            if (status == 400 && body.TryGetProperty("errors", out var errors))
            {
                Required(body.GetProperty("title"));
                Assert.NotEmpty(errors.EnumerateObject());
                Assert.All(errors.EnumerateObject(), field =>
                {
                    Assert.NotEmpty(field.Value.EnumerateArray());
                    Assert.All(field.Value.EnumerateArray(), detail => Required(detail));
                });
            }
            else
            {
                var error = Assert.Single(body.EnumerateObject());
                Assert.Contains(error.Name, new[] { "error", "message" });
                Required(error.Value);
            }
        }
        return body;
    }

    private async Task Reject(APIGatewayProxyRequest request, int status = 400, string? direct = null)
    {
        await Call(request, status, direct);
        fixture.Effects();
    }

    private async Task<JsonElement> Read(string path, params (string Name, string Value)[] query)
    {
        var request = Request("GET", path);
        if (query.Length > 0) request.QueryStringParameters = query.ToDictionary(p => p.Name, p => p.Value);
        var body = await Call(request, 200);
        fixture.Effects();
        return body;
    }

    private static void Items(JsonElement body, params DishEntity[] expected) =>
        Assert.Equal(expected.Select(d => d.Id), Rows(body, expected));

    private static string[] Rows(JsonElement body, params DishEntity[] expected)
    {
        var rows = body.EnumerateArray().ToArray();
        var ids = rows.Select(row => Required(row.GetProperty("id"))).ToArray();
        Assert.Equal(expected.Select(d => d.Id).Order(), ids.Order());
        foreach (var (row, id) in rows.Zip(ids)) Dish(row, expected.Single(d => d.Id == id), list: true);
        return ids;
    }

    private async Task<DishEntity> CreateGardenDish()
    {
        var input = Write("G");
        input["imageBase64"] = Png;
        var body = await Call(Request("POST", "/dishes", body: input), 201);
        var id = Required(body.GetProperty("id"));
        Assert.Equal(fixture.GeneratedId, id);
        var url = Required(body.GetProperty("imageUrl"));
        var dish = Salad with { Id = id, ImageUrl = url };
        Dish(body, dish);
        fixture.CheckImage(id, url);
        fixture.Effects($"save test-dishes/{id}", $"save {Locations}/G");
        fixture.Saved(dish);
        fixture.Links("G", id);
        return dish;
    }

    [Fact, Trait("CaseId", "API-M3E-CREATE")]
    public async Task CreateWithPublicImage() => await CreateGardenDish();

    [Fact, Trait("CaseId", "API-M3E-CREATE-MULTI")]
    public async Task LinkEachLocationOnce()
    {
        var input = Write("L", "M", "L");
        input["dishType"] = 1;
        input["state"] = 2;
        var body = await Call(Request("POST", "/dishes", body: input), 201);
        var id = fixture.GeneratedId;
        var expected = Salad with { Id = id, DishType = DishKind.MainCourse, State = DishState.OutOfStock, ImageUrl = null };
        Dish(body, expected);
        fixture.Effects($"save test-dishes/{id}", $"save {Locations}/L", $"save {Locations}/M");
        fixture.Saved(expected);
        fixture.Links("L", [.. Specialties, id]);
        fixture.Links("M", id);
    }

    [Fact, Trait("CaseId", "API-M3E-CREATE-DEFAULT")]
    public async Task OmittedValuesDefaultToZero()
    {
        var input = Write();
        foreach (var key in new[] { "price", "dishType", "state" }) input.Remove(key);
        var body = await Call(Request("POST", "/dishes", body: input), 201);
        var expected = Salad with { Id = fixture.GeneratedId, Price = 0, State = DishState.OnStop, ImageUrl = null };
        Dish(body, expected);
        fixture.Effects($"save test-dishes/{expected.Id}");
        fixture.Saved(expected);
    }

    [Fact, Trait("CaseId", "API-M3E-CREATE-BODY")]
    public Task RequireLocationsArray()
    {
        var input = Write();
        input.Remove("locationIds");
        return Reject(Request("POST", "/dishes", body: input));
    }

    [Fact, Trait("CaseId", "API-M3E-CREATE-ENUM")]
    public Task InvalidDishType()
    {
        var input = Write("L");
        input["dishType"] = "Soup";
        return Reject(Request("POST", "/dishes", body: input));
    }

    [Fact, Trait("CaseId", "API-M3E-CREATE-LOCATION")]
    public async Task UnknownLocationAfterSaving()
    {
        await Call(Request("POST", "/dishes", body: Write("missing")), 404);
        var id = fixture.GeneratedId;
        fixture.Effects($"save test-dishes/{id}");
        fixture.Saved(Salad with { Id = id, ImageUrl = null });
    }

    [Fact, Trait("CaseId", "API-M3E-LIST")]
    public async Task AllDishes() => Rows(await Read("/dishes"), Catalog);

    [Fact, Trait("CaseId", "API-M3E-PRICE-UP")]
    public async Task MainCoursesAscending() =>
        Items(await Read("/dishes", ("dishType", "MainCourse"), ("sortBy", "PriceAscending")), Bowl, Platter);

    [Fact, Trait("CaseId", "API-M3E-PRICE-DOWN")]
    public async Task NumericMainCoursesDescending() =>
        Items(await Read("/dishes", ("dishType", "1"), ("sortBy", "PriceDescending")), Platter, Bowl);

    [Fact, Trait("CaseId", "API-M3E-NAME")]
    public async Task NameSubstring() => Items(await Read("/dishes", ("name", "aIn b")), Bowl);

    [Fact, Trait("CaseId", "API-M3E-EMPTY")]
    public async Task EmptyCombination()
    {
        Items(await Read("/dishes", ("dishType", "Dessert"), ("name", "bowl")));
        Assert.True(fixture.AllDishesRead);
    }

    [Fact, Trait("CaseId", "API-M3E-POPULARITY-UP")]
    public async Task FewestLinesFirst()
    {
        var ids = Rows(await Read("/dishes", ("sortBy", "PopularityAscending")), Catalog);
        Assert.Equal(new[] { "bowl", "salad" }, ids[2..]);
        Assert.True(fixture.AllOrdersRead);
    }

    [Fact, Trait("CaseId", "API-M3E-POPULARITY-DOWN")]
    public async Task MostLinesFirst()
    {
        var ids = Rows(await Read("/dishes", ("sortBy", "PopularityDescending")), Catalog);
        Assert.Equal(new[] { "salad", "bowl" }, ids[..2]);
        Assert.True(fixture.AllOrdersRead);
    }

    [Fact, Trait("CaseId", "API-M3E-FAILURE")]
    public async Task HideStorageErrors()
    {
        fixture.Fault = true;
        var body = await Call(Request("GET", "/dishes"), 500);
        Assert.True(fixture.FaultReached);
        Assert.Equal("Internal server error", body.GetProperty("error").GetString());
        fixture.Effects();
    }

    [Fact, Trait("CaseId", "API-M3E-POPULAR")]
    public async Task PopularUsesCatalogScanOrder()
    {
        Items(await Read("/dishes/popular"), Catalog);
        Assert.Equal(0, fixture.OrdersReads);
    }

    [Fact, Trait("CaseId", "API-M3E-DETAIL")]
    public async Task ReadSalad() => Dish(await Read("/dishes/salad"), Salad);

    [Fact, Trait("CaseId", "API-M3E-DETAIL-UNKNOWN")]
    public async Task UnknownEnumLabels()
    {
        var unknown = Salad with { DishType = (DishKind)8, State = (DishState)9 };
        fixture.Seed(unknown);
        Dish(await Read("/dishes/salad"), unknown);
    }

    [Fact, Trait("CaseId", "API-M3E-DETAIL-ID")]
    public Task RequireDishId() => Reject(Request("GET", "/dishes/"), direct: "HandleDishReadAsync");

    private async Task<DishEntity> EditGardenDish()
    {
        var dish = await CreateGardenDish();
        var input = Write("G");
        input["price"] = 13;
        var body = await Call(Request("PUT", $"/dishes/{dish.Id}", "C", input), 200);
        var edited = dish with { Price = 13 };
        Dish(body, edited);
        fixture.Saved(edited);
        fixture.Links("G", dish.Id);
        fixture.EditEffects(dish.Id);
        return edited;
    }

    [Fact, Trait("CaseId", "API-M3E-EDIT")]
    public async Task UpdatePriceWithoutDuplicatingLink() => await EditGardenDish();

    [Fact, Trait("CaseId", "API-M3E-EDIT-ADD")]
    public async Task AddLinkKeepingExistingLocation()
    {
        var body = await Call(Request("PUT", "/dishes/salad", "C", Write("M")), 200);
        Dish(body, Salad);
        fixture.Saved(Salad);
        fixture.Links("L", Specialties);
        fixture.Links("M", "salad");
        fixture.Effects("save test-dishes/salad", $"save {Locations}/M");
    }

    [Fact, Trait("CaseId", "API-M3E-EDIT-BODY")]
    public Task InvalidEdit()
    {
        var input = Write("L");
        input.Remove("weight");
        return Reject(Request("PUT", "/dishes/salad", "C", input));
    }

    [Fact, Trait("CaseId", "API-M3E-EDIT-ABSENT")]
    public Task MissingEditTarget() => Reject(Request("PUT", "/dishes/missing", "C", Write("L")));

    [Fact, Trait("CaseId", "API-M3E-DELETE-LINKED")]
    public async Task GuardLinkedDish()
    {
        var dish = await EditGardenDish();
        await Reject(Request("DELETE", $"/dishes/{dish.Id}", "C"));
        fixture.Saved(dish);
        fixture.Links("G", dish.Id);
    }

    [Fact, Trait("CaseId", "API-M3E-DELETE-ABSENT")]
    public Task MissingDeleteTarget() => Reject(Request("DELETE", "/dishes/missing", "C"));

    [Fact, Trait("CaseId", "API-M3E-DELETE-FORCE")]
    public async Task ForceRemovesEveryLink()
    {
        fixture.LinkAnnex();
        await Call(Request("DELETE", "/dishes/salad", "C", force: "true"), 200);
        fixture.Effects("delete test-dishes/salad", $"save {Locations}/L", $"save {Locations}/M");
        fixture.Removed("salad");
        fixture.Links("L", "bowl", "platter", "ice");
        fixture.Links("M");
        foreach (var dish in new[] { Bowl, Platter, Ice }) fixture.Saved(dish);
    }

    [Fact, Trait("CaseId", "API-M3E-MENU-L")]
    public async Task HallSpecialties() => Rows(await Read("/locations/L/dishes"), Catalog);

    [Fact, Trait("CaseId", "API-M3E-MENU-M")]
    public async Task EmptyAnnex() => Items(await Read("/locations/M/dishes"));

    [Fact, Trait("CaseId", "API-M3E-MENU-DIRECT")]
    public async Task IgnoreDirectAssignment()
    {
        fixture.Seed(Salad with { LocationId = "M" });
        Items(await Read("/locations/M/dishes"));
    }

    [Fact, Trait("CaseId", "API-M3E-MENU-EDIT")]
    public async Task GardenHasOneUpdatedDish()
    {
        var dish = await EditGardenDish();
        Items(await Read(GardenMenu), dish);
    }

    [Fact, Trait("CaseId", "API-M3E-MENU-ID")]
    public Task RequireMenuId() => Reject(Request("GET", "/locations//dishes"), direct: "HandleLocationDishesAsync");

    [Fact, Trait("CaseId", "API-M3E-MENU-ABSENT")]
    public Task MissingMenu() => Reject(Request("GET", "/locations/missing/dishes"), 404);

    private async Task<DishEntity> UnlinkGardenDish()
    {
        var dish = await EditGardenDish();
        await Call(Request("DELETE", $"{GardenMenu}/{dish.Id}", "P"), 200);
        fixture.Effects($"save {Locations}/G");
        fixture.Links("G");
        fixture.Saved(dish);
        return dish;
    }

    [Fact, Trait("CaseId", "API-M3E-UNLINK")]
    public async Task RemoveGardenLink() => await UnlinkGardenDish();

    [Fact, Trait("CaseId", "API-M3E-UNLINK-OTHER")]
    public async Task WaiterAtAnotherLocation()
    {
        fixture.LinkAnnex();
        await Call(Request("DELETE", "/locations/L/dishes/salad", "V"), 200);
        fixture.Effects($"save {Locations}/L");
        fixture.Links("L", "bowl", "platter", "ice");
        fixture.Links("M", "salad");
        fixture.Saved(Salad);
    }

    [Fact, Trait("CaseId", "API-M3E-UNLINK-REPEAT")]
    public async Task CannotUnlinkTwice()
    {
        var dish = await UnlinkGardenDish();
        await Reject(Request("DELETE", $"{GardenMenu}/{dish.Id}", "P"));
        fixture.Saved(dish);
    }

    private Task MissingPath(string key, string value)
    {
        var request = Request("DELETE", "/locations//dishes/", "W");
        request.PathParameters = new Dictionary<string, string> { [key] = value };
        return Reject(request, direct: "HandleLocationDishRemovalAsync");
    }

    [Fact, Trait("CaseId", "API-M3E-UNLINK-LOCATION-ID")]
    public Task RequireLocationForUnlink() => MissingPath("dishId", "salad");

    [Fact, Trait("CaseId", "API-M3E-UNLINK-DISH-ID")]
    public Task RequireDishForUnlink() => MissingPath("locationId", "L");

    [Fact, Trait("CaseId", "API-M3E-UNLINK-ABSENT")]
    public Task UnknownLocationForUnlink() => Reject(Request("DELETE", "/locations/missing/dishes/salad", "W"));

    [Fact, Trait("CaseId", "API-M3E-UNLINK-ROLE")]
    public Task DenyCustomerUnlink() => Reject(Request("DELETE", "/locations/L/dishes/salad", "C"), 403);

    [Fact, Trait("CaseId", "API-M3E-MENU-UNLINK")]
    public async Task EmptyAfterUnlink()
    {
        await UnlinkGardenDish();
        Items(await Read(GardenMenu));
    }

    [Fact, Trait("CaseId", "API-M3E-DETAIL-UNLINK")]
    public async Task KeepUnlinkedDish()
    {
        var dish = await UnlinkGardenDish();
        Dish(await Read($"/dishes/{dish.Id}"), dish);
    }

    private async Task<string> DeleteGardenDish()
    {
        var dish = await UnlinkGardenDish();
        await Call(Request("DELETE", $"/dishes/{dish.Id}", "C"), 200);
        fixture.Effects($"delete test-dishes/{dish.Id}");
        fixture.Removed(dish.Id);
        return dish.Id;
    }

    [Fact, Trait("CaseId", "API-M3E-DELETE")]
    public async Task DeleteUnlinkedDish() => await DeleteGardenDish();

    [Fact, Trait("CaseId", "API-M3E-DETAIL-ABSENT")]
    public async Task MissingAfterDelete()
    {
        var id = await DeleteGardenDish();
        await Reject(Request("GET", $"/dishes/{id}"), 404);
    }
}
