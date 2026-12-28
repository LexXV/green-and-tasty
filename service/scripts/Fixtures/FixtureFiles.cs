using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Fixtures;

internal record Account(string Email, string PasswordEnv);
internal record Inputs(string RunId, string AccountId, string Region, string PoolId,
    string CatalogBucket, Dictionary<string, Account> Accounts);

internal record Bindings(string RunId, string InputsHash, string Fixture, DateTime SetupUtc,
    Dictionary<string, string> Ids, Dictionary<string, string> Objects, Dictionary<string, string> Subjects,
    Dictionary<string, string> GuestHashes)
{
    public string Subject(string alias) => Subjects.GetValueOrDefault(alias, $"{{sub:{alias}}}");
}

internal record Change(string Resource, string Alias, string Action, string Key, object? Before, object? After)
{
    public string ContentHash => Resource == "Object" ? (string)After! : FixtureFiles.Hash(After);
}

internal record FixtureFiles(string Verb, string BindingsPath, string? PlanPath, string? Scenario,
    DateTime Date, string? Checkpoint, Inputs Input, Bindings Bound, string? BindingsHash, string? SavedPlan)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false, RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true
    };

    public static string Json(object value) => JsonSerializer.Serialize(value, Options);
    public static string Hash(object? value) => Convert.ToHexString(SHA256.HashData(
        value is byte[] bytes ? bytes : Encoding.UTF8.GetBytes(Json(value ?? throw new InvalidDataException()))));

    public static void Require(bool ok, string message)
    {
        if (!ok) throw new InvalidDataException(message);
    }

    public static FixtureFiles Load(string[] args, TimeProvider clock, bool localPreload = false)
    {
        Require(args.Length % 2 == 1 && args[0] is "plan" or "apply" or "verify",
            "Use plan, apply or verify with --inputs and --bindings.");
        var flags = new Dictionary<string, string>();
        for (var i = 1; i < args.Length; i += 2)
            Require(args[i].StartsWith("--") && !string.IsNullOrWhiteSpace(args[i + 1])
                && flags.TryAdd(args[i], args[i + 1]), "Invalid or duplicate argument.");

        string? Take(string key) => flags.Remove(key, out var value) ? value : null;
        string PathFor(string key) => Path.GetFullPath(Take(key) ?? throw new InvalidDataException("Missing " + key));
        var inputPath = PathFor("--inputs");
        var boundPath = PathFor("--bindings");
        var planPath = args[0] == "verify" ? null : PathFor("--plan");
        var distinct = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { inputPath };
        Require(distinct.Add(boundPath) && (planPath == null || distinct.Add(planPath)),
            "Use separate input, plan and binding files.");
        var scenario = Take("--scenario");
        var fixture = scenario == null ? Take("--fixture") ?? "base" : "base";
        Require(fixture is "base" or "booking" or "m08", "Unknown fixture.");
        DateTime date = default;
        string? checkpoint = null;
        if (scenario != null)
        {
            Require(scenario is "single-visit" or "multi-day" or "friday", "Unknown scenario.");
            Require(DateTime.TryParseExact(Take("--as-of"), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out date)
                && (scenario != "friday" || date.DayOfWeek == DayOfWeek.Friday), "Invalid --as-of.");
            if (args[0] == "verify")
            {
                checkpoint = Take("--checkpoint");
                Require(checkpoint is "empty" or "ready" || checkpoint == "exported" && scenario != "friday"
                    || checkpoint == "after-rf2" && scenario == "single-visit", "Invalid --checkpoint.");
            }
        }
        Require(flags.Count == 0, "Unexpected argument.");

        var contents = File.ReadAllBytes(inputPath);
        var input = JsonSerializer.Deserialize<Inputs>(contents, Options) ?? throw new InvalidDataException();
        Require(!string.IsNullOrWhiteSpace(input.RunId) && Regex.IsMatch(input.AccountId, @"\A[0-9]{12}\z")
            && !string.IsNullOrWhiteSpace(input.Region) && input.PoolId.StartsWith(input.Region + "_", StringComparison.Ordinal)
            && !string.IsNullOrWhiteSpace(input.CatalogBucket), "Incomplete target.");
        var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Require(input.Accounts.Count == FixtureAccounts.Aliases.Length, "Expected five accounts.");
        foreach (var alias in FixtureAccounts.Aliases)
            Require(input.Accounts.TryGetValue(alias, out var a) && a is not null && a.Email.Length <= 254
                && Regex.IsMatch(a.Email, @"\A[\w.\-]+@[\w\-]+(?:\.\w{2,3})+\z") && emails.Add(a.Email)
                && Regex.IsMatch(a.PasswordEnv, @"\A[A-Za-z_][A-Za-z_0-9]*\z"), $"Invalid account {alias}.");

        var saved = args[0] == "apply" ? File.ReadAllText(planPath!) : null;
        var plan = saved == null ? default : JsonSerializer.Deserialize<JsonElement>(saved, Options);
        var setup = saved == null ? clock.GetUtcNow().UtcDateTime : plan.GetProperty("setupUtc").GetDateTime();
        var bindingBytes = File.Exists(boundPath) ? File.ReadAllBytes(boundPath) : null;
        var resolved = args[0] == "verify" || scenario != null;
        Require(!resolved || bindingBytes != null, "Missing bindings.");
        var existing = bindingBytes == null ? null :
            JsonSerializer.Deserialize<Bindings>(bindingBytes, Options) ?? throw new InvalidDataException();
        var hashes = existing?.GuestHashes ?? (saved == null ? null :
            plan.GetProperty("guestHashes").Deserialize<Dictionary<string, string>>(Options));
        var expected = FixtureData.Keys(input.RunId, Hash(contents), fixture, existing?.SetupUtc ?? setup,
            hashes, localPreload);
        var bound = existing ?? expected;
        Require(bound.SetupUtc.Kind == DateTimeKind.Utc && bound.SetupUtc != default
            && bound.RunId == expected.RunId && bound.InputsHash == expected.InputsHash && bound.Fixture == fixture
            && Json(bound.Ids) == Json(expected.Ids) && Json(bound.Objects) == Json(expected.Objects)
            && bound.Subjects.All(p => FixtureAccounts.Aliases.Contains(p.Key) && !string.IsNullOrWhiteSpace(p.Value))
            && bound.Subjects.Values.Distinct().Count() == bound.Subjects.Count
            && (!resolved || bound.Subjects.Count == FixtureAccounts.Aliases.Length), "Incompatible bindings.");
        return new(args[0], boundPath, planPath, scenario, date, checkpoint, input, bound,
            bindingBytes == null ? null : Hash(bindingBytes), saved);
    }

    public string EvidenceDirectory => Path.Combine(Path.GetDirectoryName(BindingsPath)!,
        "fixtures-evidence", BindingsHash!, $"{Scenario}-{Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

    public void Record(string action, object observation)
    {
        Directory.CreateDirectory(EvidenceDirectory);
        Save(Path.Combine(EvidenceDirectory, $"{action}-{Guid.NewGuid():N}.json"),
            Json(new { Input.RunId, Scenario, Date, Action = action, Observation = observation }));
    }

    // Replace the previous binding only once the entire new snapshot is durable.
    public static void Save(string path, string content)
    {
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
        {
            stream.Write(Encoding.UTF8.GetBytes(content));
            stream.Flush(flushToDisk: true);
        }
        File.Move(temp, path, overwrite: true);
    }
}
