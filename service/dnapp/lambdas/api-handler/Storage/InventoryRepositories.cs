using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;

namespace APIHandler.Storage;

internal abstract class InventoryItemRepository<T>(IAmazonDynamoDB client) where T : class
{
    protected IAmazonDynamoDB Client { get; } = client;

    private static Item Key(string id) => new() { ["id"] = new() { S = id } };

    public async Task<T?> GetAsync(string tableName, string id)
    {
        var result = await Client.GetItemAsync(new GetItemRequest
        {
            TableName = tableName, Key = Key(id), ConsistentRead = true
        });
        return result.Item is { Count: > 0 } item ? StorageMappings.Decode<T>(item) : null;
    }

    public Task SaveAsync(string tableName, T record) =>
        Client.PutItemAsync(new PutItemRequest { TableName = tableName, Item = StorageMappings.Encode(record) });

    public Task DeleteAsync(string tableName, string id) =>
        Client.DeleteItemAsync(new DeleteItemRequest { TableName = tableName, Key = Key(id) });
}

internal sealed class LocationRepository(IAmazonDynamoDB client)
    : InventoryItemRepository<LocationEntity>(client), ILocationRepository
{
    public async Task<StoragePage<LocationEntity>> ScanAsync(string tableName, string? cursor)
    {
        var result = await Client.ScanAsync(new ScanRequest
        {
            TableName = tableName, ExclusiveStartKey = InventoryPages.Start(cursor)
        });
        return InventoryPages.Page<LocationEntity>(result.Items, result.LastEvaluatedKey);
    }
}

internal sealed class TableRepository(IAmazonDynamoDB client)
    : InventoryItemRepository<TableEntity>(client), ITableRepository
{
    public Task<StoragePage<TableEntity>> ByLocationAsync(string tableName, string indexName, string locationId,
        string? cursor, bool consistentRead = false) =>
        InventoryPages.QueryAsync<TableEntity>(Client, tableName, indexName, "locationId", locationId, cursor);
}

// Only the related records needed to project a location or guard a removal.
internal sealed class InventoryDependencies(IAmazonDynamoDB client, StorageBindings names)
{
    internal Task<List<FeedbackEntity>> FeedbackAsync(string locationId) =>
        InventoryPages.AllAsync(cursor => InventoryPages.QueryAsync<FeedbackEntity>(client,
            names.Feedback, names.FeedbackByLocation, "locationId", locationId, cursor));

    internal Task<List<ReservationEntity>> ReservationsAsync(string tableId) =>
        InventoryPages.AllAsync(cursor => InventoryPages.QueryAsync<ReservationEntity>(client,
            names.Reservations, names.ReservationsByTable, "tableId", tableId, cursor));

    internal Task<List<WaiterEntity>> WaitersAsync(string locationId) =>
        InventoryPages.AllAsync(cursor => InventoryPages.QueryAsync<WaiterEntity>(client,
            names.Waiters, names.WaitersByLocation, "locationId", locationId, cursor));

    internal Task RemoveAssignmentAsync(string userId) =>
        client.DeleteItemAsync(new DeleteItemRequest
        {
            TableName = names.Waiters, Key = new Item { ["userId"] = new() { S = userId } }
        });
}

internal static class InventoryPages
{
    // These keys are strings and numbers. Preserve the entire primary and index
    // key, including the numeric tableNumber, across the opaque cursor boundary.
    internal static Item? Start(string? cursor) => cursor == null ? null : Document.FromJson(cursor).ToAttributeMap();

    internal static StoragePage<T> Page<T>(List<Item>? rows, Item? lastKey) =>
        new(rows?.Select(StorageMappings.Decode<T>).ToArray() ?? [],
            lastKey is { Count: > 0 } ? Document.FromAttributeMap(lastKey).ToJson() : null);

    internal static async Task<StoragePage<T>> QueryAsync<T>(IAmazonDynamoDB client, string table,
        string index, string partition, string value, string? cursor)
    {
        var result = await client.QueryAsync(new QueryRequest
        {
            TableName = table,
            IndexName = index,
            ConsistentRead = false,
            KeyConditionExpression = "#partition = :key",
            ExpressionAttributeNames = new() { ["#partition"] = partition },
            ExpressionAttributeValues = new() { [":key"] = new() { S = value } },
            ExclusiveStartKey = Start(cursor)
        });
        return Page<T>(result.Items, result.LastEvaluatedKey);
    }

    internal static async Task<List<T>> AllAsync<T>(Func<string?, Task<StoragePage<T>>> read)
    {
        List<T> rows = [];
        string? cursor = null;
        do
        {
            var page = await read(cursor);
            rows.AddRange(page.Items);
            cursor = page.NextCursor;
        } while (cursor != null);
        return rows;
    }
}
