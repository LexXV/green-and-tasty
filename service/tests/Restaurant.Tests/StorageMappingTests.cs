using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit.Sdk;
using Row = System.Collections.Generic.Dictionary<string, object?>;

namespace Restaurant.Tests;

public class StorageMappingTests
{
    [Theory]
    [InlineData("DATA-MAP-LOCATIONS", "Location")]
    [InlineData("DATA-MAP-DISHES", "Dish")]
    [InlineData("DATA-MAP-TABLES", "Table")]
    [InlineData("DATA-MAP-WAITERS", "Waiter")]
    [InlineData("DATA-MAP-RESERVATIONS", "Reservation")]
    [InlineData("DATA-MAP-ORDERS", "Order")]
    [InlineData("DATA-MAP-GROUP-RESERVATIONS", "GroupReservation")]
    [InlineData("DATA-MAP-GUEST-SESSIONS", "GuestSession")]
    [InlineData("DATA-MAP-FEEDBACK", "Feedback")]
    [InlineData("DATA-MAP-PROFILE-IMAGES", "ProfileImage")]
    [InlineData("DATA-MAP-NOTIFICATIONS", "Notification")]
    [InlineData("DATA-MAP-REPORTS", "Report")]
    [InlineData("DATA-MAP-REPORTS-HISTORY", "ReportHistory")]
    public void FullRecord(string id, string entity)
    {
        var fixture = new StorageFixture(id);
        fixture.Verify(entity, fixture.Record(entity));
        if (entity == "Feedback")
            fixture.Verify(entity, fixture.Cuisine());
    }

    [Theory]
    [InlineData("DATA-ENUM-DISH-TYPE-APPETIZER", "Dish", "dishType", "Appetizer", 0)]
    [InlineData("DATA-ENUM-DISH-TYPE-MAIN-COURSE", "Dish", "dishType", "MainCourse", 1)]
    [InlineData("DATA-ENUM-DISH-TYPE-DESSERT", "Dish", "dishType", "Dessert", 2)]
    [InlineData("DATA-ENUM-DISH-ON-STOP", "Dish", "state", "OnStop", 0)]
    [InlineData("DATA-ENUM-DISH-AVAILABLE", "Dish", "state", "Available", 1)]
    [InlineData("DATA-ENUM-DISH-OUT-OF-STOCK", "Dish", "state", "OutOfStock", 2)]
    [InlineData("DATA-ENUM-RESERVATION-RESERVED", "Reservation", "status", "Reserved", 0)]
    [InlineData("DATA-ENUM-RESERVATION-CANCELLED", "Reservation", "status", "Cancelled", 1)]
    [InlineData("DATA-ENUM-RESERVATION-IN-PROGRESS", "Reservation", "status", "InProgress", 2)]
    [InlineData("DATA-ENUM-RESERVATION-COMPLETED", "Reservation", "status", "Completed", 3)]
    [InlineData("DATA-ENUM-ORDER-CREATED", "Order", "status", "Created", 0)]
    [InlineData("DATA-ENUM-ORDER-SUBMITTED", "Order", "status", "Submitted", 1)]
    [InlineData("DATA-ENUM-ORDER-CANCELLED", "Order", "status", "Cancelled", 2)]
    [InlineData("DATA-ENUM-ORDER-SUBMITTED-BY-CUSTOMER", "Order", "status", "SubmittedByCustomer", 3)]
    [InlineData("DATA-ENUM-ORDER-ITEM-PENDING", "Order", "dishes", "Pending", 0)]
    [InlineData("DATA-ENUM-ORDER-ITEM-CONFIRMED", "Order", "dishes", "Confirmed", 1)]
    [InlineData("DATA-ENUM-ORDER-ITEM-CANCELED", "Order", "dishes", "Canceled", 2)]
    [InlineData("DATA-ENUM-GUEST-ITEM-PENDING", "GuestSession", "dishes", "Pending", 0)]
    [InlineData("DATA-ENUM-GUEST-ITEM-CONFIRMED", "GuestSession", "dishes", "Confirmed", 1)]
    [InlineData("DATA-ENUM-GUEST-ITEM-CANCELED", "GuestSession", "dishes", "Canceled", 2)]
    [InlineData("DATA-ENUM-GROUP-OPEN", "GroupReservation", "status", "Open", 0)]
    [InlineData("DATA-ENUM-GROUP-SUBMITTED", "GroupReservation", "status", "Submitted", 1)]
    [InlineData("DATA-ENUM-GROUP-CLOSED", "GroupReservation", "status", "Closed", 2)]
    [InlineData("DATA-ENUM-FEEDBACK-SERVICE", "Feedback", "type", "Service", 0)]
    [InlineData("DATA-ENUM-FEEDBACK-CUISINE", "Feedback", "type", "CuisineExperience", 1)]
    public void NumericCode(string id, string entity, string field, string name, int number)
    {
        var fixture = new StorageFixture(id);
        var record = name == "CuisineExperience" ? fixture.Cuisine() : fixture.Record(entity);
        if (entity == "Dish")
        {
            if (name == "MainCourse")
                record = StorageFixture.Dish("bowl", "Grain Bowl", 15, new Code("MainCourse", 1));
            if (name is "Dessert" or "OutOfStock")
                record = StorageFixture.Dish("ice", "Fruit Ice", 5, new Code("Dessert", 2), new Code("OutOfStock", 2));
        }
        var code = new Code(name, number);
        record[field] = field == "dishes"
            ? new[] { StorageFixture.Line("salad", entity == "Order" ? 1 : 3, code) }
            : code;
        fixture.Verify(entity, record);
    }

    [Theory]
    [InlineData("DATA-VARIANT-EMPTY-SPECIALTIES", "Location")]
    [InlineData("DATA-VARIANT-WALK-IN", "Reservation")]
    [InlineData("DATA-VARIANT-LEGACY-ORDER", "Order")]
    [InlineData("DATA-VARIANT-DISCOUNT", "Order")]
    [InlineData("DATA-VARIANT-DESSERT", "Order")]
    [InlineData("DATA-VARIANT-OWNER-MARKER", "GuestSession")]
    [InlineData("DATA-VARIANT-SUBMITTED-GUEST", "GuestSession")]
    [InlineData("DATA-VARIANT-UNREAD-NOTICE", "Notification")]
    [InlineData("DATA-VARIANT-SALES-HISTORY", "ReportHistory")]
    public void RecordVariant(string id, string entity)
    {
        var fixture = new StorageFixture(id);
        var record = fixture.Record(entity);
        switch (id)
        {
            case "DATA-VARIANT-EMPTY-SPECIALTIES":
                record = StorageFixture.Location("M", "Test Annex", 4, []);
                break;
            case "DATA-VARIANT-WALK-IN":
                record["customerId"] = new Omitted();
                record["createdByWaiter"] = true;
                break;
            case "DATA-VARIANT-LEGACY-ORDER":
                record["discountPercent"] = new Omitted(0);
                record["createdAt"] = new Omitted();
                fixture.Verify(entity, record, readOnly: true);
                return;
            case "DATA-VARIANT-DISCOUNT":
                record = fixture.ConsolidatedOrder();
                break;
            case "DATA-VARIANT-DESSERT":
                record = fixture.ConsolidatedOrder();
                record["groupBonusTier"] = "FreeDessert";
                record["discountPercent"] = 0;
                break;
            case "DATA-VARIANT-OWNER-MARKER":
                record["guestSessionId"] = "owner-G";
                record["isOwnerSession"] = true;
                record["ownerUserId"] = "C";
                record["guestName"] = new Omitted();
                record["guestSessionTokenHash"] = new Omitted();
                break;
            case "DATA-VARIANT-SUBMITTED-GUEST":
                record["isSubmitted"] = true;
                record["submittedAt"] = fixture.Start.AddHours(-27);
                record["dishes"] = new[] { StorageFixture.Line("salad", 3) };
                break;
            case "DATA-VARIANT-UNREAD-NOTICE":
                record["isRead"] = false;
                record["orderId"] = new Omitted();
                record["reservationId"] = new Omitted();
                fixture.Verify(entity, record);
                record["isRead"] = new Omitted(false);
                fixture.Verify(entity, record, readOnly: true);
                return;
            case "DATA-VARIANT-SALES-HISTORY":
                record = StorageFixture.History(sales: true);
                break;
            default:
                throw new XunitException(id);
        }
        fixture.Verify(entity, record);
    }
}

// Keep the logical value separate from its raw DynamoDB representation.
internal sealed record Code(string Name, int Number);
internal sealed record Omitted(object? Default = null);

internal sealed class StorageFixture(string caseId)
{
    internal DateTime Now { get; set; } = new(2030, 1, 7, 10, 0, 0, DateTimeKind.Utc);
    internal DateTime Start { get; } = new(2030, 1, 10, 17, 0, 0, DateTimeKind.Utc);
    internal DateTime FeedbackTime => Start.Date.AddHours(13).AddMinutes(31);

    internal static string GuestDigest(int firstByte) =>
        Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(
            Enumerable.Range(firstByte, 32).Select(n => (byte)n).ToArray()));

    internal static Row Line(string dish, int quantity, Code? state = null) => new()
    {
        ["dishId"] = dish, ["quantity"] = quantity, ["state"] = state ?? new Code("Pending", 0)
    };

    internal static Row Location(string id, string address, int capacity, string[] specialties) => new()
    {
        ["id"] = id, ["address"] = address, ["description"] = address, ["totalCapacity"] = capacity,
        ["averageOccupancy"] = "0%", ["imageUrl"] = $"https://fixtures.invalid/locations/{id}.png",
        ["rating"] = 0, ["specialtyDishIds"] = specialties
    };

    internal static Row Dish(string id, string name, int price, Code type, Code? state = null) => new()
    {
        ["id"] = id, ["name"] = name, ["description"] = name, ["dishType"] = type, ["price"] = price,
        ["weight"] = "100 g", ["calories"] = "100", ["proteins"] = "0", ["fats"] = "0",
        ["carbohydrates"] = "0", ["vitamins"] = "0", ["imageUrl"] = $"https://fixtures.invalid/dishes/{id}.png",
        ["state"] = state ?? new Code("Available", 1), ["locationId"] = "L"
    };

    internal Row Record(string entity) => entity switch
    {
        "Location" => Location("L", "Test Hall", 10, ["salad", "bowl", "platter", "ice"]),
        "Dish" => Dish("salad", "Spring Salad", 12, new Code("Appetizer", 0)),
        "Table" => new() { ["id"] = "T1", ["locationId"] = "L", ["tableNumber"] = 1, ["capacity"] = 2 },
        "Waiter" => new()
        {
            ["userId"] = "W", ["locationId"] = "L", ["createdAt"] = Now, ["reservations"] = new[] { "R", "R1" }
        },
        "Reservation" => new()
        {
            ["id"] = "R", ["tableId"] = "T4", ["customerId"] = "C", ["waiterId"] = "W",
            ["createdByWaiter"] = false, ["guestCount"] = 3, ["status"] = new Code("Reserved", 0),
            ["startTime"] = Start, ["endTime"] = Start.AddMinutes(90)
        },
        "Order" => new()
        {
            ["orderId"] = "O", ["customerId"] = "C", ["reservationId"] = "R", ["reservationAddress"] = "Test Hall",
            ["reservationTime"] = "Jan 10, 2030, 5:00 PM - 6:30 PM", ["createdAt"] = Start.AddHours(-28),
            ["status"] = new Code("Created", 0), ["groupBonusTier"] = new Omitted(), ["discountPercent"] = 0,
            ["dishes"] = new[] { Line("salad", 1), Line("bowl", 1) }
        },
        "GroupReservation" => new()
        {
            ["groupReservationId"] = "G", ["reservationId"] = "R", ["reservationToken"] = "fixture-invite-G",
            ["status"] = new Code("Open", 0)
        },
        "GuestSession" => new()
        {
            ["guestSessionId"] = "J", ["groupReservationId"] = "G", ["guestName"] = "Guest One",
            ["dishes"] = Array.Empty<Row>(), ["guestSessionTokenHash"] = GuestDigest(0),
            ["isOwnerSession"] = false, ["ownerUserId"] = new Omitted(), ["isSubmitted"] = false,
            ["submittedAt"] = new Omitted()
        },
        "Feedback" => new()
        {
            ["reservationId"] = "RF", ["locationId"] = "L", ["createdAt"] = FeedbackTime, ["userId"] = null,
            ["comment"] = "Prompt service", ["rating"] = 3, ["type"] = new Code("Service", 0)
        },
        "ProfileImage" => new() { ["userId"] = "C", ["imageKey"] = "profiles/C/fixture.png" },
        "Notification" => new()
        {
            ["id"] = "N", ["userId"] = "W", ["message"] = "Table 4, 3 guests at 17:00 UTC, 2 × Spring Salad",
            ["orderId"] = "O", ["reservationId"] = "R", ["isRead"] = true, ["createdAt"] = Now
        },
        "Report" => new()
        {
            ["waiterId"] = "W", ["date"] = Start.Date, ["locationId"] = "L", ["averageServiceRating"] = 4,
            ["minimumServiceRating"] = 4, ["averageCuisineRating"] = 5, ["minimumCuisineRating"] = 5,
            ["totalRevenue"] = 0, ["hoursWorked"] = 1.5m, ["ordersProcessed"] = 1
        },
        "ReportHistory" => History(sales: false),
        _ => throw new XunitException($"{caseId} has no fixture for {entity}.")
    };

    internal Row Cuisine()
    {
        var row = Record("Feedback");
        row["createdAt"] = FeedbackTime.AddSeconds(1);
        row["comment"] = "Seasonal menu";
        row["rating"] = 5;
        row["type"] = new Code("CuisineExperience", 1);
        return row;
    }

    internal Row ConsolidatedOrder()
    {
        var row = Record("Order");
        row["status"] = new Code("SubmittedByCustomer", 3);
        row["groupBonusTier"] = "TenPercentDiscount";
        row["discountPercent"] = 10;
        row["dishes"] = new[] { Line("salad", 8), Line("bowl", 1), Line("platter", 1) };
        return row;
    }

    internal static Row History(bool sales)
    {
        var row = new Row
        {
            ["id"] = sales ? "a7a30027-92d9-4de6-9791-59f9a01deea1" : "cdb81d26-9ea1-426f-aab9-d0fd078051ba",
            ["userId"] = "A", ["reportType"] = sales ? new Code("Sales", 1) : new Code("Service", 0),
            ["startDate"] = "2030-01-04", ["endDate"] = "2030-01-11", ["locationId"] = "L",
            ["locationName"] = "Test Hall", ["totalOrders"] = 4
        };
        var variant = sales
            ? new Row
            {
                ["avgCuisineFeedback"] = 4, ["minCuisineFeedback"] = 2, ["revenue"] = 60,
                ["deltaAvgCuisineFeedback"] = 0, ["deltaRevenue"] = 50
            }
            : new Row
            {
                ["waiterId"] = "W", ["waiterName"] = "Staff", ["waiterEmail"] = "w@fixtures.invalid",
                ["workingHours"] = 5, ["avgServiceFeedback"] = 3, ["minServiceFeedback"] = 1,
                ["deltaAvgServiceFeedback"] = 75, ["deltaTotalOrders"] = 200
            };
        foreach (var field in variant)
            row.Add(field.Key, field.Value);
        return row;
    }

    // The test project intentionally has no compile-time dependency on the future storage assembly surface.
    internal Type PublicType(string name) =>
        typeof(APIHandler.Function).Assembly.ExportedTypes.SingleOrDefault(t => t.Name == name)
        ?? throw new XunitException($"{caseId} missing public storage type {name} in APIHandler.");

    internal object Property(object target, string name) =>
        PropertyInfoFor(target.GetType(), name).GetValue(target)
        ?? throw new XunitException($"{caseId} unexpectedly null {target.GetType().Name}.{name}.");

    private PropertyInfo PropertyInfoFor(Type type, string name) =>
        type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
        ?? throw new XunitException($"{caseId} missing public member {type.Name}.{name}.");

    private static readonly JsonSerializerOptions FixtureOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private static object? Logical(object? value) => value switch
    {
        Code code => code.Name,
        Omitted absent => absent.Default,
        Row row => row.ToDictionary(pair => pair.Key, pair => Logical(pair.Value)),
        Row[] items => items.Select(Logical).ToArray(),
        _ => value
    };

    internal object Entity(string name, Row values)
    {
        var type = PublicType(name + "Entity");
        var result = JsonSerializer.SerializeToElement(Logical(values), FixtureOptions).Deserialize(type, FixtureOptions)!;
        CheckEntity(values, result);
        return result;
    }

    internal void CheckEntity(Row expected, object actual)
    {
        foreach (var (name, value) in expected)
        {
            var property = PropertyInfoFor(actual.GetType(), char.ToUpperInvariant(name[0]) + name[1..]);
            var observed = property.GetValue(actual);
            switch (value is Omitted absent ? absent.Default : value)
            {
                case null:
                    Assert.Null(observed);
                    break;
                case Code code:
                    Assert.Equal(code.Name, Assert.IsAssignableFrom<Enum>(observed).ToString());
                    break;
                case DateTime time:
                    var instant = Assert.IsType<DateTime>(observed);
                    Assert.Equal(DateTimeKind.Utc, instant.Kind);
                    Assert.Equal(time, instant);
                    break;
                case Row[] lines:
                    var actualLines = Assert.IsAssignableFrom<IEnumerable>(observed).Cast<object>().ToArray();
                    Assert.Equal(lines.Length, actualLines.Length);
                    for (int i = 0; i < lines.Length; i++)
                        CheckEntity(lines[i], actualLines[i]);
                    break;
                case string[] ids:
                    Assert.Equal(ids, Assert.IsAssignableFrom<IEnumerable<string>>(observed));
                    break;
                case int or decimal:
                    Assert.True(observed is int or long or double or decimal or float, $"{caseId} {name} must be numeric.");
                    Assert.Equal(Convert.ToDecimal(value is Omitted missing ? missing.Default : value),
                        Convert.ToDecimal(observed));
                    break;
                default:
                    Assert.Equal(value is Omitted missingField ? missingField.Default : value, observed);
                    break;
            }
        }
    }

    private static Type SdkType(string name) =>
        Type.GetType($"Amazon.DynamoDBv2.{name}, AWSSDK.DynamoDBv2", throwOnError: true)!;

    // Use the SDK's own DateTime conversion on a fixed UTC value, independently of StorageMappings.
    internal static string Timestamp(DateTime utc)
    {
        Assert.Equal(DateTimeKind.Utc, utc.Kind);
        var entry = SdkType("DocumentModel.DynamoDBEntry");
        var convert = entry.GetMethod("op_Implicit", [typeof(DateTime)])!;
        return (string)entry.GetMethod("AsString", Type.EmptyTypes)!.Invoke(convert.Invoke(null, [utc]), null)!;
    }

    private static Type AttributeType => SdkType("Model.AttributeValue");
    private static Type MapType => typeof(Dictionary<,>).MakeGenericType(typeof(string), AttributeType);

    private static (string Kind, object Value) Raw(object? value) => value switch
    {
        null => ("NULL", true),
        string text => ("S", text),
        DateTime time => ("S", Timestamp(time)),
        bool flag => ("BOOL", flag),
        Code code => ("N", code.Number.ToString(CultureInfo.InvariantCulture)),
        int or decimal => ("N", Convert.ToString(value, CultureInfo.InvariantCulture)!),
        Row row => ("M", row),
        Array list => ("L", list),
        _ => throw new XunitException($"Unsupported fixture field {value.GetType()}.")
    };

    private IDictionary RawMap(Row row)
    {
        var result = (IDictionary)Activator.CreateInstance(MapType)!;
        foreach (var (key, value) in row)
            if (value is not Omitted)
                result.Add(key, Attribute(value));
        return result;
    }

    private object Attribute(object? field)
    {
        var (kind, value) = Raw(field);
        if (value is Row row)
            value = RawMap(row);
        else if (value is Array sequence)
        {
            var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(AttributeType))!;
            foreach (var item in sequence)
                list.Add(Attribute(item));
            value = list;
        }
        var result = Activator.CreateInstance(AttributeType)!;
        PropertyInfoFor(AttributeType, kind).SetValue(result, value);
        return result;
    }

    private void CheckMap(Row expected, IDictionary actual)
    {
        Assert.Equal(expected.Where(p => p.Value is not Omitted).Select(p => p.Key).Order(StringComparer.Ordinal),
            actual.Keys.Cast<string>().Order(StringComparer.Ordinal));
        foreach (var (key, field) in expected)
            if (field is not Omitted)
                CheckAttribute(field, actual[key]!);
    }

    private void CheckAttribute(object? expected, object actual)
    {
        Assert.Equal(AttributeType, actual.GetType());
        var (kind, value) = Raw(expected);
        // A non-null false BOOL and an explicitly empty list are both meaningful attribute values.
        foreach (var other in new[] { "S", "N", "BOOL", "NULL", "L", "M", "B", "SS", "NS", "BS" })
            if (other != kind)
                Assert.Null(PropertyInfoFor(AttributeType, other).GetValue(actual));
        var observed = Property(actual, kind);
        switch (value)
        {
            case Row row:
                CheckMap(row, Assert.IsAssignableFrom<IDictionary>(observed));
                break;
            case Array sequence:
                var list = Assert.IsAssignableFrom<IList>(observed);
                Assert.Equal(sequence.Length, list.Count);
                for (int i = 0; i < sequence.Length; i++)
                    CheckAttribute(sequence.GetValue(i), list[i]!);
                break;
            default:
                Assert.Equal(value, observed);
                break;
        }
    }

    internal void Verify(string name, Row row, bool readOnly = false)
    {
        var mappings = PublicType("StorageMappings");
        var entityType = PublicType(name + "Entity");
        MethodInfo Mapper(string method, Type input, Type output) =>
            mappings.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(m => m.Name == method && m.IsGenericMethodDefinition && m.GetGenericArguments().Length == 1)
                .Select(m => m.MakeGenericMethod(entityType))
                .SingleOrDefault(m => m.ReturnType == output && m.GetParameters() is [var p] && p.ParameterType == input)
            ?? throw new XunitException($"{caseId} missing public {mappings.Name}.{method}<{entityType.Name}>.");

        if (!readOnly)
        {
            var encoded = Mapper("Encode", entityType, MapType).Invoke(null, [Entity(name, row)]);
            CheckMap(row, Assert.IsAssignableFrom<IDictionary>(encoded));
        }
        // Construct a second input from the packet. Never decode the result of the encoder under test.
        var decoded = Mapper("Decode", MapType, entityType).Invoke(null, [RawMap(row)]);
        Assert.NotNull(decoded);
        CheckEntity(row, decoded!);
        if (name == "ReportHistory")
        {
            string[] excluded = row["reportType"] is Code { Number: 0 }
                ? ["AvgCuisineFeedback", "MinCuisineFeedback", "Revenue",
                   "DeltaAvgCuisineFeedback", "DeltaRevenue"]
                : ["WaiterId", "WaiterName", "WaiterEmail", "WorkingHours",
                   "AvgServiceFeedback", "MinServiceFeedback",
                   "DeltaAvgServiceFeedback", "DeltaTotalOrders"];
            var type = decoded!.GetType();
            foreach (var member in excluded)
            {
                var property = type.GetProperty(member, BindingFlags.Public | BindingFlags.Instance);
                if (property?.GetValue(decoded) is not null)
                    throw new XunitException($"{caseId} decoded unexpected {type.Name}.{member}.");
            }
        }
    }
}
