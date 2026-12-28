using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Amazon.CognitoIdentityProvider;
using APIHandler.Storage;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using static Restaurant.Tests.FixtureLoaderStore;

namespace Restaurant.Tests;

public sealed class FixtureLoaderTests : IDisposable
{
    private readonly FixtureLoaderStore store = new();
    public void Dispose() => store.Dispose();

    [Fact(DisplayName = "DATA-M3F-INPUT")]
    public async Task InvalidCommandInputsAndAbsentPassword()
    {
        await store.Run("plan", reject: true, extra: ["--scenario", "single-visit"]);
        await store.Run("plan", reject: true, extra: ["--scenario", "friday", "--as-of", "not-a-date"]);
        await store.Run("apply", reject: true);
        await store.Run("plan");
        store.MissingPassword = "PWD_A";
        await store.Run("apply", reject: true);
        File.WriteAllText(store.Inputs, "{}");
        await store.Run("plan", reject: true);
    }

    [Fact(DisplayName = "DATA-M3F-TARGET")]
    public async Task TargetCheckedBeforePlanningAndAgainBeforeWriting()
    {
        foreach (Action<FixtureLoaderStore> mismatch in new Action<FixtureLoaderStore>[]
        {
            s => s.Caller = "111111111111", s => s.CallerRegion = "us-east-1",
            s => s.PoolOwner = "111111111111", s => s.BucketOwner = "111111111111", s => s.BucketRegion = "us-east-1"
        })
        {
            using var s = new FixtureLoaderStore();
            await s.Run("plan");
            Assert.Contains("pool", s.Reads);
            Assert.Contains("bucket", s.Reads);
            mismatch(s);
            await s.Run("apply", reject: true);
            await s.Run("plan", reject: true);
        }
    }

    private static void ContainsAll(string text, params string[] expected)
    {
        foreach (var value in expected) Assert.Contains(value, text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "DATA-M3F-PLAN")]
    public async Task EmptyPlanIsPrivateAndPredictsRealKeys()
    {
        await store.Run("plan");
        var plan = File.ReadAllText(store.Plan);
        ContainsAll(plan, Account, Region, Pool, Bucket, "load-one", "2030-01-07T10:00:00", "create",
            "Customer", "Admin", "Waiter", "assets/img/locations/", "assets/img/dishes/", "Tables", "Waiters");
        Assert.Matches("[0-9a-fA-F]{64}", plan);
        store.Now = Start.AddHours(1);
        await store.Run("apply");
        foreach (var key in store.Images.Keys.Concat(store.Rows("Tables").Keys)) Assert.Contains(key, plan);
        foreach (var bytes in store.Images.Values) ContainsAll(plan, Convert.ToHexString(SHA256.HashData(bytes)));
        Assert.All(store.All<WaiterEntity>("Waiters"), w => Assert.Equal(Start, w.CreatedAt));
    }

    [Fact(DisplayName = "DATA-M3F-ALTERED")]
    public async Task RejectDifferentProposalOrInputs()
    {
        await store.Run("plan");
        var original = File.ReadAllText(store.Plan);
        var altered = original.Replace("assets/img/dishes/", "assets/img/other/");
        Assert.NotEqual(original, altered);
        File.WriteAllText(store.Plan, altered);
        await store.Run("apply", reject: true);
        File.WriteAllText(store.Plan, original);
        File.WriteAllText(store.Inputs, File.ReadAllText(store.Inputs).Replace(Email("W"), "new@example.com"));
        await store.Run("apply", reject: true);
    }

    [Fact(DisplayName = "DATA-M3F-DRIFT")]
    public async Task RecheckEvenWhenCreateBecomesReuse()
    {
        await store.Run("plan");
        store.Groups.Add("Admin");
        await store.Run("apply", reject: true);
    }

    [Fact(DisplayName = "DATA-M3F-BINDINGS")]
    public async Task RequireMatchingBindings()
    {
        await store.Run("verify", reject: true);
        store.Scenario = "multi-day";
        await store.Run("plan", reject: true);
        store.Scenario = null;
        await store.Load();
        var original = File.ReadAllText(store.Bindings);
        foreach (var old in new[] { "load-one", store.Id("T1"), Subject("A") })
        {
            File.WriteAllText(store.Bindings, original.Replace(old, "foreign"));
            await store.Run("verify", reject: true);
            store.Scenario = "multi-day";
            await store.Run("plan", reject: true);
            store.Scenario = null;
        }
    }

    [Fact(DisplayName = "ACCT-M3F-EMAIL")]
    public async Task SignInRulesApply()
    {
        var original = File.ReadAllText(store.Inputs);
        foreach (var email in new[] { "user@example.long", "no-domain", new string('a', 243) + "@example.com" })
        {
            File.WriteAllText(store.Inputs, original.Replace(Email("X"), email));
            await store.Run("plan", reject: true);
        }
    }

    [Fact(DisplayName = "ACCT-M3F-CREATE")]
    public async Task CreateFiveUsersAndThreeGroups()
    {
        await store.Load();
        Assert.Equal(["Admin", "Customer", "Waiter"], store.Groups.Order().ToArray());
        Assert.Equal(5, store.Users.Count);
        foreach (var alias in Aliases)
        {
            var email = Email(alias);
            var user = store.Users[email];
            Assert.Equal(Subject(alias), store.Binding("subjects", alias));
            Assert.Equal(email, Attribute(user, "email"));
            Assert.Matches("^[A-Za-z'-]{2,50}$", Attribute(user, "given_name"));
            Assert.Matches("^[A-Za-z'-]{2,50}$", Attribute(user, "family_name"));
            if (alias == "W") Assert.Equal("Staff", Attribute(user, "given_name"));
            Assert.Equal(UserStatusType.CONFIRMED, user.UserStatus);
            Assert.Single(store.Writes, w => w == "password:" + email);
            Assert.Equal(alias switch { "W" or "V" => "Waiter", "A" => "Admin", _ => "Customer" },
                Assert.Single(store.Memberships[email]));
        }
    }

    [Fact(DisplayName = "ACCT-M3F-VERIFY")]
    public async Task VerifyReadsEveryUserAndMembership()
    {
        await store.Load();
        await store.Run("verify");
        foreach (var alias in Aliases)
        {
            Assert.Contains("user:" + Email(alias), store.Reads);
            Assert.Contains("groups:" + Email(alias), store.Reads);
        }
    }

    [Fact(DisplayName = "ACCT-M3F-MISMATCH")]
    public async Task RejectIdentityMismatch()
    {
        await store.Load();
        var waiter = store.Users[Email("W")];
        foreach (var attribute in waiter.Attributes.Where(a => a.Name is "given_name" or "family_name" or "email" or "sub"))
        {
            var value = attribute.Value;
            attribute.Value = "wrong";
            await store.Run("verify", reject: true);
            attribute.Value = value;
        }
        waiter.UserStatus = UserStatusType.FORCE_CHANGE_PASSWORD;
        await store.Run("verify", reject: true);
        waiter.UserStatus = UserStatusType.CONFIRMED;
        store.Memberships[Email("W")].Clear();
        await store.Run("verify", reject: true);
    }

    [Fact(DisplayName = "ACCT-M3F-UNKNOWN")]
    public async Task UnknownSubjectsAreNeverAdopted()
    {
        await store.Load();
        var original = File.ReadAllText(store.Bindings);
        var binding = Json(store.Bindings);
        binding["subjects"]!.AsObject().Remove("C");
        File.WriteAllText(store.Bindings, binding.ToJsonString());
        await store.Run("plan", reject: true);
        File.WriteAllText(store.Bindings, original);
        store.Users[Email("C")].Attributes.Single(a => a.Name == "sub").Value = "stranger";
        await store.Run("plan", reject: true);
    }

    [Fact(DisplayName = "ACCT-M3F-RESUME")]
    public async Task CompleteOnlyOutstandingPasswordsAfterInterruption()
    {
        await store.Run("plan");
        store.FailPassword = "W";
        await store.Run("apply", reject: true, partial: true);
        Assert.Equal(Subject("W"), store.Binding("subjects", "W"));
        Assert.Equal(UserStatusType.FORCE_CHANGE_PASSWORD, store.Users[Email("W")].UserStatus);
        var confirmed = store.Users.Values.Where(u => u.UserStatus == UserStatusType.CONFIRMED)
            .Select(u => Attribute(u, "email")).ToArray();
        store.FailPassword = null;
        store.Now = Start.AddHours(1);
        await store.Load();
        Assert.Contains("password:" + Email("W"), store.Writes);
        foreach (var email in confirmed) Assert.DoesNotContain("password:" + email, store.Writes);
        Assert.Equal(5, store.Users.Count);
        Assert.All(store.Users.Values, user => Assert.Equal(UserStatusType.CONFIRMED, user.UserStatus));
        await store.Run("verify");
    }

    private string CheckImage(string folder, string alias)
    {
        var key = $"assets/img/{folder}/{store.Id(alias)}.png";
        Assert.Equal(key, store.Binding("objects", alias));
        var bytes = store.Images[key];
        Assert.Equal("PNG", Image.DetectFormat(bytes).Name);
        using var image = Image.Load<Rgba32>(bytes);
        var pixel = image[0, 0];
        Assert.True(pixel.G > pixel.R && pixel.G > pixel.B && pixel.A == 255);
        for (var y = 0; y < image.Height; y++)
            for (var x = 0; x < image.Width; x++)
                Assert.Equal(pixel, image[x, y]);
        return $"https://{Bucket}.s3.{Region}.amazonaws.com/{key}";
    }

    [Fact(DisplayName = "DATA-M3F-LOAD")]
    public async Task StoreExactCatalogAndAssignments()
    {
        await store.Load();
        Assert.Equal(6, store.Images.Count);
        Assert.Equal(12, store.Tables.Values.Sum(rows => rows.Count));
        var hall = store.Id("L");
        foreach (var (alias, address, capacity) in new[] { ("L", "Test Hall", 10), ("M", "Test Annex", 4) })
        {
            var location = StorageMappings.Decode<LocationEntity>(store.Rows("Locations")[store.Id(alias)]);
            Assert.Equal((address, address, capacity, "0%", 0m, CheckImage("locations", alias)),
                (location.Address, location.Description, location.TotalCapacity, location.AverageOccupancy,
                    location.Rating, location.ImageUrl));
            Assert.Equal(alias == "L" ? new[] { "salad", "bowl", "platter", "ice" }.Select(store.Id) : [],
                location.SpecialtyDishIds);
        }
        foreach (var (alias, name, kind, price, state) in new[]
        {
            ("salad", "Spring Salad", 0, 12, 1), ("bowl", "Grain Bowl", 1, 15, 1),
            ("platter", "Roast Platter", 1, 25, 1), ("ice", "Fruit Ice", 2, 5, 2)
        })
        {
            Assert.Equal(new DishEntity(store.Id(alias), name, name, (DishKind)kind, price, "100 g", "100",
                "0", "0", "0", "0", CheckImage("dishes", alias), (DishState)state, hall),
                StorageMappings.Decode<DishEntity>(store.Rows("Dishes")[store.Id(alias)]));
        }
        foreach (var (alias, number, capacity) in new[] { ("T1", 1, 2), ("T4", 4, 4), ("T5", 5, 4), ("TM", 1, 4) })
            Assert.Equal(new TableEntity(store.Id(alias), alias == "TM" ? store.Id("M") : hall, capacity, number),
                StorageMappings.Decode<TableEntity>(store.Rows("Tables")[store.Id(alias)]));
        foreach (var (alias, location) in new[] { ("W", "L"), ("V", "M") })
        {
            var waiter = store.Rows("Waiters")[Subject(alias)];
            Assert.Equal(store.Id(location), waiter["locationId"].S);
            Assert.Equal(StorageMappings.Timestamp(Start), waiter["createdAt"].S);
            Assert.Empty(waiter["reservations"].L);
        }
    }

    [Fact(DisplayName = "DATA-M3F-VERIFY")]
    public async Task VerifyObjectsAndBothReadPaths()
    {
        await store.Load();
        await store.Run("verify");
        foreach (var key in store.Images.Keys) Assert.Contains("object:" + key, store.Reads);
        foreach (var (table, rows) in store.Tables)
            foreach (var key in rows.Keys) Assert.Contains(table + ":" + key, store.Reads);
        foreach (var location in new[] { store.Id("L"), store.Id("M") })
        {
            Assert.Contains("locationId-index:" + location, store.Reads);
            Assert.Contains("locationId-tableNumber-index:" + location, store.Reads);
        }
    }

    [Fact(DisplayName = "DATA-M3F-READBACK")]
    public async Task ReadbackChecksBytesFieldsAndLinks()
    {
        await store.Load();
        var image = store.Images.Values.First();
        image[^1] ^= 1;
        await store.Run("verify", reject: true);
        image[^1] ^= 1;
        var capacity = store.Rows("Tables")[store.Id("T4")]["capacity"];
        capacity.N = "9";
        await store.Run("verify", reject: true);
        capacity.N = "4";
        store.Rows("Locations")[store.Id("L")]["specialtyDishIds"].L.RemoveAt(0);
        await store.Run("verify", reject: true);
    }

    [Fact(DisplayName = "DATA-M3F-INDEX")]
    public async Task EventuallyConsistentIndex()
    {
        await store.Load();
        store.IndexLag = TimeSpan.FromSeconds(4);
        await store.Run("verify");
        Assert.InRange(store.Waited.TotalSeconds, 4, 60);
        store.Seed("Tables", new TableEntity("unexpected", store.Id("M"), 9, 99));
        await store.Run("verify", reject: true);
    }

    [Fact(DisplayName = "DATA-M3F-TIMEOUT")]
    public async Task MissingIndexTimesOut()
    {
        await store.Load();
        store.IndexLag = TimeSpan.FromMinutes(2);
        await store.Run("verify", reject: true);
        Assert.Equal(TimeSpan.FromSeconds(60), store.Waited);
        Assert.Matches("(?i)time(d?\\s*)out", store.Output);
    }

    [Fact(DisplayName = "DATA-M3F-REUSE")]
    public async Task MatchingBaseIsReusedWithoutReplacingOtherData()
    {
        await store.Load();
        store.Seed("Reservations", new ReservationEntity("existing", store.Id("T4"), Subject("C"), Subject("W"),
            false, Start, Start.AddMinutes(90), 3, 0));
        store.Rows("Waiters")[Subject("W")]["reservations"].L.Add(new() { S = "existing" });
        store.Seed("Orders", new OrderEntity("existing-order", Subject("C"), "existing", "Test Hall", "range", [], 0, Start));
        store.Seed("Reports", Weekly()[0]);
        store.MissingPassword = "PWD_X";
        store.Now = Start.AddDays(1);
        await store.Load();
        Assert.Empty(store.Writes);
        ContainsAll(File.ReadAllText(store.Plan), "reuse");
        Assert.Equal("existing", Assert.Single(store.Rows("Waiters")[Subject("W")]["reservations"].L).S);
        Assert.Single(store.Rows("Orders"));
        Assert.Single(store.Rows("Reports"));
        Assert.Single(store.Rows("Reservations"));
        await store.Run("verify");
    }

    [Theory]
    [InlineData("DATA-M3F-OBJECT")]
    [InlineData("DATA-M3F-ROW")]
    public async Task ConflictsBlockWrites(string id)
    {
        await store.Load();
        if (id.EndsWith("OBJECT")) store.Images.Values.First()[^1] ^= 1;
        else store.Rows("Dishes")[store.Id("ice")]["price"].N = "6";
        await store.Run("plan", reject: true);
        ContainsAll(File.ReadAllText(store.Plan), "conflict");
        await store.Run("apply", reject: true);
    }

    [Theory]
    [InlineData("DATA-M3F-BOOKING", "booking")]
    [InlineData("DATA-M3F-M08", "m08")]
    public async Task IndependentBookingCopies(string id, string fixture)
    {
        var visual = id.EndsWith("M08");
        store.Fixture = fixture;
        store.LocalPreload = !visual;
        await store.Load();
        var start = Start.Date.AddDays(3).AddHours(17);
        var bookings = store.All<ReservationEntity>("Reservations");
        Assert.Equal(visual ? 1 : 2, bookings.Length);
        var groupBooking = Assert.Single(bookings, b => b.GuestCount == (visual ? 12 : 3));
        if (visual)
        {
            var table = Assert.Single(store.All<TableEntity>("Tables"), t => t.LocationId == store.Id("L"));
            Assert.Equal((12, table.Id), (table.Capacity, groupBooking.TableId));
        }
        else
        {
            Assert.Equal(store.Id("T4"), groupBooking.TableId);
            Assert.Equal(store.Id("T1"), Assert.Single(bookings, b => b.GuestCount == 1).TableId);
            Assert.Empty(store.Rows("Orders"));
        }
        foreach (var b in bookings)
        {
            Assert.Equal(new ReservationEntity(b.Id, b.TableId, Subject("C"), Subject("W"), false,
                start, start.AddMinutes(90), b.GuestCount, 0), b);
            Assert.Single(store.Rows("Waiters")[Subject("W")]["reservations"].L, r => r.S == b.Id);
        }
        var group = Assert.Single(store.All<GroupReservationEntity>("GroupReservations"));
        Assert.Equal(groupBooking.Id, group.ReservationId);
        Assert.Equal(0, (int)group.Status);
        Assert.False(string.IsNullOrWhiteSpace(group.ReservationToken));
        var sessions = store.All<GuestSessionEntity>("GuestSessions");
        Assert.All(sessions, s => Assert.Equal(group.GroupReservationId, s.GroupReservationId));
        var owner = Assert.Single(sessions, s => s.IsOwnerSession);
        Assert.Equal("owner-" + group.GroupReservationId, owner.GuestSessionId);
        Assert.Equal(Subject("C"), owner.OwnerUserId);
        Assert.Empty(owner.Dishes);
        Assert.False(store.Rows("GuestSessions")[owner.GuestSessionId].ContainsKey("guestSessionTokenHash"));
        var guests = sessions.Where(s => !s.IsOwnerSession).ToArray();
        Assert.Equal(visual ? 6 : 2, guests.Length);
        Assert.Equal(guests.Length, guests.Select(g => g.GuestSessionTokenHash).Distinct().Count());
        Assert.Equal(guests.Length, guests.Select(g => g.GuestName).Distinct().Count());
        foreach (var guest in guests)
        {
            Assert.False(string.IsNullOrWhiteSpace(guest.GuestName));
            Assert.Equal(32, Convert.FromBase64String(guest.GuestSessionTokenHash!).Length);
            Assert.Equal(visual, guest.IsSubmitted);
            if (visual)
            {
                Assert.Equal(Start, guest.SubmittedAt);
                Assert.Equal((store.Id("salad"), 1), (Assert.Single(guest.Dishes).DishId, guest.Dishes[0].Quantity));
            }
            else
            {
                var offset = guest.GuestName switch { "Guest One" => 0, "Guest Two" => 32, _ => throw new InvalidDataException() };
                var token = Enumerable.Range(offset, 32).Select(n => (byte)n).ToArray();
                Assert.Equal(Convert.ToBase64String(SHA256.HashData(token)), guest.GuestSessionTokenHash);
                Assert.DoesNotContain(Convert.ToBase64String(token), store.Files);
                Assert.Null(guest.SubmittedAt);
                Assert.Empty(guest.Dishes);
            }
        }
        if (visual)
        {
            var order = Assert.Single(store.All<OrderEntity>("Orders"));
            Assert.Equal((groupBooking.Id, Subject("C"), (int)OrderState.Created, Start),
                (order.ReservationId, order.CustomerId, (int)order.Status, order.CreatedAt!.Value));
            Assert.Equal(new DishLine(store.Id("salad"), 1, 0), Assert.Single(order.Dishes));
        }
        await store.Run("verify");
    }

    [Fact(DisplayName = "DATA-M3F-BOOKING default guest credentials")]
    public async Task DefaultBookingUsesFreshPrivateGuestHashes()
    {
        var allRuns = new HashSet<string>();
        var localHashes = new[] { 0, 32 }.Select(offset => Convert.ToBase64String(
            SHA256.HashData(Enumerable.Range(offset, 32).Select(n => (byte)n).ToArray()))).ToArray();
        for (var run = 0; run < 2; run++)
        {
            using var s = new FixtureLoaderStore { Fixture = "booking" };
            await s.Run("plan");
            var plan = Json(s.Plan);
            var output = s.Output;
            await s.Run("apply");
            output += s.Output;
            var hashes = new HashSet<string>();
            foreach (var alias in new[] { "J", "K" })
            {
                var row = s.Rows("GuestSessions")[s.Id(alias)];
                var hash = row["guestSessionTokenHash"].S;
                Assert.DoesNotContain(hash, localHashes);
                Assert.Equal(32, Convert.FromBase64String(hash).Length);
                Assert.True(allRuns.Add(hash), "Guest hashes must be unique across guests and independent runs.");
                Assert.Equal(hash, plan["guestHashes"]![alias]!.GetValue<string>());
                Assert.Equal(hash, s.Binding("guestHashes", alias));
                Assert.False(row.ContainsKey("guestSessionToken"));
                hashes.Add(hash);
            }
            await s.Run("verify");
            output += s.Output;
            // Only the two SHA-256 values may appear as Base64 of 32 bytes.
            foreach (Match value in Regex.Matches(Regex.Unescape(s.Files + output), @"[A-Za-z0-9+/]{43}="))
                Assert.Contains(value.Value, hashes);
            await s.Load();
            Assert.Empty(s.Writes);
            foreach (var alias in new[] { "J", "K" })
                Assert.Equal(plan["guestHashes"]![alias]!.GetValue<string>(), s.Binding("guestHashes", alias));
            await s.Run("verify");
        }
    }

    private static readonly DateTime Friday = Start.Date.AddDays(4);
    private const string Single = "single-visit", Multi = "multi-day", Scheduled = "friday";
    private string Hall => store.Id("L");
    private ReportEntity[] Weekly() =>
    [
        new(Subject("W"), Friday.AddDays(-8), Hall, 4, 3, 4, 3, 40, 2, 2),
        new(Subject("W"), Friday.AddDays(-7), Hall, 4, 4, 5, 5, 20, 1.5m, 1),
        new(Subject("W"), Friday, Hall, 2, 1, 3, 2, 40, 3.5m, 3)
    ];
    private ReportEntity First => new(Subject("W"), Friday.AddDays(-1), Hall, 4, 4, 5, 5, 0, 1.5m, 1);
    private ReportEntity Second => new(Subject("W"), Friday.AddDays(-1), Hall, 3, 2, 4, 3, 20, 2.5m, 2);

    private ReportHistoryEntity Service(bool multi)
    {
        var user = store.Users[Email("W")];
        return new(Guid.NewGuid().ToString(), Subject("A"), ReportKind.Service,
            "2030-01-04", "2030-01-11", Hall, "Test Hall", multi ? 4 : 1, Subject("W"),
            Attribute(user, "given_name") + " " + Attribute(user, "family_name"), Email("W"),
            multi ? 5 : 1.5m, multi ? 3 : 4, multi ? 1 : 4, multi ? 75 : 0, multi ? 200 : 0);
    }

    private ReportHistoryEntity Sales(bool multi) => new(Guid.NewGuid().ToString(), Subject("A"), ReportKind.Sales,
        "2030-01-04", "2030-01-11", Hall, "Test Hall", multi ? 4 : 1, AvgCuisineFeedback: multi ? 4 : 5,
        MinCuisineFeedback: multi ? 2 : 5, Revenue: multi ? 60 : 0, DeltaAvgCuisineFeedback: 0, DeltaRevenue: multi ? 50 : 0);

    private void AllPages()
    {
        foreach (var table in new[] { "Reports", "ReportsHistory" })
        {
            Assert.Contains(table + ":first", store.Reads);
            Assert.Contains(table + ":last", store.Reads);
        }
    }

    private async Task Prepare(string scenario)
    {
        await store.Load();
        store.Scenario = scenario;
        await store.Load();
        AllPages();
    }

    [Theory]
    [InlineData("REPORT-M3F-PLAN", Single)]
    [InlineData("REPORT-M3F-PLAN", Multi)]
    [InlineData("REPORT-M3F-PLAN", Scheduled)]
    public async Task PrivateScenarioPlanAndBindingRecheck(string id, string scenario)
    {
        await store.Load();
        store.Scenario = scenario;
        await store.Run("plan");
        AllPages();
        var plan = File.ReadAllText(store.Plan);
        ContainsAll(plan, scenario, Account, Region, "load-one", "2029-12-27", "2030-01-11",
            Subject("W"), Hall);
        if (scenario == Single)
            ContainsAll(plan, Subject("C"), store.Id("T1"), "2030-01-10", "Reservations", "Orders", "Waiters");
        else ContainsAll(plan, "Reports", "2030-01-03", "2030-01-04");
        File.WriteAllText(store.Bindings, File.ReadAllText(store.Bindings).Replace(Subject("W"), id));
        await store.Run("apply", reject: true);
    }

    [Fact(DisplayName = "REPORT-M3F-EMPTY")]
    public async Task IgnoreOutsideDatesAndOtherCallers()
    {
        await store.Load();
        store.Scenario = Multi;
        store.Seed("Reports", First with { Date = Friday.AddDays(-16) });
        store.Seed("Reports", First with { Date = Friday.AddDays(1) });
        store.Seed("ReportsHistory", Service(true) with { UserId = Subject("X") });
        await store.Run("verify", "empty");
        AllPages();
        await store.Run("plan");
        AllPages();
    }

    [Theory]
    [InlineData("REPORT-M3F-SINGLE-EXTRA", Single)]
    [InlineData("REPORT-M3F-SINGLE-STALE", Single)]
    [InlineData("REPORT-M3F-MULTI-EXTRA", Multi)]
    [InlineData("REPORT-M3F-MULTI-STALE", Multi)]
    [InlineData("REPORT-M3F-FRIDAY-EXTRA", Scheduled)]
    [InlineData("REPORT-M3F-FRIDAY-STALE", Scheduled)]
    public async Task RejectContaminationBeforeAnyWrites(string id, string scenario)
    {
        await store.Load();
        store.Scenario = scenario;
        await store.Run("plan");
        var key = Guid.NewGuid().ToString();
        if (id.EndsWith("STALE"))
            store.Seed("ReportsHistory", Sales(false) with { Id = key, StartDate = "2021-01-01", EndDate = "2021-01-02" });
        else
            store.Seed("Reports", First with { WaiterId = key, LocationId = store.Id("M"), Date = Friday.AddDays(-15) });
        await store.Run("apply", reject: true);
        Assert.Contains(key, store.Files + store.Output);
        await store.Run("plan", reject: true);
        await store.Run("verify", "empty", reject: true);
    }

    [Fact(DisplayName = "REPORT-M3F-RF")]
    public async Task PrepareVisitWithoutCompletingIt()
    {
        await store.Load();
        store.Rows("Waiters")[Subject("W")]["reservations"].L.Add(new() { S = "other" });
        store.Scenario = Single;
        await store.Load();
        var start = Friday.AddDays(-1).AddHours(12);
        var visit = Assert.Single(store.All<ReservationEntity>("Reservations"));
        Assert.Equal(new ReservationEntity(visit.Id, store.Id("T1"), Subject("C"), Subject("W"),
            false, start, start.AddMinutes(90), 1, (ReservationState)2), visit);
        var waiter = store.Rows("Waiters")[Subject("W")];
        Assert.Equal(["other", visit.Id], waiter["reservations"].L.Select(v => v.S).ToArray());
        var order = Assert.Single(store.All<OrderEntity>("Orders"));
        Assert.Equal((Subject("C"), visit.Id, "Test Hall", "Jan 10, 2030, 12:00 PM - 1:30 PM", 1),
            (order.CustomerId, order.ReservationId, order.ReservationAddress, order.ReservationTime, (int)order.Status));
        Assert.Equal(new DishLine(store.Id("salad"), 1, (LineState)1), Assert.Single(order.Dishes));
        Assert.Equal(3, store.Writes.Count);
        Assert.Empty(store.Rows("Feedback"));
        Assert.Empty(store.Rows("Reports"));
        Assert.Empty(store.Rows("ReportsHistory"));
    }

    [Theory]
    [InlineData("REPORT-M3F-MULTI", Multi)]
    [InlineData("REPORT-M3F-FRIDAY", Scheduled)]
    public async Task LoadThreeRowsOnly(string id, string scenario)
    {
        await Prepare(scenario);
        Assert.Equal(3, store.Writes.Count);
        Assert.All(store.Writes, w => Assert.StartsWith("Reports:", w));
        Assert.Equal(Weekly(), store.All<ReportEntity>("Reports").OrderBy(r => r.Date));
        foreach (var row in Weekly())
            Assert.True(store.Rows("Reports").ContainsKey(Subject("W") + "/" + StorageMappings.Timestamp(row.Date)), id);
        Assert.Empty(store.Rows("ReportsHistory"));
    }

    [Theory]
    [InlineData("REPORT-M3F-RF-READY", Single)]
    [InlineData("REPORT-M3F-MULTI-READY", Multi)]
    [InlineData("REPORT-M3F-FRIDAY-READY", Scheduled)]
    public async Task ReadyChecksExactRowsAndEmptyHistory(string id, string scenario)
    {
        await Prepare(scenario);
        if (scenario == Single) store.Seed("Reports", First);
        await store.Run("verify", "ready");
        AllPages();
        ContainsAll(store.Files, scenario, "ready");
        if (id.Contains("FRIDAY")) await store.Run("verify", "ready");
        store.Seed("ReportsHistory", Service(false));
        await store.Run("verify", "ready", reject: true);
    }

    private async Task Export(string scenario)
    {
        await Prepare(scenario);
        if (scenario == Single) store.Seed("Reports", First);
        store.Seed("ReportsHistory", Service(scenario == Multi));
        store.Seed("ReportsHistory", Sales(scenario == Multi));
        await store.Run("verify", "exported");
        AllPages();
        foreach (var key in store.Rows("ReportsHistory").Keys) Assert.Contains(key, store.Files);
    }

    [Theory]
    [InlineData("REPORT-M3F-RF-EXPORTED", Single)]
    [InlineData("REPORT-M3F-MULTI-EXPORTED", Multi)]
    public async Task VerifyManualExportsBeforeAndAfterMail(string id, string scenario)
    {
        await Export(scenario);
        await store.Run("verify", "exported");
        Assert.Contains("exported", store.Files);
        store.Rows("Reports").Values.First()["hoursWorked"].N = "99";
        await store.Run("verify", "exported", reject: true);
        Assert.True(store.Rows("ReportsHistory").Count == 2, id);
    }

    [Fact(DisplayName = "REPORT-M3F-RF2")]
    public async Task SecondAggregateRequiresTheOriginalHistory()
    {
        await Export(Single);
        await store.Run("verify", "after-rf2", reject: true);
        store.Rows("Reports").Clear();
        store.Seed("Reports", Second);
        await store.Run("verify", "after-rf2");
        AllPages();
        ReplaceServiceKey();
        await store.Run("verify", "after-rf2", reject: true);
    }

    [Fact(DisplayName = "REPORT-M3F-AGGREGATE")]
    public async Task RejectWrongAggregateFieldKeyOrCount()
    {
        await Prepare(Scheduled);
        var rows = store.Rows("Reports");
        var original = Weekly()[0];
        var key = Subject("W") + "/" + StorageMappings.Timestamp(original.Date);
        rows.Remove(key);
        await store.Run("verify", "ready", reject: true);
        foreach (var wrong in new[] { original with { WaiterId = Subject("V") }, original with { LocationId = store.Id("M") },
            original with { Date = original.Date.AddDays(-1) }, original with { MinimumCuisineRating = 2 } })
        {
            store.Seed("Reports", wrong);
            await store.Run("verify", "ready", reject: true);
            rows.Remove(wrong.WaiterId + "/" + StorageMappings.Timestamp(wrong.Date));
        }
        store.Seed("Reports", original);
        store.Seed("Reports", original with { WaiterId = Subject("V"), LocationId = store.Id("M"), Date = Friday });
        await store.Run("verify", "ready", reject: true);
    }

    private void ReplaceServiceKey()
    {
        var service = store.All<ReportHistoryEntity>("ReportsHistory").Single(h => h.ReportType == ReportKind.Service);
        store.Rows("ReportsHistory").Remove(service.Id);
        store.Seed("ReportsHistory", service with { Id = Guid.NewGuid().ToString() });
    }

    [Fact(DisplayName = "REPORT-M3F-HISTORY")]
    public async Task RejectIncorrectManualRowsAndLaterReplacements()
    {
        await Prepare(Multi);
        var rows = store.Rows("ReportsHistory");
        var service = Service(true);
        var sales = Sales(true);
        store.Seed("ReportsHistory", sales);
        await store.Run("verify", "exported", reject: true);
        foreach (var wrong in new[] { service with { StartDate = "2030-01-05" }, service with { WaiterEmail = Email("X") },
            service with { DeltaTotalOrders = 100 }, service with { LocationId = store.Id("M") },
            service with { Id = "not-a-guid" }, Sales(true) })
        {
            store.Seed("ReportsHistory", wrong);
            await store.Run("verify", "exported", reject: true);
            rows.Remove(wrong.Id);
        }
        store.Seed("ReportsHistory", service);
        rows[sales.Id]["deltaRevenue"].N = "0";
        await store.Run("verify", "exported", reject: true);
        rows[sales.Id]["deltaRevenue"].N = "50";
        store.Seed("ReportsHistory", Sales(true));
        await store.Run("verify", "exported", reject: true);
        rows.Remove(rows.Keys.Single(key => key != sales.Id && key != service.Id));
        await store.Run("verify", "exported");
        ReplaceServiceKey();
        await store.Run("verify", "exported", reject: true);
    }
}
