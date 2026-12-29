using System.Diagnostics.Tracing;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.S3;
using APIHandler.Storage;
using Moq;
using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;
using static Restaurant.Tests.InventoryFixture;

namespace Restaurant.Tests;

internal sealed class AvailabilityFixture : TimeProvider
{
    private const string ByLocation = "test-tables-by-location", ByTable = "test-reservations-by-table";
    private sealed record Read(string Table, string? Index, string? Partition, string? Value);
    private static readonly Read LocationQuery = new(Tables, ByLocation, "locationId", "L");
    private static readonly Read AllTables = new(Tables, null, null, null);
    private static Read Bookings(string id) => new(Reservations, ByTable, "tableId", id);

    private readonly Dictionary<(string Table, string Id), Item> rows = [];
    private readonly Mock<IAmazonDynamoDB> database = new(MockBehavior.Strict);
    private readonly Mock<IAmazonS3> objects = new(MockBehavior.Strict);
    private readonly APIHandler.Function function;
    private readonly List<Read> reads = [];
    private readonly Dictionary<Read, Item> pending = [];
    private readonly AmazonDynamoDBException outage = new("private availability provider details");
    private Read? fault, injected;
    private Exception? recorderError;
    private int bookingNumber;

    internal bool HasReads => reads.Count != 0;

    public override DateTimeOffset GetUtcNow() => new(2030, 1, 7, 10, 0, 0, TimeSpan.Zero);

    internal AvailabilityFixture()
    {
        rows[(Locations, "L")] = StorageMappings.Encode(new LocationEntity("L", "Test Hall", "Test Hall",
            10, "0%", HallUrl, 0, Specialties));
        rows[(Locations, "M")] = StorageMappings.Encode(new LocationEntity("M", "Test Annex", "Test Annex",
            4, "0%", AnnexUrl, 0, []));
        foreach (var dish in DishFixture.Catalog)
            rows[("test-dishes", dish.Id)] = StorageMappings.Encode(dish);
        foreach (var table in new TableEntity[]
        {
            new("T1", "L", 2, 1), new("T4", "L", 4, 4), new("T5", "L", 4, 5), new("TM", "M", 4, 1)
        }) rows[(Tables, table.Id)] = StorageMappings.Encode(table);
        rows[(Waiters, "W")] = StorageMappings.Encode(new WaiterEntity("W", "L", GetUtcNow().UtcDateTime, []));
        rows[(Waiters, "V")] = StorageMappings.Encode(new WaiterEntity("V", "M", GetUtcNow().UtcDateTime, []));

        database.Setup(d => d.QueryAsync(It.IsAny<QueryRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((QueryRequest r, CancellationToken _) => Record(() => Query(r)));
        database.Setup(d => d.ScanAsync(It.IsAny<ScanRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ScanRequest r, CancellationToken _) => Record(() => Scan(r)));
        function = new(database.Object, objects.Object, new Dictionary<string, string>
        {
            ["tablesTable"] = Tables, ["tableLocationIdIndex"] = ByLocation,
            ["reservationsTable"] = Reservations, ["reservationsTableGlobalIndex"] = ByTable,
            ["locationsTable"] = Locations, ["WaiterListTableName"] = Waiters, ["dishesTable"] = "test-dishes"
        }, this);
    }

    internal void Book(string table, int hour, int minute, int state)
    {
        var id = $"booking-{table}-{++bookingNumber}";
        var waiter = table == "TM" ? "V" : "W";
        var start = new DateTime(2030, 1, 10, hour, minute, 0, DateTimeKind.Utc);
        var booking = new ReservationEntity(id, table, "C", waiter, false, start, start.AddMinutes(90),
            table == "T1" ? 1 : 3, (ReservationState)state);
        rows.Add((Reservations, id), StorageMappings.Encode(booking));
        Assert.Equal((decimal)state, Number(rows[(Reservations, id)]["status"]));
        rows[(Waiters, waiter)]["reservations"].L.Add(new AttributeValue { S = id });
    }

    internal void FailTableQuery() => fault = LocationQuery;
    internal void FailReservationQuery() => fault = Bookings("T4");

    internal void AssertFault()
    {
        Assert.NotNull(fault);
        Assert.True(reads.Contains(fault) && injected == fault,
            $"Expected attempted query and injected exception for {fault}. Recorded [{string.Join(", ", reads)}], injected {injected}.");
    }

    internal void AssertSearch(bool acrossLocations, params string[] tables)
    {
        var source = acrossLocations ? AllTables : LocationQuery;
        Assert.Contains(source, reads);
        Assert.All(reads.Where(r => r.Table == Tables), read => Assert.Equal(source, read));
        if (!acrossLocations && tables.Length == 0)
        {
            var local = rows.Where(p => p.Key.Table == Tables && Text(p.Value["locationId"]) == "L")
                .Select(p => Bookings(p.Key.Id));
            Assert.All(reads.Where(r => r.Table == Reservations), read => Assert.Contains(read, local));
        }
        foreach (var id in tables) Assert.Contains(Bookings(id), reads);
    }

    internal void AssertSlots(string id)
    {
        Assert.NotEmpty(reads);
        Assert.All(reads, read => Assert.Equal(Bookings(id), read));
    }

    // Keep assertion failures visible even when the shared exception boundary returns 500.
    private T Record<T>(Func<T> read)
    {
        lock (reads)
        {
            try { return read(); }
            catch (Exception error) when (!ReferenceEquals(error, outage))
            {
                recorderError ??= error;
                throw;
            }
        }
    }

    private QueryResponse Query(QueryRequest request)
    {
        Assert.False(request.ConsistentRead == true);
        var match = Regex.Match(request.KeyConditionExpression.Trim(), @"^(#?\w+)\s*=\s*(:\w+)$");
        Assert.True(match.Success, request.KeyConditionExpression);
        var name = match.Groups[1].Value;
        var partition = name.StartsWith('#') ? request.ExpressionAttributeNames[name] : name;
        var value = Text(request.ExpressionAttributeValues[match.Groups[2].Value]);
        var read = new Read(request.TableName, request.IndexName, partition, value);
        Assert.Equal(request.TableName == Tables ? LocationQuery : Bookings(value), read);
        reads.Add(read);
        if (read == fault)
        {
            Assert.False(request.ExclusiveStartKey is { Count: > 0 });
            injected = read;
            throw outage;
        }

        var data = rows.Where(p => p.Key.Table == read.Table && Text(p.Value[partition]) == value)
            .Select(p => p.Value);
        if (read == LocationQuery) data = data.OrderBy(row => Number(row["tableNumber"]));
        var (items, next) = Page(read, request.ExclusiveStartKey, data.ToList());
        return new QueryResponse
        {
            Items = items, Count = items.Count, LastEvaluatedKey = next, HttpStatusCode = HttpStatusCode.OK
        };
    }

    private ScanResponse Scan(ScanRequest request)
    {
        Assert.Equal(Tables, request.TableName);
        Assert.Null(request.IndexName);
        reads.Add(AllTables);
        var data = rows.Where(p => p.Key.Table == Tables).Select(p => p.Value).ToList();
        var (items, next) = Page(AllTables, request.ExclusiveStartKey, data);
        return new ScanResponse
        {
            Items = items, Count = items.Count, LastEvaluatedKey = next, HttpStatusCode = HttpStatusCode.OK
        };
    }

    // Page two is empty. T4, T5 and all blocking bookings appear only on the last page.
    private (List<Item> Items, Item? Next) Page(Read read, Item? start, List<Item> data)
    {
        var first = !pending.Remove(read, out var expected);
        if (first) Assert.False(start is { Count: > 0 });
        else
        {
            Assert.NotNull(start);
            Assert.NotNull(expected);
            Assert.Equal(expected.Keys.Order(), start.Keys.Order());
            foreach (var (key, value) in expected)
            {
                if (key == "tableNumber") Assert.Equal(Number(value), Number(start[key]));
                else Assert.Equal(Text(value), Text(start[key]));
            }
            if (Text(start["id"]) == "middle")
                return (read.Table == Tables ? data.Skip(1).ToList() : data, null);
        }

        var id = first ? read.Table == Tables ? "T1" : "first" : "middle";
        var cursor = new Item { ["id"] = new() { S = id } };
        if (read == LocationQuery)
        {
            cursor["locationId"] = new() { S = "L" };
            cursor["tableNumber"] = new() { N = first ? "1" : "3" };
        }
        if (read.Table == Reservations) cursor["tableId"] = new() { S = read.Value };
        pending.Add(read, cursor.ToDictionary(p => p.Key,
            p => new AttributeValue { S = p.Value.S, N = p.Value.N }));
        return (first && read.Table == Tables ? [data[0]] : [], cursor);
    }

    private string Snapshot() => JsonSerializer.Serialize(rows.OrderBy(p => p.Key)
        .Select(p => new { p.Key.Table, p.Key.Id, Attributes = p.Value }));

    internal async Task<APIGatewayProxyResponse> Invoke(APIGatewayProxyRequest request, bool direct = false)
    {
        var before = Snapshot();
        using var http = new OutboundHttp();
        try
        {
            if (!direct) return await function.FunctionHandler(request, Mock.Of<ILambdaContext>());
            var handler = typeof(APIHandler.Function).GetMethod("HandleAvailableTimeSlotsAsync",
                [typeof(APIGatewayProxyRequest)]);
            Assert.True(handler != null, "Missing public Function.HandleAvailableTimeSlotsAsync(APIGatewayProxyRequest).");
            return await (Task<APIGatewayProxyResponse>)handler.Invoke(function, [request])!;
        }
        finally
        {
            Assert.Null(recorderError);
            Assert.All(database.Invocations, call => Assert.NotNull(call.MatchingSetup));
            Assert.Empty(objects.Invocations);
            Assert.Equal(0, http.Requests);
            Assert.Equal(before, Snapshot());
            Assert.Empty(pending);
            if (request.Path.StartsWith("/tables/", StringComparison.Ordinal))
                Assert.All(reads, read => Assert.Equal(Reservations, read.Table));
        }
    }

    // This API has no queue or mail client. Count outgoing HTTP, including any SDK sends,
    // only in the current invocation's execution context, independent of parallel tests.
    private sealed class OutboundHttp : EventListener
    {
        private static readonly AsyncLocal<OutboundHttp?> Current = new();
        private int requests;
        internal int Requests => Volatile.Read(ref requests);
        internal OutboundHttp() => Current.Value = this;

        protected override void OnEventSourceCreated(EventSource source)
        {
            if (source.Name == "System.Net.Http") EnableEvents(source, EventLevel.Informational);
        }

        protected override void OnEventWritten(EventWrittenEventArgs data)
        {
            if (Current.Value == this && data.EventName == "RequestStart") Interlocked.Increment(ref requests);
        }

        public override void Dispose()
        {
            Current.Value = null;
            base.Dispose();
        }
    }
}
