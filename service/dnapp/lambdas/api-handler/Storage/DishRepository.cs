using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;

namespace APIHandler.Storage;

internal sealed class DishRepository(IAmazonDynamoDB client)
    : InventoryItemRepository<DishEntity>(client), IDishRepository
{
    public async Task<StoragePage<DishEntity>> ScanAsync(string tableName, string? cursor)
    {
        var result = await Client.ScanAsync(new ScanRequest
        {
            TableName = tableName, ExclusiveStartKey = InventoryPages.Start(cursor)
        });
        return InventoryPages.Page<DishEntity>(result.Items, result.LastEvaluatedKey);
    }
}

// Only the ordered lines are needed for popularity. Keep customer data out of the catalog.
internal sealed class OrderDishLines(IAmazonDynamoDB client)
{
    internal async Task<StoragePage<string>> ScanDishIdsAsync(string tableName, string? cursor)
    {
        var result = await client.ScanAsync(new ScanRequest
        {
            TableName = tableName,
            ExclusiveStartKey = InventoryPages.Start(cursor),
            ProjectionExpression = "#lines",
            ExpressionAttributeNames = new() { ["#lines"] = "dishes" }
        });
        var ids = (result.Items ?? []).SelectMany(order => order["dishes"].L)
            .Select(line => line.M["dishId"].S).ToArray();
        var next = result.LastEvaluatedKey is { Count: > 0 } key ? Document.FromAttributeMap(key).ToJson() : null;
        return new StoragePage<string>(ids, next);
    }
}
