using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using APIHandler.Storage;
using Moq;
using Lambda = APIHandler.Function;
using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;

namespace Restaurant.Tests;

// Exercise the real repositories against isolated SDK clients. Use physical names
// distinct from the logical names so incorrect bindings cannot pass by accident.
internal sealed class InventoryFixture : TimeProvider
{
    internal const string Locations = "test-locations", Tables = "test-tables", Waiters = "test-waiters";
    internal const string Reservations = "test-reservations";
    private const string Feedback = "test-feedback", Bucket = "inventory-test";
    internal const string Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAIAAACQd1PeAAAAD0lEQVR4AQEEAPv/AAD/AAICAQBBFd1CAAAAAElFTkSuQmCC";
    private static readonly Dictionary<string, string> Variables = new()
    {
        ["REGION"] = "us-west-2", ["imagesBucketName"] = Bucket,
        ["locationsTable"] = Locations, ["tablesTable"] = Tables, ["WaiterListTableName"] = Waiters,
        ["FEEDBACK_TABLE_NAME"] = Feedback, ["reservationsTable"] = Reservations,
        ["tableLocationIdIndex"] = "test-tables-index", ["waitersGlobalIndex"] = "test-waiters-index",
        ["feedbackGlobalIndex"] = "test-feedback-index", ["reservationsTableGlobalIndex"] = "test-bookings-index"
    };

    internal static readonly string[] Specialties = ["salad", "bowl", "platter", "ice"];
    internal const string HallUrl = "https://inventory-test.s3.us-west-2.amazonaws.com/assets/img/locations/L.png";
    internal const string AnnexUrl = "https://inventory-test.s3.us-west-2.amazonaws.com/assets/img/locations/M.png";
    public override DateTimeOffset GetUtcNow() => new(2030, 1, 7, 10, 0, 0, TimeSpan.Zero);

    private readonly Dictionary<(string Table, string Id), Item> rows = [];
    private readonly Dictionary<string, Item[]> pages = [];
    private readonly List<string> writes = [];
    private readonly List<(string Key, string Type, byte[] Bytes)> uploads = [];
    private readonly Lambda function;
    private readonly Mock<IAmazonDynamoDB> database = new(MockBehavior.Strict);
    private readonly Mock<IAmazonS3> objects = new(MockBehavior.Strict);
    private Exception? invalidRequest;
    internal bool DatabaseFault { get; set; }
    internal bool FaultReached { get; private set; }

    internal InventoryFixture(bool serializationFault = false)
    {
        SeedHall();
        rows[(Locations, "M")] = StorageMappings.Encode(new LocationEntity("M", "Test Annex", "Test Annex",
            4, "0%", AnnexUrl, 0, []));
        foreach (var table in new TableEntity[]
        {
            new("T1", "L", 2, 1), new("T4", "L", 4, 4), new("T5", "L", 4, 5), new("TM", "M", 4, 1)
        }) rows[(Tables, table.Id)] = StorageMappings.Encode(table);
        Assign("W", "L");
        Assign("V", "M");

        database.Setup(d => d.GetItemAsync(It.IsAny<GetItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetItemRequest r, CancellationToken _) => Record(() =>
            {
                var key = Key(r.TableName, r.Key);
                return new GetItemResponse { Item = rows.GetValueOrDefault(key), HttpStatusCode = HttpStatusCode.OK };
            }));
        database.Setup(d => d.PutItemAsync(It.IsAny<PutItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PutItemRequest r, CancellationToken _) => Record(() =>
            {
                Assert.Contains(r.TableName, new[] { Locations, Tables });
                var id = Text(r.Item["id"]);
                writes.Add($"save {r.TableName}/{id}");
                rows[(r.TableName, id)] = r.Item;
                return new PutItemResponse { HttpStatusCode = HttpStatusCode.OK };
            }));
        database.Setup(d => d.DeleteItemAsync(It.IsAny<DeleteItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DeleteItemRequest r, CancellationToken _) => Record(() =>
            {
                var key = Key(r.TableName, r.Key);
                writes.Add($"delete {key.Table}/{key.Id}");
                rows.Remove(key);
                return new DeleteItemResponse { HttpStatusCode = HttpStatusCode.OK };
            }));
        database.Setup(d => d.ScanAsync(It.IsAny<ScanRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ScanRequest r, CancellationToken _) => Record(() => Scan(r)));
        database.Setup(d => d.QueryAsync(It.IsAny<QueryRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((QueryRequest r, CancellationToken _) => Record(() => Query(r)));
        objects.Setup(s => s.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PutObjectRequest r, CancellationToken _) => Record(() =>
            {
                Assert.Equal(Bucket, r.BucketName);
                using var buffer = new MemoryStream();
                r.InputStream.CopyTo(buffer);
                uploads.Add((r.Key, r.ContentType, buffer.ToArray()));
                return new PutObjectResponse { HttpStatusCode = HttpStatusCode.OK };
            }));

        // Before BUILD use the existing composition so a missing route is observed
        // through FunctionHandler. Switch to the inventory injection seam when present.
        var constructor = typeof(Lambda).GetConstructor([typeof(IAmazonDynamoDB), typeof(IAmazonS3),
            typeof(IReadOnlyDictionary<string, string>), typeof(TimeProvider),
            typeof(Func<APIHandler.Location[], APIGatewayProxyResponse>)]);
        Func<APIHandler.Location[], APIGatewayProxyResponse>? serialize = serializationFault ? _ =>
        {
            FaultReached = true;
            throw new JsonException("fixture serialization fault");
        } : null;
        function = constructor == null
            ? new Lambda(Mock.Of<IAmazonCognitoIdentityProvider>(), "pool", "app", database.Object,
                objects.Object, "private-table", "private-bucket", this)
            : (Lambda)constructor.Invoke([database.Object, objects.Object, Variables, this, serialize]);
    }

    internal void SeedHall(string occupancy = "0%", int rating = 0) =>
        rows[(Locations, "L")] = StorageMappings.Encode(new LocationEntity("L", "Test Hall", "Test Hall",
            10, occupancy, HallUrl, rating, Specialties));

    internal void Assign(string subject, string location, params string[] bookings) =>
        rows[(Waiters, subject)] = StorageMappings.Encode(new WaiterEntity(subject, location,
            GetUtcNow().UtcDateTime, bookings));

    internal void Unassign(string subject) => rows.Remove((Waiters, subject));

    internal void AddRatings()
    {
        foreach (var (id, rating, type) in new[] { ("F1", 5, 0), ("F2", 4, 1), ("F3", 2, 0) })
            rows[(Feedback, id)] = StorageMappings.Encode(new FeedbackEntity(id, GetUtcNow().UtcDateTime.AddMinutes(rating),
                "L", "C", null, rating, (FeedbackKind)type));
    }

    internal void AddBooking(string id, int status, bool past = false)
    {
        var start = new DateTime(2030, 1, past ? 6 : 10, 17, 0, 0, DateTimeKind.Utc);
        rows[(Reservations, id)] = StorageMappings.Encode(new ReservationEntity(id, "T4", "C", "W", false,
            start, start.AddMinutes(90), 3, (ReservationState)status));
        Assign("W", "L", rows.Keys.Where(k => k.Table == Reservations).Select(k => k.Id).ToArray());
    }

    internal Item Row(string table, string id) => rows[(table, id)];

    // Propagate mock assertion failures even when a Lambda catches SDK exceptions.
    private T Record<T>(Func<T> action)
    {
        try { return action(); }
        catch (AmazonDynamoDBException) when (DatabaseFault) { throw; }
        catch (Exception error)
        {
            invalidRequest = error;
            throw;
        }
    }

    private static (string Table, string Id) Key(string table, Item key)
    {
        Assert.Contains(table, new[] { Locations, Tables, Waiters });
        var field = Assert.Single(key);
        Assert.Equal(table == Waiters ? "userId" : "id", field.Key);
        return (table, Text(field.Value));
    }

    private static void Scalar(AttributeValue value)
    {
        Assert.Null(value.BOOL);
        Assert.Null(value.B);
        Assert.False(value.NULL == true);
        Assert.Null(value.L);
        Assert.Null(value.M);
        Assert.Null(value.BS);
        Assert.Null(value.SS);
        Assert.Null(value.NS);
    }

    internal static string Text(AttributeValue value)
    {
        Scalar(value);
        Assert.Null(value.N);
        Assert.NotNull(value.S);
        return value.S;
    }

    internal static decimal Number(AttributeValue value)
    {
        Scalar(value);
        Assert.Null(value.S);
        return decimal.Parse(value.N, NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    private ScanResponse Scan(ScanRequest request)
    {
        Assert.Equal(Locations, request.TableName);
        if (DatabaseFault)
        {
            FaultReached = true;
            throw new AmazonDynamoDBException("fixture database fault");
        }
        var (items, next) = Page(Locations, All(Locations), request.ExclusiveStartKey, "id");
        return new ScanResponse { Items = items, Count = items.Count, LastEvaluatedKey = next, HttpStatusCode = HttpStatusCode.OK };
    }

    private IEnumerable<Item> All(string table) => rows.Where(kv => kv.Key.Table == table).Select(kv => kv.Value);

    private QueryResponse Query(QueryRequest request)
    {
        var (binding, partition, keys) = request.TableName switch
        {
            Tables => ("tableLocationIdIndex", "locationId", new[] { "id", "locationId", "tableNumber" }),
            Waiters => ("waitersGlobalIndex", "locationId", ["userId", "locationId"]),
            Reservations => ("reservationsTableGlobalIndex", "tableId", ["id", "tableId"]),
            Feedback => ("feedbackGlobalIndex", "locationId", ["reservationId", "locationId", "createdAt"]),
            _ => throw new InvalidOperationException("Unexpected inventory query.")
        };
        Assert.Equal(Variables[binding], request.IndexName);
        Assert.False(request.ConsistentRead == true);
        var match = Regex.Match(request.KeyConditionExpression.Trim(), @"^(#?\w+)\s*=\s*(:\w+)$");
        Assert.True(match.Success, request.KeyConditionExpression);
        var name = match.Groups[1].Value;
        Assert.Equal(partition, name.StartsWith('#') ? request.ExpressionAttributeNames[name] : name);
        var id = Text(request.ExpressionAttributeValues[match.Groups[2].Value]);
        var data = All(request.TableName).Where(row => Text(row[partition]) == id);
        if (request.TableName == Tables) data = data.OrderBy(row => Number(row["tableNumber"]));
        if (request.TableName == Feedback) data = data.OrderBy(row => Text(row["createdAt"]));
        var (items, next) = Page($"{request.TableName}/{id}", data, request.ExclusiveStartKey, keys);
        return new QueryResponse { Items = items, Count = items.Count, LastEvaluatedKey = next, HttpStatusCode = HttpStatusCode.OK };
    }

    // Return an empty page with a continuation, then a single result per page.
    // Use real composite keys (including numeric tableNumber) for every continuation.
    private (List<Item> Items, Item? Next) Page(string partition, IEnumerable<Item> source, Item? cursor,
        params string[] fields)
    {
        // A caller can remove an already returned row before requesting its next page.
        if (cursor is not { Count: > 0 }) pages[partition] = source.ToArray();
        var data = pages[partition];
        if (data.Length == 0) return ([], null);
        Item Cursor(Item row) => fields.ToDictionary(k => k, k => row[k]);
        if (cursor is not { Count: > 0 })
        {
            var empty = Cursor(data[0]);
            empty[fields[0]] = new AttributeValue { S = "empty-page" };
            return ([], empty);
        }

        Assert.Equal(fields.Order(), cursor.Keys.Order());
        var id = Text(cursor[fields[0]]);
        var index = id == "empty-page" ? 0 : Array.FindIndex(data, row => row[fields[0]].S == id) + 1;
        Assert.True(index > 0 || id == "empty-page", "Unrecognized continuation key.");
        var previous = data[Math.Max(index - 1, 0)];
        foreach (var field in fields.Skip(1))
        {
            if (previous[field].N != null) Assert.Equal(Number(previous[field]), Number(cursor[field]));
            else Assert.Equal(Text(previous[field]), Text(cursor[field]));
        }
        return ([data[index]], index + 1 < data.Length ? Cursor(data[index]) : null);
    }

    internal static APIGatewayProxyRequest Request(string method, string path, string? actor = null,
        object? body = null, string? force = null)
    {
        var request = new APIGatewayProxyRequest
        {
            HttpMethod = method, Path = path, Body = body is string raw ? raw : body == null ? null : JsonSerializer.Serialize(body),
            Headers = new Dictionary<string, string>()
        };
        if (force != null) request.QueryStringParameters = new Dictionary<string, string> { ["force"] = force };
        if (actor == null) return request;
        var group = actor switch { "C" => "Customer", "A" => "Admin", "P" => "Customer,Waiter", _ => "Waiter" };
        request.Headers["Authorization"] = "Bearer fixture-id-" + actor;
        request.RequestContext = new APIGatewayProxyRequest.ProxyRequestContext
        {
            Authorizer = new APIGatewayCustomAuthorizerContext
            {
                Claims = new Dictionary<string, string> { ["sub"] = actor, ["cognito:groups"] = group }
            }
        };
        return request;
    }

    internal async Task<APIGatewayProxyResponse> Invoke(APIGatewayProxyRequest request, string? direct = null)
    {
        writes.Clear();
        uploads.Clear();
        if (direct == null) return await function.FunctionHandler(request, Mock.Of<ILambdaContext>());
        var handler = typeof(Lambda).GetMethod(direct, [typeof(APIGatewayProxyRequest)]);
        Assert.NotNull(handler);
        return await (Task<APIGatewayProxyResponse>)handler.Invoke(function, [request])!;
    }

    internal void Effects(bool image, params string[] expected)
    {
        Assert.Null(invalidRequest);
        Assert.All(database.Invocations, call => Assert.True(call.MatchingSetup != null, call.Method.Name));
        Assert.All(objects.Invocations, call => Assert.True(call.MatchingSetup != null, call.Method.Name));
        Assert.Equal(expected.Order(), writes.Order());
        if (!image) Assert.Empty(uploads);
    }

    internal void Image(string url)
    {
        var upload = Assert.Single(uploads);
        Assert.Equal("image/png", upload.Type);
        Assert.Equal(Convert.FromBase64String(Png), upload.Bytes);
        Assert.StartsWith("assets/img/locations/", upload.Key);
        Assert.True(upload.Key.Length > "assets/img/locations/".Length);
        var address = new Uri(url);
        Assert.Equal("https", address.Scheme);
        Assert.Empty(address.Query);
        var host = address.Host;
        var path = Uri.UnescapeDataString(address.AbsolutePath);
        Assert.True((host == Bucket + ".s3.us-west-2.amazonaws.com" && path == "/" + upload.Key)
            || (host == "s3.us-west-2.amazonaws.com" && path == "/" + Bucket + "/" + upload.Key)
            || (host == Bucket + ".s3.amazonaws.com" && path == "/" + upload.Key), url);
    }
}
