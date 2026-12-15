using System.Collections;
using System.Globalization;
using System.Reflection;
using Xunit.Sdk;
using Row = System.Collections.Generic.Dictionary<string, object?>;
using static Restaurant.Tests.StorageFixture;

namespace Restaurant.Tests;

// These tests exercise the boundaries available to callers. The recorders never open a database connection.
public class StorageRepositoryTests
{
    [Theory]
    [InlineData("DATA-REPO-LOCATIONS", "Location", "Locations")]
    [InlineData("DATA-REPO-DISHES", "Dish", "Dishes")]
    [InlineData("DATA-REPO-TABLES", "Table", "Tables")]
    [InlineData("DATA-REPO-WAITERS", "Waiter", "Waiters")]
    [InlineData("DATA-REPO-RESERVATIONS", "Reservation", "Reservations")]
    [InlineData("DATA-REPO-ORDERS", "Order", "Orders")]
    [InlineData("DATA-REPO-GROUP-RESERVATIONS", "GroupReservation", "GroupReservations")]
    [InlineData("DATA-REPO-GUEST-SESSIONS", "GuestSession", "GuestSessions")]
    [InlineData("DATA-REPO-FEEDBACK", "Feedback", "Feedback")]
    [InlineData("DATA-REPO-PROFILE-IMAGES", "ProfileImage", "ProfileImages")]
    [InlineData("DATA-REPO-NOTIFICATIONS", "Notification", "Notifications")]
    [InlineData("DATA-REPO-REPORTS", "Report", "Reports")]
    [InlineData("DATA-REPO-REPORTS-HISTORY", "ReportHistory", "ReportsHistory")]
    public async Task TypedOperationsAndBindings(string id, string entity, string table)
    {
        var repo = new Contract(id, entity, table);
        var row = repo.Fixture.Record(entity);
        switch (entity)
        {
            case "Location":
                await repo.Point(row, "id");
                await repo.Save(row);
                await repo.Delete(row, "id");
                await repo.Pages("ScanAsync", row, Location("M", "Test Annex", 4, []));
                await repo.Point(row, "id", repo.Binding("SenderLocations"));
                break;
            case "Dish":
                // A specialty lookup needs only the requested ID. A separate catalog scan returns rows in scan order.
                await repo.Point(row, "id");
                await repo.Save(row);
                await repo.Delete(row, "id");
                await repo.Pages("ScanAsync", row, Dish("bowl", "Grain Bowl", 15, new Code("MainCourse", 1)));
                break;
            case "Table":
                var four = new Row(row) { ["id"] = "T4", ["tableNumber"] = 4, ["capacity"] = 4 };
                await repo.Point(four, "id");
                await repo.Save(four);
                await repo.Delete(four, "id");
                await repo.Index("ByLocationAsync", "TablesByLocation", "locationId", "L", row, four);
                break;
            case "Waiter":
                await repo.Point(row, "userId");
                await repo.Save(row);
                await repo.Delete(row, "userId");
                await repo.Index("ByLocationAsync", "WaitersByLocation", "locationId", "L", row,
                    new Row(row) { ["userId"] = "W2", ["reservations"] = Array.Empty<string>() });
                break;
            case "Reservation":
                await repo.Point(row, "id");
                await repo.Save(row);
                await repo.Delete(row, "id");
                var later = new Row(row)
                {
                    ["id"] = "R2", ["startTime"] = repo.Fixture.Start.AddDays(1),
                    ["endTime"] = repo.Fixture.Start.AddDays(1).AddMinutes(90)
                };
                await repo.Index("ByTableAsync", "ReservationsByTable", "tableId", "T4", row, later);
                await repo.Index("ByWaiterAsync", "ReservationsByWaiter", "waiterId", "W", row, later);
                await repo.Index("ByCustomerAsync", "ReservationsByCustomer", "customerId", "C", row, later);
                break;
            case "Order":
                await repo.Point(row, "orderId", sort: "customerId");
                await repo.Save(row);
                await repo.Delete(row, "orderId", "customerId");
                await repo.Index("ByCustomerAsync", "OrdersByCustomer", "customerId", "C", row,
                    new Row(row) { ["orderId"] = "O2", ["reservationId"] = "R2" });
                await repo.Index("ByReservationAsync", "OrdersByReservation", "reservationId", "R", row,
                    new Row(row) { ["orderId"] = "O3" });
                await repo.OrderLines(row);
                break;
            case "GroupReservation":
                await repo.Point(row, "groupReservationId");
                await repo.Save(row);
                await repo.Index("ByTokenAsync", "GroupsByToken", "reservationToken", "fixture-invite-G", row);
                await repo.Index("ByReservationAsync", "GroupsByReservation", "reservationId", "R", row);
                await repo.Submit(row, open: true);
                await repo.Submit(row, open: false);
                break;
            case "GuestSession":
                await repo.Point(row, "guestSessionId");
                await repo.Save(row);
                await repo.Delete(row, "guestSessionId");
                await repo.Index("ByGroupAsync", "SessionsByGroup", "groupReservationId", "G", row,
                    new Row(row)
                    {
                        ["guestSessionId"] = "K", ["guestName"] = "Guest Two",
                        ["guestSessionTokenHash"] = GuestDigest(32)
                    });
                await repo.Index("ByTokenHashAsync", "SessionsByHash", "guestSessionTokenHash", GuestDigest(0), row);
                break;
            case "Feedback":
                await repo.Reviews(row);
                break;
            case "ProfileImage":
                await repo.Point(row, "userId");
                await repo.Save(row);
                break;
            case "Notification":
                await repo.Notices(row);
                break;
            case "Report":
                await repo.Reports(row);
                break;
            case "ReportHistory":
                var sales = History(sales: true);
                Assert.NotEqual(Guid.Parse((string)row["id"]!), Guid.Parse((string)sales["id"]!));
                await repo.Save(row);
                await repo.Save(sales);
                await repo.Index("ByUserAsync", "HistoryByUser", "userId", "A", row, sales);
                break;
            default:
                throw new XunitException(id);
        }
    }

    // The proxy can implement the actual public interface without compiling a speculative copy of it.
    public class Recorder : DispatchProxy
    {
        internal Func<MethodInfo, object?[], object>? OnCall { get; set; }
        protected override object Invoke(MethodInfo? method, object?[]? args) => OnCall!(method!, args!);
    }

    private sealed record Argument(string Name, Type Type, object? Value, bool UseDefault = false);

    private sealed class Contract
    {
        private readonly string id;
        private readonly string entity;
        private readonly Type contract;
        private readonly Type entityType;
        private readonly object bindings;
        private readonly string tableName;
        internal StorageFixture Fixture { get; }

        // Distinct values expose accidental cross-function names even where physical targets coincide.
        private static readonly (string Property, string Variable, string Physical)[] Overrides =
        [
            ("ApiRegion", "REGION", "region"), ("WorkerRegion", "AwsRegion", "region"),
            ("SenderRegion", "Region", "region"),
            ("Locations", "locationsTable", "Locations"), ("Dishes", "dishesTable", "Dishes"),
            ("Tables", "tablesTable", "Tables"), ("Waiters", "WaiterListTableName", "Waiters"),
            ("Reservations", "reservationsTable", "Reservations"), ("Orders", "ordersTable", "Orders"),
            ("GroupReservations", "groupReservationsTable", "GroupReservations"),
            ("GuestSessions", "guestSessionTable", "GuestSessions"), ("Feedback", "FEEDBACK_TABLE_NAME", "Feedback"),
            ("ProfileImages", "profileImagesTable", "ProfileImages"), ("Notifications", "notificationsTable", "Notifications"),
            ("Reports", "reportsTable", "Reports"), ("ReportsHistory", "reportsHistoryTable", "ReportsHistory"),
            ("WorkerReports", "ReportsTableName", "Reports"), ("SenderReports", "ReportTableName", "Reports"),
            ("SenderLocations", "LocationTableName", "Locations"),
            ("TablesByLocation", "tableLocationIdIndex", "locationId-tableNumber-index"),
            ("WaitersByLocation", "waitersGlobalIndex", "locationId-index"),
            ("ReservationsByTable", "reservationsTableGlobalIndex", "GSI_ByTableId"),
            ("ReservationsByWaiter", "reservationsWaiterIdGlobalIndex", "GSI_WaiterId"),
            ("ReservationsByCustomer", "reservationsCustomerIdGlobalIndex", "GSI_UserId"),
            ("OrdersByReservation", "OrderIndexReservationId", "GSI_ReservationId"),
            ("FeedbackByLocation", "feedbackGlobalIndex", "locationId-createdAt-index"),
            ("NotificationsByUser", "notificationsUserIdIndex", "UserIdIndex")
        ];

        internal Contract(string id, string entity, string table)
        {
            this.id = id;
            this.entity = entity;
            Fixture = new StorageFixture(id);
            contract = Fixture.PublicType($"I{entity}Repository");
            Assert.True(contract.IsInterface, $"{id} requires a typed repository interface.");
            entityType = Fixture.PublicType(entity + "Entity");
            var constructor = Fixture.PublicType("StorageBindings").GetConstructor([typeof(IReadOnlyDictionary<string, string>)])
                ?? throw new XunitException($"{id} missing public StorageBindings dictionary constructor.");
            var config = Overrides.ToDictionary(o => o.Variable, o => $"fixture-{o.Property}-{o.Physical}", StringComparer.Ordinal);
            bindings = constructor.Invoke([config]);
            tableName = Binding(table);
            Binding("ApiRegion");
            if (entity == "Report")
            {
                Binding("SenderRegion");
                Binding("WorkerRegion");
            }
            if (entity == "Order")
            {
                var defaults = constructor.Invoke([Overrides.ToDictionary(o => o.Variable, o => o.Physical, StringComparer.Ordinal)]);
                Assert.Equal("GSI_CustomerId", Fixture.Property(defaults, "OrdersByCustomer"));
                Assert.Equal("GSI_ReservationId", Fixture.Property(defaults, "OrdersByReservation"));
            }
        }

        internal string Binding(string key)
        {
            var expected = key switch
            {
                "OrdersByCustomer" => "GSI_CustomerId",
                "GroupsByToken" => "reservationToken",
                "GroupsByReservation" => "reservationId",
                "SessionsByGroup" => "groupReservationId",
                "SessionsByHash" => "guestSessionTokenHash",
                "HistoryByUser" => "UserIdIndex",
                _ => $"fixture-{key}-{Overrides.Single(o => o.Property == key).Physical}"
            };
            Assert.Equal(expected, Fixture.Property(bindings, key));
            return expected;
        }

        private static Argument Text(string name, object? value) => new(name, typeof(string), value);
        private Argument Table(string? value = null) => Text("tableName", value ?? tableName);
        private static Argument Key(Row row, string name) => new(name, row[name]!.GetType(), row[name]);

        // Parameter names distinguish same-typed IDs. Optional consistency/condition arguments use the
        // actual interface defaults so an incorrect default cannot be hidden by the test supplying it.
        private async Task<object?> Call(string name, Type? resultType, Argument[] input,
            Func<object?[], object?> record)
        {
            var method = contract.GetMethod(name, input.Select(a => a.Type).ToArray())
                ?? throw new XunitException($"{id} missing {contract.Name}.{name}({string.Join(", ", input.Select(a => a.Name))}).");
            Assert.Equal(resultType == null ? typeof(Task) : typeof(Task<>).MakeGenericType(resultType), method.ReturnType);
            var parameters = method.GetParameters();
            for (int i = 0; i < parameters.Length; i++)
            {
                Assert.Equal(input[i].Type, parameters[i].ParameterType);
                Assert.Equal(input[i].Name, parameters[i].Name);
                if (input[i].UseDefault)
                {
                    Assert.True(parameters[i].HasDefaultValue);
                    Assert.Equal(input[i].Value, parameters[i].DefaultValue);
                }
            }

            var recorder = (Recorder)DispatchProxy.Create(contract, typeof(Recorder));
            var calls = 0;
            recorder.OnCall = (invoked, args) =>
            {
                calls++;
                Assert.Equal(method, invoked);
                Assert.Equal(input.Select(a => a.Value), args);
                var recorded = record(args);
                if (recorded is Exception error)
                    return Task.FromException(error);
                return resultType == null ? Task.CompletedTask :
                    typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, [recorded])!;
            };
            var arguments = input.Select(a => a.UseDefault ? Type.Missing : a.Value).ToArray();
            var pending = (Task)method.Invoke(recorder, arguments)!;
            Assert.Equal(1, calls);
            await pending;
            return resultType == null ? null : Fixture.Property(pending, "Result");
        }

        internal async Task Point(Row row, string hash, string? table = null, string? sort = null)
        {
            Argument[] args = sort == null ? [Table(table), Key(row, hash)] : [Table(table), Key(row, hash), Key(row, sort)];
            var found = await Call("GetAsync", entityType, args, _ => Fixture.Entity(entity, row));
            Fixture.CheckEntity(row, found!);
        }

        internal async Task Save(Row row, string? table = null, Func<object, object?>? capture = null)
        {
            var input = Fixture.Entity(entity, row);
            await Call("SaveAsync", null, [Table(table), new Argument("record", entityType, input)], args =>
            {
                Fixture.CheckEntity(row, args[1]!);
                return capture?.Invoke(args[1]!);
            });
        }

        internal async Task Delete(Row row, string hash, string? sort = null)
        {
            Argument[] args = sort == null ? [Table(), Key(row, hash)] : [Table(), Key(row, hash), Key(row, sort)];
            await Call("DeleteAsync", null, args, _ => null);
        }

        internal Task Index(string method, string index, string key, string value, Row first, Row? last = null) =>
            Pages(method, first, last, Text("indexName", Binding(index)), Text(key, value),
                new Argument("consistentRead", typeof(bool), false, UseDefault: true));

        internal async Task Pages(string method, Row first, Row? last, params Argument[] inputs)
        {
            var result = await ReadPages(method, entityType, Table(), inputs, (_, page) => page switch
            {
                0 => [Fixture.Entity(entity, first)],
                2 when last != null => [Fixture.Entity(entity, last)],
                _ => []
            });
            CheckRows(result, last == null ? [first] : [first, last]);
        }

        private void CheckRows(IReadOnlyList<object> actual, params Row[] expected)
        {
            Assert.Equal(expected.Length, actual.Count);
            for (int i = 0; i < expected.Length; i++)
                Fixture.CheckEntity(expected[i], actual[i]);
        }

        private async Task<List<object>> ReadPages(string method, Type itemType, Argument table,
            Argument[] filters, Func<object?[], int, object[]> items)
        {
            var pageType = Fixture.PublicType("StoragePage`1").MakeGenericType(itemType);
            var constructor = pageType.GetConstructor([typeof(IReadOnlyList<>).MakeGenericType(itemType), typeof(string)])
                ?? throw new XunitException($"{id} missing typed page data and continuation constructor.");
            var result = new List<object>();
            string? cursor = null;
            string?[] cursors = [null, "after-first", "after-empty", null];
            var requests = 0;
            do
            {
                var pageNumber = requests++;
                Assert.InRange(pageNumber, 0, 2);
                // Keep the optional consistency argument last and the cursor explicit on every operation.
                Argument[] args = [table, .. filters.Where(f => !f.UseDefault), Text("cursor", cursor),
                    .. filters.Where(f => f.UseDefault)];
                var response = await Call(method, pageType, args, received =>
                {
                    Assert.Equal(cursors[pageNumber], received[1 + filters.Count(f => !f.UseDefault)]);
                    var records = items(received, pageNumber);
                    if (pageNumber == 1)
                        Assert.Empty(records);
                    var data = Array.CreateInstance(itemType, records.Length);
                    records.CopyTo(data, 0);
                    return constructor.Invoke([data, cursors[pageNumber + 1]]);
                });
                var pageItems = Fixture.Property(response!, "Items");
                Assert.True(typeof(IReadOnlyList<>).MakeGenericType(itemType).IsInstanceOfType(pageItems));
                result.AddRange(((IEnumerable)pageItems).Cast<object>());
                var next = pageType.GetProperty("NextCursor") ?? throw new XunitException($"{id} missing NextCursor.");
                Assert.Equal(typeof(string), next.PropertyType);
                cursor = (string?)next.GetValue(response);
                Assert.Equal(cursors[pageNumber + 1], cursor);
            } while (cursor != null);
            Assert.Equal(3, requests);
            return result;
        }

        internal async Task OrderLines(Row order)
        {
            Row[] source =
            [
                new(order) { ["dishes"] = new[] { Line("salad", 3), Line("bowl", 5) } },
                new(order)
                {
                    ["orderId"] = "OX", ["customerId"] = "X", ["reservationId"] = "RX",
                    ["dishes"] = new[] { Line("salad", 1) }
                }
            ];
            var ids = await ReadPages("ScanDishIdsAsync", typeof(string), Table(), [], (_, page) =>
            {
                if (page == 1)
                    return [];
                var stored = Fixture.Entity(entity, source[page / 2]);
                return ((IEnumerable)Fixture.Property(stored, "Dishes")).Cast<object>()
                    .Select(item => Fixture.Property(item, "DishId")).ToArray();
            });
            Assert.Equal(new[] { "salad", "bowl", "salad" }, ids.Cast<string>());
        }

        internal async Task Submit(Row group, bool open)
        {
            var originalGroup = new Row(group);
            if (!open)
                originalGroup["status"] = new Code("Closed", 2);
            var originalOrder = Fixture.Record("Order");
            var savedGroup = Fixture.Entity(entity, originalGroup);
            var savedOrder = Fixture.Entity("Order", originalOrder);
            var proposed = Fixture.Entity("Order", Fixture.ConsolidatedOrder());
            var status = Fixture.Property(savedGroup, "Status").GetType();
            var result = await Call("SubmitAsync", typeof(bool),
            [
                Table(), Text("ordersTableName", Binding("Orders")), Key(group, "groupReservationId"),
                new Argument("order", proposed.GetType(), proposed),
                new Argument("expectedStatus", status, Enum.Parse(status, "Open"), UseDefault: true),
                new Argument("newStatus", status, Enum.Parse(status, "Submitted"), UseDefault: true)
            ], received =>
            {
                if (!Equals(Fixture.Property(savedGroup, "Status"), received[4]))
                    return false;
                savedOrder = received[3]!;
                savedGroup.GetType().GetProperty("Status")!.SetValue(savedGroup, received[5]);
                return true;
            });
            Assert.Equal(open, Assert.IsType<bool>(result));
            Fixture.CheckEntity(open ? Fixture.ConsolidatedOrder() : originalOrder, savedOrder);
            Fixture.CheckEntity(open ? new Row(group) { ["status"] = new Code("Submitted", 1) } : originalGroup, savedGroup);
        }

        internal async Task Notices(Row row)
        {
            row["isRead"] = false;
            Task SaveNotice(List<object> notices, IOException? fault) => Save(row, capture: item =>
            {
                if (fault != null)
                    return fault;
                notices.Add(item);
                return null;
            });

            var saved = new List<object>();
            await SaveNotice(saved, null);
            Fixture.CheckEntity(row, Assert.Single(saved));

            var failed = new List<object>();
            var error = new IOException("Synthetic notice storage failure");
            var observed = await Assert.ThrowsAsync<IOException>(() => SaveNotice(failed, error));
            Assert.Same(error, observed);
            Assert.Empty(failed);
            await Point(row, "id");
            await Call("MarkReadAsync", null, [Table(), Key(row, "id")], _ => null);
            await Index("UnreadByUserAsync", "NotificationsByUser", "userId", "W", row,
                new Row(row) { ["id"] = "N2", ["createdAt"] = Fixture.Now.AddMinutes(1) });
        }

        internal async Task Reviews(Row service)
        {
            var saved = new Dictionary<(string, DateTime), object>();
            object? Capture(object item)
            {
                saved.Add(((string)Fixture.Property(item, "ReservationId"), (DateTime)Fixture.Property(item, "CreatedAt")), item);
                return null;
            }
            Fixture.Now = Fixture.FeedbackTime;
            await Save(service, capture: Capture);
            Fixture.Now = Fixture.Now.AddSeconds(1);
            var cuisine = Fixture.Cuisine();
            Assert.Equal(Fixture.Now, cuisine["createdAt"]);
            await Save(cuisine, capture: Capture);
            var edited = new Row(service) { ["comment"] = "Attentive service", ["rating"] = 4 };
            await Call("EditAsync", null,
                [Table(), Key(service, "reservationId"), Key(service, "createdAt"), Key(edited, "comment"), Key(edited, "rating")],
                received =>
                {
                    var original = saved[((string)received[1]!, (DateTime)received[2]!)];
                    original.GetType().GetProperty("Comment")!.SetValue(original, received[3]);
                    original.GetType().GetProperty("Rating")!.SetValue(original, received[4]);
                    return null;
                });
            Assert.Equal(new[] { Fixture.FeedbackTime, Fixture.Now }, saved.Keys.Select(k => k.Item2).Order());
            Fixture.CheckEntity(edited, saved[("RF", Fixture.FeedbackTime)]);
            Fixture.CheckEntity(cuisine, saved[("RF", Fixture.Now)]);
            await Pages("ByReservationAsync", edited, cuisine, Text("reservationId", "RF"));
            await Index("ByLocationAndTimeAsync", "FeedbackByLocation", "locationId", "L", edited, cuisine);
        }

        internal async Task Reports(Row daily)
        {
            var worker = Binding("WorkerReports");
            await Point(daily, "waiterId", worker, "date");
            await Save(daily, worker);
            Fixture.Now = new DateTime(2030, 1, 11, 8, 0, 0, DateTimeKind.Utc);
            var friday = Fixture.Now.Date;
            foreach (var weekly in new[] { true, false })
            {
                await Period(daily, friday.AddDays(-7), friday, weekly);
                await Period(daily, friday.AddDays(-15), friday.AddDays(-8), weekly);
            }
        }

        private async Task Period(Row daily, DateTime first, DateTime last, bool weekly)
        {
            Row At(DateTime date, string waiter, string location) =>
                new(daily) { ["date"] = date, ["waiterId"] = waiter, ["locationId"] = location };
            var start = At(first, "W", "L");
            var end = At(last, "V", "M");
            Row[][] pages = [[At(first.AddDays(-1), "W", "L"), start], [], [end, At(last.AddDays(1), "W", "L")]];
            Fixture.Verify(entity, start);
            Fixture.Verify(entity, end);
            var encode = Fixture.PublicType("StorageMappings")
                .GetMethod("Timestamp", [typeof(DateTime)])?
                .CreateDelegate<Func<DateTime, string>>()
                ?? throw new XunitException($"{id} missing StorageMappings.Timestamp(DateTime).");
            var lastInstant = last.AddDays(1).AddMilliseconds(-1);
            var from = Text("fromInclusive", encode(first));
            var through = Text("throughInclusive", encode(lastInstant));

            static DateTime ReadBound(object? value, DateTime expected)
            {
                var text = Assert.IsType<string>(value);
                Assert.Equal(Timestamp(expected), text);
                return DateTime.Parse(text, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
            }

            Argument[] filters = weekly
                ? [from, through, new Argument("consistentRead", typeof(bool), true, UseDefault: true)]
                : [from, through, Text("locationId", "L")];
            var rows = await ReadPages(weekly ? "ScanWeeklyAsync" : "ScanLocationAsync", entityType,
                Table(weekly ? Binding("SenderReports") : tableName), filters, (received, page) =>
                {
                    if (weekly)
                        Assert.True(Assert.IsType<bool>(received[^1]));
                    else
                        Assert.Equal("L", received[3]);
                    var lower = ReadBound(received[1], first);
                    var upper = ReadBound(received[2], lastInstant);
                    return pages[page].Where(row =>
                    {
                        var date = Assert.IsType<DateTime>(row["date"]);
                        Assert.Equal(DateTimeKind.Utc, date.Kind);
                        return date >= lower && date <= upper
                            && (weekly || Equals(row["locationId"], received[3]));
                    }).Select(row => Fixture.Entity(entity, row)).ToArray();
                });
            CheckRows(rows, weekly ? [start, end] : [start]);
        }
    }
}
