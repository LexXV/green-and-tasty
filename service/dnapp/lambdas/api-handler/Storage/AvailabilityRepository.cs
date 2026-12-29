using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace APIHandler.Storage;

internal sealed class AvailabilityRepository(IAmazonDynamoDB client, StorageBindings names,
    ITableRepository tables, InventoryDependencies inventory)
{
    internal Task<List<TableEntity>> TablesAsync(string? locationId) =>
        locationId == null
            ? InventoryPages.AllAsync<TableEntity>(ScanAsync)
            : InventoryPages.AllAsync(cursor => tables.ByLocationAsync(
                names.Tables, names.TablesByLocation, locationId, cursor));

    private async Task<StoragePage<TableEntity>> ScanAsync(string? cursor)
    {
        var page = await client.ScanAsync(new ScanRequest
        {
            TableName = names.Tables, ExclusiveStartKey = InventoryPages.Start(cursor)
        });
        return InventoryPages.Page<TableEntity>(page.Items, page.LastEvaluatedKey);
    }

    internal Task<List<ReservationEntity>> ReservationsAsync(string tableId) =>
        inventory.ReservationsAsync(tableId);
}
