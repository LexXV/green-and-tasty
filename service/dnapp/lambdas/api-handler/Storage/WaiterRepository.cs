using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace APIHandler.Storage;

internal sealed class WaiterRepository(IAmazonDynamoDB client, StorageBindings names)
{
    private static Dictionary<string, AttributeValue> Key(string subject) =>
        new() { ["userId"] = new() { S = subject } };

    internal async Task<WaiterEntity?> GetAsync(string subject)
    {
        var result = await client.GetItemAsync(new GetItemRequest
        {
            TableName = names.Waiters, Key = Key(subject), ConsistentRead = true
        });
        return result.Item is { Count: > 0 } item ? StorageMappings.Decode<WaiterEntity>(item) : null;
    }

    internal async Task<bool> TryAssignAsync(WaiterEntity waiter)
    {
        try
        {
            await client.PutItemAsync(new PutItemRequest
            {
                TableName = names.Waiters, Item = StorageMappings.Encode(waiter),
                ConditionExpression = "attribute_not_exists(userId)"
            });
            return true;
        }
        catch (ConditionalCheckFailedException)
        {
            return false;
        }
    }

    internal async Task<bool> TryRemoveAsync(string subject)
    {
        var result = await client.DeleteItemAsync(new DeleteItemRequest
        {
            TableName = names.Waiters, Key = Key(subject), ReturnValues = ReturnValue.ALL_OLD
        });
        return result.Attributes is { Count: > 0 };
    }
}
