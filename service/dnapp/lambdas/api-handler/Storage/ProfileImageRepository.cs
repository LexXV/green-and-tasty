using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace APIHandler.Storage;

internal sealed class ProfileImageRepository(IAmazonDynamoDB client) : IProfileImageRepository
{
    public async Task<ProfileImageEntity?> GetAsync(string tableName, string userId)
    {
        var result = await client.GetItemAsync(new GetItemRequest
        {
            TableName = tableName,
            Key = new Dictionary<string, AttributeValue> { ["userId"] = new() { S = userId } },
            ConsistentRead = true
        });
        return result.Item is { Count: > 0 } item ? StorageMappings.Decode<ProfileImageEntity>(item) : null;
    }

    public Task SaveAsync(string tableName, ProfileImageEntity record) =>
        client.PutItemAsync(new PutItemRequest { TableName = tableName, Item = StorageMappings.Encode(record) });
}
