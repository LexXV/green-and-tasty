using System.Net;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using APIHandler.Storage;
using Moq;
using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;
using static Restaurant.Tests.InventoryFixture;

namespace Restaurant.Tests;

internal sealed class DishFixture : TimeProvider
{
    private const string Dishes = "test-dishes", Orders = "test-orders", Bucket = "catalog-test";
    internal static readonly DishEntity Salad = Dish("salad", "Spring Salad", DishKind.Appetizer, 12);
    internal static readonly DishEntity Bowl = Dish("bowl", "Grain Bowl", DishKind.MainCourse, 15);
    internal static readonly DishEntity Platter = Dish("platter", "Roast Platter", DishKind.MainCourse, 25);
    internal static readonly DishEntity Ice = Dish("ice", "Fruit Ice", DishKind.Dessert, 5)
        with { State = DishState.OutOfStock };
    internal static readonly DishEntity[] Catalog = [Platter, Bowl, Ice, Salad];

    private static DishEntity Dish(string id, string name, DishKind kind, int price) =>
        new(id, name, name, kind, price, "100 g", "100", "0", "0", "0", "0",
            $"https://{Bucket}.s3.us-west-2.amazonaws.com/assets/img/dishes/{id}.png", DishState.Available, "L");

    public override DateTimeOffset GetUtcNow() => new(2030, 1, 7, 10, 0, 0, TimeSpan.Zero);
    private readonly Dictionary<string, Item> dishes = Catalog.ToDictionary(d => d.Id, StorageMappings.Encode);
    private readonly Dictionary<string, Item> locations = new()
    {
        ["L"] = StorageMappings.Encode(new LocationEntity("L", "Test Hall", "Test Hall", 10, "0%", HallUrl, 0, Specialties)),
        ["M"] = StorageMappings.Encode(new LocationEntity("M", "Test Annex", "Test Annex", 4, "0%", AnnexUrl, 0, [])),
        ["G"] = StorageMappings.Encode(new LocationEntity("G", "Test Garden", "Test Garden", 8, "65%", null, 4, []))
    };
    private readonly Mock<IAmazonDynamoDB> database = new(MockBehavior.Strict);
    private readonly Mock<IAmazonS3> objects = new(MockBehavior.Strict);
    private readonly List<string> writes = [];
    private readonly List<(string Key, string Type, byte[] Bytes)> uploads = [];
    internal bool Fault { get; set; }
    internal bool FaultReached { get; private set; }
    internal int OrdersReads { get; private set; }
    internal bool AllOrdersRead { get; private set; }
    internal bool AllDishesRead { get; private set; }
    private readonly APIHandler.Function function;

    internal DishFixture()
    {
        database.Setup(d => d.GetItemAsync(It.IsAny<GetItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetItemRequest r, CancellationToken _) => new GetItemResponse
            {
                Item = Rows(r.TableName).GetValueOrDefault(Key(r.Key)), HttpStatusCode = HttpStatusCode.OK
            });
        database.Setup(d => d.PutItemAsync(It.IsAny<PutItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PutItemRequest r, CancellationToken _) =>
            {
                var id = Text(r.Item["id"]);
                writes.Add($"save {r.TableName}/{id}");
                Rows(r.TableName)[id] = r.Item;
                return new PutItemResponse { HttpStatusCode = HttpStatusCode.OK };
            });
        database.Setup(d => d.DeleteItemAsync(It.IsAny<DeleteItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DeleteItemRequest r, CancellationToken _) =>
            {
                var id = Key(r.Key);
                writes.Add($"delete {r.TableName}/{id}");
                Rows(r.TableName).Remove(id);
                return new DeleteItemResponse { HttpStatusCode = HttpStatusCode.OK };
            });
        database.Setup(d => d.ScanAsync(It.IsAny<ScanRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ScanRequest r, CancellationToken _) => Scan(r));
        objects.Setup(s => s.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PutObjectRequest r, CancellationToken _) =>
            {
                Assert.Equal(Bucket, r.BucketName);
                using var buffer = new MemoryStream();
                r.InputStream.CopyTo(buffer);
                uploads.Add((r.Key, r.ContentType, buffer.ToArray()));
                return new PutObjectResponse { HttpStatusCode = HttpStatusCode.OK };
            });
        function = new(database.Object, objects.Object, new Dictionary<string, string>
        {
            ["dishesTable"] = Dishes, ["locationsTable"] = Locations, ["ordersTable"] = Orders,
            ["imagesBucketName"] = Bucket, ["REGION"] = "us-west-2"
        }, this);
    }

    private Dictionary<string, Item> Rows(string table) => table switch
    {
        Dishes => dishes, Locations => locations, _ => throw new InvalidOperationException(table)
    };

    private static string Key(Item key)
    {
        Assert.Equal("id", Assert.Single(key).Key);
        return Text(key["id"]);
    }

    private Item Order(string id, string subject, string reservation, params DishLine[] lines) =>
        StorageMappings.Encode(new OrderEntity(id, subject, reservation, "Test Hall", "17:00–18:30",
            lines, OrderState.Created, GetUtcNow().UtcDateTime));

    private ScanResponse Scan(ScanRequest request)
    {
        var orders = request.TableName == Orders;
        if (orders) OrdersReads++;
        if (Fault && request.TableName == Dishes)
        {
            FaultReached = true;
            throw new AmazonDynamoDBException("private fixture fault");
        }
        Item[] rows = orders
            ? [Order("O", "C", "R", new("salad", 3, 0), new("bowl", 5, 0)),
               Order("OX", "X", "RX", new DishLine("salad", 1, 0))]
            : Rows(request.TableName).Values.ToArray();

        // Empty intermediate pages must not end a scan. Orders have a composite key.
        var field = orders ? "orderId" : "id";
        Item Cursor(string value)
        {
            var key = new Item { [field] = new() { S = value } };
            if (orders) key["customerId"] = new() { S = "C" };
            return key;
        }
        var start = request.ExclusiveStartKey;
        if (orders && start != null) Assert.Equal("C", Text(start["customerId"]));
        var first = Text(rows[0][field]);
        (List<Item> Items, Item? Next) page = start == null ? ([rows[0]], Cursor(first))
            : Text(start[field]) switch
            {
                "gap" => (rows.Skip(1).ToList(), null),
                var key when key == first => ([], Cursor("gap")),
                _ => throw new InvalidOperationException("Bad continuation key")
            };
        if (page.Next == null && orders) AllOrdersRead = true;
        if (page.Next == null && request.TableName == Dishes) AllDishesRead = true;
        return new ScanResponse
        {
            Items = page.Items, Count = page.Items.Count, LastEvaluatedKey = page.Next, HttpStatusCode = HttpStatusCode.OK
        };
    }

    internal async Task<APIGatewayProxyResponse> Invoke(APIGatewayProxyRequest request, string? direct = null)
    {
        writes.Clear();
        uploads.Clear();
        if (direct == null) return await function.FunctionHandler(request, Mock.Of<ILambdaContext>());
        var handler = typeof(APIHandler.Function).GetMethod(direct, [typeof(APIGatewayProxyRequest)]);
        Assert.NotNull(handler);
        return await (Task<APIGatewayProxyResponse>)handler.Invoke(function, [request])!;
    }

    internal void Effects(params string[] changes)
    {
        Assert.All(database.Invocations, call => Assert.NotNull(call.MatchingSetup));
        Assert.All(objects.Invocations, call => Assert.NotNull(call.MatchingSetup));
        Assert.Equal(changes.Order(), writes.Order());
        Assert.Empty(uploads);
    }

    internal void EditEffects(string id)
    {
        // An existing link may be kept by skipping or repeating the same location save.
        if (writes.Contains($"save {Locations}/G")) Effects($"save {Dishes}/{id}", $"save {Locations}/G");
        else Effects($"save {Dishes}/{id}");
    }

    internal void CheckImage(string id, string url)
    {
        var upload = Assert.Single(uploads);
        Assert.Equal($"assets/img/dishes/{id}.png", upload.Key);
        Assert.Equal("image/png", upload.Type);
        Assert.Equal(Convert.FromBase64String(Png), upload.Bytes);
        Assert.Contains(url, new[] { $"https://{Bucket}.s3.us-west-2.amazonaws.com/{upload.Key}",
            $"https://s3.us-west-2.amazonaws.com/{Bucket}/{upload.Key}", $"https://{Bucket}.s3.amazonaws.com/{upload.Key}" });
        uploads.Clear();
    }

    internal void Seed(DishEntity dish) => dishes[dish.Id] = StorageMappings.Encode(dish);
    internal void LinkAnnex() => locations["M"]["specialtyDishIds"] = new() { L = [new() { S = "salad" }] };
    internal void Links(string id, params string[] expected) =>
        Assert.Equal(expected, locations[id]["specialtyDishIds"].L.Select(Text));

    internal string GeneratedId => Assert.Single(dishes.Keys.Except(Specialties));
    internal void Removed(string id) => Assert.DoesNotContain(id, dishes.Keys);
    internal void Saved(DishEntity expected)
    {
        var row = dishes[expected.Id];
        var actual = StorageMappings.Decode<DishEntity>(row);
        // The public link request has no direct-location field.
        Assert.Equal(expected with { LocationId = actual.LocationId }, actual);
        Assert.Equal((int)expected.DishType, Number(row["dishType"]));
        Assert.Equal((int)expected.State, Number(row["state"]));
        Assert.Equal(expected.Price, Number(row["price"]));
    }
}
