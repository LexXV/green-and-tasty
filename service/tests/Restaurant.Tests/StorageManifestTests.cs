using System.Text.Json;

namespace Restaurant.Tests;

public class StorageManifestTests
{
    // Independent inventory from platform.md. The same index name can occur on different tables.
    private static readonly (string Id, string Table, string Hash, string? Sort)[] Tables =
    [
        ("DATA-TABLE-LOCATIONS", "Locations", "id", null),
        ("DATA-TABLE-DISHES", "Dishes", "id", null),
        ("DATA-TABLE-TABLES", "Tables", "id", null),
        ("DATA-TABLE-WAITERS", "Waiters", "userId", null),
        ("DATA-TABLE-RESERVATIONS", "Reservations", "id", null),
        ("DATA-TABLE-ORDERS", "Orders", "orderId", "customerId"),
        ("DATA-TABLE-GROUP-RESERVATIONS", "GroupReservations", "groupReservationId", null),
        ("DATA-TABLE-GUEST-SESSIONS", "GuestSessions", "guestSessionId", null),
        ("DATA-TABLE-FEEDBACK", "Feedback", "reservationId", "createdAt"),
        ("DATA-TABLE-PROFILE-IMAGES", "ProfileImages", "userId", null),
        ("DATA-TABLE-NOTIFICATIONS", "Notifications", "id", null),
        ("DATA-TABLE-REPORTS", "Reports", "waiterId", "date"),
        ("DATA-TABLE-REPORTS-HISTORY", "ReportsHistory", "id", null)
    ];

    private static readonly (string Id, string Table, string Name, string Hash, string? Sort)[] Indexes =
    [
        ("DATA-GSI-TABLES-LOCATION-NUMBER", "Tables", "locationId-tableNumber-index", "locationId", "tableNumber"),
        ("DATA-GSI-WAITERS-LOCATION", "Waiters", "locationId-index", "locationId", null),
        ("DATA-GSI-RESERVATIONS-TABLE", "Reservations", "GSI_ByTableId", "tableId", null),
        ("DATA-GSI-RESERVATIONS-WAITER", "Reservations", "GSI_WaiterId", "waiterId", null),
        ("DATA-GSI-RESERVATIONS-CUSTOMER", "Reservations", "GSI_UserId", "customerId", null),
        ("DATA-GSI-ORDERS-CUSTOMER", "Orders", "GSI_CustomerId", "customerId", null),
        ("DATA-GSI-ORDERS-RESERVATION", "Orders", "GSI_ReservationId", "reservationId", null),
        ("DATA-GSI-GROUP-RESERVATIONS-TOKEN", "GroupReservations", "reservationToken", "reservationToken", null),
        ("DATA-GSI-GROUP-RESERVATIONS-RESERVATION", "GroupReservations", "reservationId", "reservationId", null),
        ("DATA-GSI-GUEST-SESSIONS-GROUP", "GuestSessions", "groupReservationId", "groupReservationId", null),
        ("DATA-GSI-GUEST-SESSIONS-HASH", "GuestSessions", "guestSessionTokenHash", "guestSessionTokenHash", null),
        ("DATA-GSI-FEEDBACK-LOCATION-TIME", "Feedback", "locationId-createdAt-index", "locationId", "createdAt"),
        ("DATA-GSI-NOTIFICATIONS-USER", "Notifications", "UserIdIndex", "userId", null),
        ("DATA-GSI-REPORTS-HISTORY-USER", "ReportsHistory", "UserIdIndex", "userId", null)
    ];

    private static JsonElement ReadManifest(string id)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Restaurant.slnx")))
            directory = directory.Parent;

        Assert.True(directory != null, $"{id} could not locate service/Restaurant.slnx from the test output.");
        var path = Path.Combine(directory!.FullName, "deployment_resources.json");
        Assert.True(File.Exists(path), $"{id} expected 13 tables in service/deployment_resources.json. Manifest missing.");
        using var document = JsonDocument.Parse(File.ReadAllBytes(path),
            new JsonDocumentOptions { AllowDuplicateProperties = false });
        Assert.Equal(JsonValueKind.Object, document.RootElement.ValueKind);
        return document.RootElement.Clone();
    }

    private static JsonElement[] GlobalIndexes(JsonElement table) =>
        table.TryGetProperty("global_indexes", out var indexes) ? indexes.EnumerateArray().ToArray() : [];

    [Fact]
    [Trait("CaseId", "DATA-MANIFEST-SET")]
    public void ManifestContainsExactlyThePhysicalTablesAndTheirIndexes()
    {
        var root = ReadManifest("DATA-MANIFEST-SET");
        Assert.Equal(Tables.Select(t => t.Table).Order(StringComparer.Ordinal),
            root.EnumerateObject().Select(t => t.Name).Order(StringComparer.Ordinal));
        // Compare sorted sequences, retaining duplicates even if a repeated name replaces another.
        foreach (var table in root.EnumerateObject())
        {
            Assert.Equal("dynamodb_table", table.Value.GetProperty("resource_type").GetString());
            Assert.Equal(Indexes.Where(i => i.Table == table.Name).Select(i => i.Name).Order(StringComparer.Ordinal),
                GlobalIndexes(table.Value).Select(i => i.GetProperty("name").GetString()!).Order(StringComparer.Ordinal));
        }
    }

    public static IEnumerable<object[]> TableIds => Tables.Select(t => new object[] { t.Id });
    public static IEnumerable<object[]> IndexIds => Indexes.Select(i => new object[] { i.Id });

    [Theory]
    [MemberData(nameof(TableIds))]
    public void TableHasTheDeclaredKeysAndCapacity(string id)
    {
        var expected = Tables.Single(t => t.Id == id);
        var table = ReadManifest(id).GetProperty(expected.Table);
        Assert.Equal("dynamodb_table", table.GetProperty("resource_type").GetString());
        CheckKey(table, "hash_key", expected.Hash);
        CheckKey(table, "sort_key", expected.Sort);
        CheckCapacity(table, expected.Table == "GuestSessions", index: false);
        if (!Indexes.Any(i => i.Table == expected.Table))
            Assert.Empty(GlobalIndexes(table));
    }

    [Theory]
    [MemberData(nameof(IndexIds))]
    public void IndexHasTheDeclaredParentKeysProjectionAndCapacity(string id)
    {
        var expected = Indexes.Single(i => i.Id == id);
        var table = ReadManifest(id).GetProperty(expected.Table);
        var index = Assert.Single(GlobalIndexes(table), i => i.GetProperty("name").GetString() == expected.Name);
        CheckKey(index, "index_key", expected.Hash);
        CheckKey(index, "index_sort_key", expected.Sort);
        Assert.Equal("ALL", index.GetProperty("projection_type").GetString());
        CheckCapacity(table, expected.Table == "GuestSessions", index: false);
        CheckCapacity(index, expected.Table == "GuestSessions", index: true);
    }

    private static void CheckKey(JsonElement element, string prefix, string? name)
    {
        if (name == null)
        {
            Assert.False(element.TryGetProperty(prefix + "_name", out _));
            Assert.False(element.TryGetProperty(prefix + "_type", out _));
            return;
        }
        Assert.Equal(name, element.GetProperty(prefix + "_name").GetString());
        Assert.Equal(name == "tableNumber" ? "N" : "S", element.GetProperty(prefix + "_type").GetString());
    }

    private static void CheckCapacity(JsonElement declaration, bool onDemand, bool index)
    {
        // Indexes inherit billing mode. Provisioned is the default table mode.
        if (declaration.TryGetProperty("billing_mode", out var mode))
            Assert.Equal(onDemand ? "PAY_PER_REQUEST" : "PROVISIONED", mode.GetString());
        else
            Assert.False(onDemand && !index, "GuestSessions must declare PAY_PER_REQUEST.");

        foreach (var name in new[] { "read_capacity", "write_capacity" })
        {
            if (onDemand)
                Assert.False(declaration.TryGetProperty(name, out _));
            else
                Assert.Equal(1, declaration.GetProperty(name).GetInt32());
        }

        foreach (var field in declaration.EnumerateObject())
        {
            var name = field.Name.Replace("_", "").ToLowerInvariant();
            if (name.StartsWith("ttl", StringComparison.Ordinal) || name.StartsWith("timetolive", StringComparison.Ordinal)
                || name.Contains("autoscaling", StringComparison.Ordinal))
                Assert.Equal(JsonValueKind.False, field.Value.ValueKind);
        }
    }
}
