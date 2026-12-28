global using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;
using System.Globalization;
using System.Net;
using System.Text.Json;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.S3;
using Amazon.S3.Model;
using APIHandler.Storage;
using static Fixtures.FixtureFiles;

namespace Fixtures;

internal sealed class Row(string table, string alias, object entity)
{
    public string Table => table;
    public string Alias => alias;
    public Item Values { get; } = StorageMappings.Encode(entity);
    public Item? Existing { get; set; }
    public string Action { get; set; } = "create";

    public Item Key
    {
        get
        {
            string[] names = Table switch
            {
                "Orders" => ["orderId", "customerId"],
                "Reports" => ["waiterId", "date"],
                "Waiters" => ["userId"],
                "GroupReservations" => ["groupReservationId"],
                "GuestSessions" => ["guestSessionId"],
                _ => ["id"]
            };
            return names.ToDictionary(n => n, n => Values[n]);
        }
    }

    // Canonicalize maps, preserving native numbers, booleans and list order for exact comparisons.
    private static object ConvertValue(AttributeValue value)
    {
        if (value.S != null) return value.S;
        if (value.N != null)
        {
            var number = decimal.Parse(value.N, NumberStyles.Float, CultureInfo.InvariantCulture);
            return JsonSerializer.Deserialize<JsonElement>(number.ToString("G29", CultureInfo.InvariantCulture));
        }
        if (value.BOOL.HasValue) return value.BOOL.Value;
        if (value.L != null) return value.L.Select(ConvertValue).ToArray();
        if (value.M != null) return View(value.M);
        throw new InvalidDataException("Unexpected attribute type.");
    }

    public static object View(Item item) =>
        item.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(p => p.Key, p => ConvertValue(p.Value));
    public static string Canonical(Item item) => Json(View(item));
    public Change Describe() => new(Table, Alias, Action, string.Join("/", Key.Values.Select(v => v.S)),
        Existing == null ? null : View(Existing), View(Values));
}

internal sealed class FixtureStorage(IAmazonDynamoDB db, IAmazonS3 objects, FixtureFiles files)
{
    private readonly Inputs input = files.Input;
    private readonly Bindings bound = files.Bound;
    private readonly byte[] png = FixtureData.GreenPng();

    public async Task CheckBucket()
    {
        var bucket = await objects.HeadBucketAsync(new HeadBucketRequest
        {
            BucketName = input.CatalogBucket, ExpectedBucketOwner = input.AccountId
        });
        Require(bucket.BucketRegion == input.Region, "Bucket region mismatch.");
    }

    public async Task<List<Change>> InspectImages()
    {
        var changes = new List<Change>();
        var hash = Hash(png);
        foreach (var (alias, key) in bound.Objects)
        {
            string? observed = null;
            try
            {
                using var result = await objects.GetObjectAsync(new GetObjectRequest
                {
                    BucketName = input.CatalogBucket, Key = key, ExpectedBucketOwner = input.AccountId
                });
                observed = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(result.ResponseStream));
            }
            catch (AmazonS3Exception e) when (e.StatusCode == HttpStatusCode.NotFound && e.ErrorCode != "NoSuchBucket") { }
            var action = observed == null ? "create" : observed == hash ? "reuse" : "conflict";
            changes.Add(new("Object", alias, action, key, observed, hash));
        }
        return changes;
    }

    public async Task ApplyImages(List<Change> changes)
    {
        foreach (var image in changes.Where(i => i.Action == "create"))
        {
            using var stream = new MemoryStream(png, false);
            await objects.PutObjectAsync(new PutObjectRequest
            {
                BucketName = input.CatalogBucket, Key = image.Key, ExpectedBucketOwner = input.AccountId,
                InputStream = stream, ContentType = "image/png", IfNoneMatch = "*"
            });
        }
    }

    public async Task InspectRows(List<Row> rows, bool singleVisit = false)
    {
        foreach (var row in rows)
        {
            // A new user's sub does not exist until Cognito creates it. Recheck the resolved key before putting.
            if (row.Key.Values.Any(v => v.S.StartsWith("{sub:", StringComparison.Ordinal))) continue;
            var found = (await db.GetItemAsync(new GetItemRequest
            {
                TableName = row.Table, Key = row.Key, ConsistentRead = true
            })).Item;
            if (found is not { Count: > 0 })
            {
                if (singleVisit && row.Table == "Waiters") row.Action = "conflict";
                continue;
            }
            row.Existing = found;
            if (row.Table == "Waiters")
            {
                var links = found["reservations"].L;
                var required = row.Values["reservations"].L;
                if (required.All(id => links.Count(x => x.S == id.S) == 1))
                    row.Values["reservations"] = found["reservations"];
                if (singleVisit)
                {
                    row.Values["reservations"] = found["reservations"];
                    var additional = !links.Any(x => x.S == bound.Ids["RF"]);
                    row.Action = additional && Row.Canonical(found) == Row.Canonical(row.Values) ? "append" : "conflict";
                    row.Values["reservations"] = new() { L = [.. links, new() { S = bound.Ids["RF"] }] };
                    continue;
                }
            }
            row.Action = !singleVisit && Row.Canonical(found) == Row.Canonical(row.Values) ? "reuse" : "conflict";
        }
    }

    public async Task Write(Row row)
    {
        var request = new PutItemRequest { TableName = row.Table, Item = row.Values };
        if (row.Action == "append")
        {
            request.ConditionExpression = "locationId = :location AND createdAt = :created AND reservations = :previous";
            request.ExpressionAttributeValues = new()
            {
                [":location"] = row.Existing!["locationId"], [":created"] = row.Existing["createdAt"],
                [":previous"] = row.Existing["reservations"]
            };
        }
        else
        {
            Require(row.Action == "create", "Unexpected record change.");
            request.ConditionExpression = "attribute_not_exists(#pk)";
            request.ExpressionAttributeNames = new() { ["#pk"] = row.Key.Keys.First() };
        }
        await db.PutItemAsync(request);
    }

    public async Task<List<Item>> Query(string table, string? index, string field, string value)
    {
        var request = new QueryRequest
        {
            TableName = table, IndexName = index, ConsistentRead = index == null,
            KeyConditionExpression = "#k = :v", ExpressionAttributeNames = new() { ["#k"] = field },
            ExpressionAttributeValues = new() { [":v"] = new() { S = value } }
        };
        var rows = new List<Item>();
        do
        {
            var page = await db.QueryAsync(request);
            rows.AddRange(page.Items ?? []);
            request.ExclusiveStartKey = page.LastEvaluatedKey;
        } while (request.ExclusiveStartKey is { Count: > 0 });
        return rows;
    }

    public async Task<List<Item>> Scan(string table, Func<Item, bool> include)
    {
        var request = new ScanRequest { TableName = table, ConsistentRead = true };
        var rows = new List<Item>();
        do
        {
            var page = await db.ScanAsync(request);
            rows.AddRange((page.Items ?? []).Where(include));
            request.ExclusiveStartKey = page.LastEvaluatedKey;
        } while (request.ExclusiveStartKey is { Count: > 0 });
        return rows.OrderBy(Row.Canonical, StringComparer.Ordinal).ToList();
    }

    public async Task VerifyIndexes(List<Row> rows, TimeProvider clock, Func<TimeSpan, Task> delay)
    {
        (string Table, string Index, string Field)[] indexes =
        [
            ("Tables", "locationId-tableNumber-index", "locationId"), ("Waiters", "locationId-index", "locationId"),
            ("Reservations", "GSI_ByTableId", "tableId"), ("Reservations", "GSI_WaiterId", "waiterId"),
            ("Reservations", "GSI_UserId", "customerId"), ("Orders", "GSI_CustomerId", "customerId"),
            ("Orders", "GSI_ReservationId", "reservationId"), ("GroupReservations", "reservationId", "reservationId"),
            ("GroupReservations", "reservationToken", "reservationToken"),
            ("GuestSessions", "groupReservationId", "groupReservationId"),
            ("GuestSessions", "guestSessionTokenHash", "guestSessionTokenHash")
        ];
        var deadline = clock.GetUtcNow().AddSeconds(60);
        foreach (var (table, index, field) in indexes)
        {
            var partitions = rows.Where(r => r.Table == table && r.Values.ContainsKey(field))
                .GroupBy(r => r.Values[field].S);
            foreach (var partition in partitions)
            {
                var expected = partition.Select(r => Row.Canonical(r.Values)).ToHashSet(StringComparer.Ordinal);
                while (true)
                {
                    var found = await Query(table, index, field, partition.Key);
                    Require(found.Count <= expected.Count, "Unexpected index records.");
                    if (expected.SetEquals(found.Select(Row.Canonical))) break;
                    var remaining = deadline - clock.GetUtcNow();
                    if (remaining <= TimeSpan.Zero) throw new TimeoutException();
                    await delay(TimeSpan.FromSeconds(Math.Min(remaining.TotalSeconds, 1)));
                }
            }
        }
    }
}
