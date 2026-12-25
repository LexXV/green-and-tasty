using System.Globalization;
using APIHandler.Storage;

namespace APIHandler.Inventory;

internal sealed class InventoryService(ILocationRepository locations, ITableRepository tables,
    InventoryDependencies dependencies, StorageBindings names, Lazy<CatalogImageStore> images, TimeProvider clock)
{
    internal async Task<Location> SaveLocationAsync(string? id, LocationWrite input)
    {
        if (string.IsNullOrWhiteSpace(input.Address) || string.IsNullOrWhiteSpace(input.Description))
            throw new DomainException(400, "Provide an address and description.");

        var occupancy = input.AverageOccupancy;
        if (occupancy?.EndsWith('%') == true) occupancy = occupancy[..^1];
        if (string.IsNullOrEmpty(occupancy) || !occupancy.All(char.IsAsciiDigit) ||
            !int.TryParse(occupancy, NumberStyles.None, CultureInfo.InvariantCulture, out var percent) || percent > 100)
            throw new DomainException(400, "Provide an occupancy between 0 and 100 percent.");

        LocationEntity? existing = id == null ? null : await RequireLocationAsync(id);
        id ??= Guid.NewGuid().ToString();
        var imageUrl = input.ImageBase64 == null
            ? existing?.ImageUrl
            : await images.Value.SaveLocationAsync(id, input.ImageBase64);
        var record = new LocationEntity(id, input.Address, input.Description, input.TotalCapacity, $"{percent}%",
            imageUrl, existing?.Rating ?? input.Rating, existing?.SpecialtyDishIds ?? []);
        await locations.SaveAsync(names.Locations, record);
        return new Location(id, record.Address, record.Description, record.TotalCapacity,
            record.AverageOccupancy, imageUrl, record.Rating);
    }

    private async Task<LocationEntity> RequireLocationAsync(string id, int missingStatus = 400) =>
        await locations.GetAsync(names.Locations, id) ?? throw new DomainException(missingStatus, "Location not found.");

    internal async Task<Location[]> ListLocationsAsync()
    {
        var records = await InventoryPages.AllAsync(cursor => locations.ScanAsync(names.Locations, cursor));
        var result = new Location[records.Count];
        for (var i = 0; i < records.Count; i++)
            result[i] = await ProjectAsync(records[i]);
        return result;
    }

    internal async Task<Location> ReadLocationAsync(string id) =>
        await ProjectAsync(await RequireLocationAsync(id, 404));

    private async Task<Location> ProjectAsync(LocationEntity record)
    {
        var inventory = await TablesAsync(record.Id);
        var reviews = await dependencies.FeedbackAsync(record.Id);
        var rating = reviews.Count == 0 ? 0 : Math.Round(reviews.Average(review => (decimal)review.Rating), 2);
        return new Location(record.Id, record.Address, record.Description, inventory.Count,
            ReadOccupancy(record.AverageOccupancy), record.ImageUrl, rating);
    }

    private static string ReadOccupancy(string value)
    {
        var percent = value.Trim().ToUpperInvariant() switch
        {
            "HIGH" => 75,
            "MEDIUM" => 50,
            "LOW" => 25,
            _ => 0
        };
        foreach (var digit in value)
            if (char.IsAsciiDigit(digit))
                percent = Math.Min(100, percent * 10 + digit - '0');
        return $"{percent}%";
    }

    internal async Task RemoveLocationAsync(string id, bool force)
    {
        await RequireLocationAsync(id);
        var inventory = await TablesAsync(id);
        var waiters = await dependencies.WaitersAsync(id);
        if (!force && (inventory.Count > 0 || waiters.Count > 0))
            throw new DomainException(400, "Remove the tables and waiter assignments first.");

        foreach (var table in inventory) await tables.DeleteAsync(names.Tables, table.Id);
        foreach (var waiter in waiters) await dependencies.RemoveAssignmentAsync(waiter.UserId);
        await locations.DeleteAsync(names.Locations, id);
    }

    private Task<List<TableEntity>> TablesAsync(string locationId) =>
        InventoryPages.AllAsync(cursor => tables.ByLocationAsync(names.Tables, names.TablesByLocation, locationId, cursor));

    private static Table ToTable(TableEntity record) =>
        new(record.Id, record.LocationId, record.Capacity, record.TableNumber);

    internal async Task<Table[]> ListTablesAsync(string locationId) =>
        (await TablesAsync(locationId)).Select(ToTable).ToArray();

    internal async Task<Table> CreateTableAsync(TableCreate input)
    {
        if (string.IsNullOrWhiteSpace(input.LocationId) || input.Capacity <= 0 || input.TableNumber <= 0)
            throw new DomainException(400, "Provide a location, positive capacity and positive table number.");

        var table = new TableEntity(Guid.NewGuid().ToString(), input.LocationId, input.Capacity, input.TableNumber);
        await tables.SaveAsync(names.Tables, table);
        return ToTable(table);
    }

    private async Task<TableEntity> RequireTableAsync(string id) =>
        await tables.GetAsync(names.Tables, id) ?? throw new DomainException(400, "Table not found.");

    internal async Task<Table> UpdateTableAsync(string id, TableUpdate input)
    {
        var table = await RequireTableAsync(id);
        var updated = table with { TableNumber = input.TableNumber, Capacity = input.Capacity };
        await tables.SaveAsync(names.Tables, updated);
        return ToTable(updated);
    }

    internal async Task RemoveTableAsync(string id)
    {
        await RequireTableAsync(id);
        var bookings = await dependencies.ReservationsAsync(id);
        var now = clock.GetUtcNow().UtcDateTime;
        if (bookings.Any(booking => booking.Status is ReservationState.Reserved or ReservationState.InProgress
            && booking.EndTime > now))
            throw new DomainException(400, "This table has active reservations.");

        await tables.DeleteAsync(names.Tables, id);
    }
}
