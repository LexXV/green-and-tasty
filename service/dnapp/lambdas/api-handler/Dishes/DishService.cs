using APIHandler.Storage;

namespace APIHandler.Dishes;

internal sealed class DishService(IDishRepository dishes, ILocationRepository locations,
    OrderDishLines orders, StorageBindings names, Lazy<CatalogImageStore> images)
{
    internal async Task<Dish> SaveAsync(string? id, DishWrite input)
    {
        string[] fields = [input.Name, input.Description, input.Weight, input.Calories,
            input.Proteins, input.Fats, input.Carbohydrates, input.Vitamins];
        if (fields.Any(string.IsNullOrWhiteSpace) || input.LocationIds == null ||
            input.LocationIds.Any(string.IsNullOrWhiteSpace) ||
            !Enum.IsDefined(input.DishType) || !Enum.IsDefined(input.State))
            throw new DomainException(400, "Provide valid dish fields and location IDs.");

        var existing = id == null ? null : await RequireDishAsync(id);
        id ??= Guid.NewGuid().ToString();
        // Validate an edit before writing. Creation can leave a saved dish when a location is missing.
        var targets = existing == null ? null : await MenuTargetsAsync(input.LocationIds, 400);
        var imageUrl = input.ImageBase64 == null
            ? existing?.ImageUrl
            : await images.Value.SaveDishAsync(id, input.ImageBase64);
        // A specialty link is independent of the direct location used by guest menus.
        var dish = new DishEntity(id, input.Name, input.Description, (DishKind)input.DishType,
            input.Price, input.Weight, input.Calories, input.Proteins, input.Fats, input.Carbohydrates,
            input.Vitamins, imageUrl, (DishState)input.State, existing?.LocationId ?? string.Empty);
        await dishes.SaveAsync(names.Dishes, dish);

        targets ??= await MenuTargetsAsync(input.LocationIds, 404);
        foreach (var location in targets)
        {
            if (location.SpecialtyDishIds.Contains(id)) continue;
            await locations.SaveAsync(names.Locations, location with
            {
                SpecialtyDishIds = [.. location.SpecialtyDishIds, id]
            });
        }
        return Detail(dish);
    }

    private async Task<List<LocationEntity>> MenuTargetsAsync(string[] locationIds, int missingStatus)
    {
        var targets = new List<LocationEntity>();
        foreach (var id in locationIds.Distinct())
            targets.Add(await locations.GetAsync(names.Locations, id)
                ?? throw new DomainException(missingStatus, "Location not found."));
        return targets;
    }

    private async Task<DishEntity> RequireDishAsync(string id, int missingStatus = 400) =>
        await dishes.GetAsync(names.Dishes, id) ?? throw new DomainException(missingStatus, "Dish not found.");

    internal async Task<Dish> ReadAsync(string id) => Detail(await RequireDishAsync(id, 404));

    internal async Task<DishListItem[]> ListAsync(string? type = null, string? sort = null, string? name = null)
    {
        IEnumerable<DishEntity> rows = await InventoryPages.AllAsync(cursor => dishes.ScanAsync(names.Dishes, cursor));
        if (Enum.TryParse<DishKind>(type, ignoreCase: true, out var kind))
            rows = rows.Where(dish => dish.DishType == kind);
        if (!string.IsNullOrEmpty(name))
            rows = rows.Where(dish => dish.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

        if (sort is "PopularityAscending" or "PopularityDescending")
        {
            var counts = await CountLinesAsync();
            int Lines(DishEntity dish) => counts.GetValueOrDefault(dish.Id);
            rows = sort == "PopularityAscending" ? rows.OrderBy(Lines) : rows.OrderByDescending(Lines);
        }
        else if (sort == "PriceAscending") rows = rows.OrderBy(dish => dish.Price);
        else if (sort == "PriceDescending") rows = rows.OrderByDescending(dish => dish.Price);

        return rows.Select(ListItem).ToArray();
    }

    private async Task<Dictionary<string, int>> CountLinesAsync()
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        string? cursor = null;
        do
        {
            var page = await orders.ScanDishIdsAsync(names.Orders, cursor);
            foreach (var id in page.Items) counts[id] = counts.GetValueOrDefault(id) + 1;
            cursor = page.NextCursor;
        } while (cursor != null);
        return counts;
    }

    internal async Task<DishListItem[]> MenuAsync(string locationId)
    {
        var location = await locations.GetAsync(names.Locations, locationId)
            ?? throw new DomainException(404, "Location not found.");
        var menu = new List<DishListItem>();
        foreach (var id in location.SpecialtyDishIds)
            if (await dishes.GetAsync(names.Dishes, id) is { } dish)
                menu.Add(ListItem(dish));
        return menu.ToArray();
    }

    internal async Task UnlinkAsync(string locationId, string dishId)
    {
        var location = await locations.GetAsync(names.Locations, locationId);
        if (location == null || !location.SpecialtyDishIds.Contains(dishId))
            throw new DomainException(400, "Dish is not on this menu.");
        await RemoveLinkAsync(location, dishId);
    }

    private Task RemoveLinkAsync(LocationEntity location, string id) =>
        locations.SaveAsync(names.Locations, location with
        {
            SpecialtyDishIds = location.SpecialtyDishIds.Where(value => value != id).ToArray()
        });

    internal async Task DeleteAsync(string id, bool force)
    {
        await RequireDishAsync(id);
        var all = await InventoryPages.AllAsync(cursor => locations.ScanAsync(names.Locations, cursor));
        foreach (var location in all.Where(location => location.SpecialtyDishIds.Contains(id)))
        {
            if (!force) throw new DomainException(400, "Remove menu links first.");
            await RemoveLinkAsync(location, id);
        }
        await dishes.DeleteAsync(names.Dishes, id);
    }

    private static string TypeName(DishKind kind) => kind switch
    {
        DishKind.Appetizer => "Appetizer",
        DishKind.MainCourse => "Main course",
        DishKind.Dessert => "Dessert",
        _ => "Unknown"
    };

    private static string StateName(DishState state) => state switch
    {
        DishState.OnStop => "On stop",
        DishState.Available => "Available",
        DishState.OutOfStock => "Out of stock",
        _ => "Unknown"
    };

    private static Dish Detail(DishEntity dish) =>
        new(dish.Id, dish.Name, dish.Description, TypeName(dish.DishType), dish.Price,
            dish.Weight, dish.Calories, dish.Proteins, dish.Fats, dish.Carbohydrates,
            dish.Vitamins, dish.ImageUrl, StateName(dish.State));

    private static DishListItem ListItem(DishEntity dish) =>
        new(dish.Id, dish.Name, dish.Description, TypeName(dish.DishType), dish.Price,
            dish.Weight, dish.Calories, dish.Proteins, dish.Fats, dish.Carbohydrates,
            dish.Vitamins, dish.ImageUrl, StateName(dish.State));
}
