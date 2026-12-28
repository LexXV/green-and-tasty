using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using APIHandler.Storage;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Fixtures;

internal static class FixtureData
{
    private static readonly string[] Dishes = ["salad", "bowl", "platter", "ice"];

    private static readonly string[] BookingGuests = ["J", "K"];
    private static readonly string[] VisualGuests = [.. BookingGuests, "P", "Q", "U", "Y"];

    // The local J/K acceptance case alone uses known token bytes. Refuse these hashes in CLI plans and retries.
    private static readonly Dictionary<string, string> LocalHashes = BookingGuests.ToDictionary(a => a, a =>
        Convert.ToBase64String(SHA256.HashData(Enumerable.Range(a == "J" ? 0 : 32, 32).Select(n => (byte)n).ToArray())));

    private static bool ValidHash(string alias, string hash, bool local)
    {
        var bytes = Convert.FromBase64String(hash);
        if (bytes.Length != 32 || Convert.ToBase64String(bytes) != hash) return false;
        return local ? hash == LocalHashes[alias] : !LocalHashes.ContainsValue(hash);
    }

    public static Bindings Keys(string runId, string inputsHash, string fixture, DateTime setup,
        Dictionary<string, string>? hashes, bool localPreload)
    {
        List<string> aliases = ["L", .. Dishes];
        if (fixture == "m08") aliases.AddRange(["T12", "R", "G", "invite", "O", .. VisualGuests]);
        else
        {
            aliases.AddRange(["M", "TM", "T1", "T4", "T5"]);
            if (fixture == "booking") aliases.AddRange(["R", "R1", "G", "invite", .. BookingGuests]);
            else aliases.AddRange(["RF", "OF"]);
        }
        var ids = aliases.ToDictionary(a => a, a =>
            new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"{runId}/{fixture}/{a}")).AsSpan(0, 16)).ToString());
        var objects = ids.Where(p => p.Key is "L" or "M" || Dishes.Contains(p.Key)).ToDictionary(p => p.Key,
            p => $"assets/img/{(Dishes.Contains(p.Key) ? "dishes" : "locations")}/{p.Value}.png");
        string[] guests = fixture switch { "m08" => VisualGuests, "booking" => BookingGuests, _ => [] };
        var local = localPreload && fixture == "booking";
        hashes ??= guests.ToDictionary(a => a, a => local ? LocalHashes[a] :
            Convert.ToBase64String(SHA256.HashData(RandomNumberGenerator.GetBytes(32))));
        FixtureFiles.Require(guests.All(a => hashes.TryGetValue(a, out var hash) && ValidHash(a, hash, local))
            && hashes.Count == guests.Length && hashes.Values.Distinct().Count() == guests.Length,
            "Invalid guest session bindings.");
        return new(runId, inputsHash, fixture, setup, ids, objects, [], hashes);
    }

    public static byte[] GreenPng()
    {
        using var image = new Image<Rgba32>(1, 1, new Rgba32(0, 128, 0));
        using var bytes = new MemoryStream();
        image.SaveAsPng(bytes);
        return bytes.ToArray();
    }

    public static List<Row> Catalog(Inputs input, Bindings b)
    {
        var ids = b.Ids;
        var hall = ids["L"];
        var large = b.Fixture == "m08";
        var booking = b.Fixture == "booking";
        string Url(string alias) => $"https://{input.CatalogBucket}.s3.{input.Region}.amazonaws.com/{b.Objects[alias]}";
        Row Location(string alias, string address, int capacity, string[] menu) =>
            new("Locations", alias, new LocationEntity(ids[alias], address, address, capacity, "0%", Url(alias), 0, menu));
        Row Table(string alias, int number, int capacity) =>
            new("Tables", alias, new TableEntity(ids[alias], alias == "TM" ? ids["M"] : hall, capacity, number));
        Row Dish(string alias, string name, DishKind kind, int price, DishState state = DishState.Available) =>
            new("Dishes", alias, new DishEntity(ids[alias], name, name, kind, price, "100 g", "100",
                "0", "0", "0", "0", Url(alias), state, hall));

        List<Row> rows =
        [
            Location("L", "Test Hall", large ? 12 : 10, Dishes.Select(a => ids[a]).ToArray()),
            Dish("salad", "Spring Salad", DishKind.Appetizer, 12),
            Dish("bowl", "Grain Bowl", DishKind.MainCourse, 15),
            Dish("platter", "Roast Platter", DishKind.MainCourse, 25),
            Dish("ice", "Fruit Ice", DishKind.Dessert, 5, DishState.OutOfStock)
        ];
        if (large) rows.Add(Table("T12", 12, 12));
        else rows.AddRange([
            Location("M", "Test Annex", 4, []), Table("T1", 1, 2), Table("T4", 4, 4), Table("T5", 5, 4),
            Table("TM", 1, 4), new("Waiters", "V", new WaiterEntity(b.Subject("V"), ids["M"], b.SetupUtc, []))
        ]);
        string[] links = booking ? [ids["R"], ids["R1"]] : large ? [ids["R"]] : [];
        rows.Add(new("Waiters", "W", new WaiterEntity(b.Subject("W"), hall, b.SetupUtc, links)));
        if (!booking && !large) return rows;

        var start = b.SetupUtc.Date.AddDays(3).AddHours(17);
        Row Booking(string alias, string table, int seats) => new("Reservations", alias,
            new ReservationEntity(ids[alias], ids[table], b.Subject("C"), b.Subject("W"), false,
                start, start.AddMinutes(90), seats, ReservationState.Reserved));
        rows.Add(Booking("R", large ? "T12" : "T4", large ? 12 : 3));
        if (booking) rows.Add(Booking("R1", "T1", 1));
        var group = ids["G"];
        rows.Add(new("GroupReservations", "G", new GroupReservationEntity(group, ids["R"], ids["invite"], GroupState.Open)));
        rows.Add(new("GuestSessions", "owner",
            new GuestSessionEntity("owner-" + group, group, null, [], null, true, b.Subject("C"), false, null)));

        var aliases = large ? VisualGuests : BookingGuests;
        string[] names = ["Guest One", "Guest Two", "Guest Three", "Guest Four", "Guest Five", "Guest Six"];
        for (var i = 0; i < aliases.Length; i++)
        {
            var alias = aliases[i];
            rows.Add(new("GuestSessions", alias, new GuestSessionEntity(ids[alias], group, names[i],
                large ? [new DishLine(ids["salad"], 1, LineState.Pending)] : [], b.GuestHashes[alias], false, null, large,
                large ? b.SetupUtc : null)));
        }
        if (large) rows.Add(Order(b, start, false));
        return rows;
    }

    public static Row Order(Bindings b, DateTime start, bool reporting)
    {
        var alias = reporting ? "OF" : "O";
        var display = string.Create(CultureInfo.InvariantCulture, $"{start:MMM d, yyyy, h:mm tt} - {start.AddMinutes(90):h:mm tt}");
        return new("Orders", alias, new OrderEntity(b.Ids[alias], b.Subject("C"), b.Ids[reporting ? "RF" : "R"],
            "Test Hall", display, [new(b.Ids["salad"], 1, reporting ? LineState.Confirmed : LineState.Pending)],
            reporting ? OrderState.Submitted : OrderState.Created, reporting ? start : b.SetupUtc));
    }
}
