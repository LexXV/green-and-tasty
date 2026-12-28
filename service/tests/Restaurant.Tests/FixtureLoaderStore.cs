using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.S3;
using Amazon.S3.Model;
using APIHandler.Storage;
using Fixtures;
using Moq;
using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;
using User = Amazon.CognitoIdentityProvider.Model.UserType;

namespace Restaurant.Tests;

// The command runs against real files and AWS SDK request types. No profile or network is consulted.
internal sealed class FixtureLoaderStore : TimeProvider, IDisposable
{
    internal const string Account = "000000000000", Region = "us-west-2", Pool = "us-west-2_example",
        Bucket = "offline-catalog", Password = "OnlyLocal99!";
    internal static readonly DateTime Start = new(2030, 1, 7, 10, 0, 0, DateTimeKind.Utc);
    internal static readonly string[] Aliases = ["C", "X", "W", "V", "A"];
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("M3f-");
    internal string Inputs => Path.Combine(root.FullName, "inputs.json");
    internal string Bindings => Path.Combine(root.FullName, "bindings.json");
    internal string Plan => Path.Combine(root.FullName, (Scenario ?? "base") + ".plan.json");
    internal string? Scenario, Fixture;
    internal bool LocalPreload;
    internal string Caller = Account, CallerRegion = Region, PoolOwner = Account, BucketOwner = Account,
        BucketRegion = Region;
    internal DateTime Now = Start;
    public override DateTimeOffset GetUtcNow() => Now;
    internal TimeSpan IndexLag, Waited;
    internal string? FailPassword, MissingPassword;
    internal string Output = "";
    internal readonly List<string> Writes = [], Reads = [];
    internal readonly Dictionary<string, User> Users = [];
    internal readonly Dictionary<string, HashSet<string>> Memberships = [];
    internal readonly HashSet<string> Groups = [];
    internal readonly Dictionary<string, byte[]> Images = [];
    internal readonly Dictionary<string, Dictionary<string, Item>> Tables = [];
    private readonly Mock<IAmazonCognitoIdentityProvider> users = new(MockBehavior.Strict);
    private readonly Mock<IAmazonS3> objects = new(MockBehavior.Strict);
    private readonly Mock<IAmazonDynamoDB> database = new(MockBehavior.Strict);
    private readonly List<string> errors = [];

    internal FixtureLoaderStore()
    {
        File.WriteAllText(Inputs, JsonSerializer.Serialize(new
        {
            runId = "load-one", accountId = Account, region = Region, poolId = Pool, catalogBucket = Bucket,
            accounts = Aliases.ToDictionary(a => a, a => new { email = Email(a), passwordEnv = "PWD_" + a })
        }));
        ConfigureIdentity();
        ConfigureBucket();
        ConfigureTables();
    }

    public void Dispose() => root.Delete(true);
    internal static string Email(string alias) => $"{alias.ToLowerInvariant()}@example.com";
    internal static string Subject(string alias) => "subject-" + alias;
    internal static string Attribute(User user, string name) => user.Attributes.Single(a => a.Name == name).Value;
    internal static JsonObject Json(string path) => JsonNode.Parse(File.ReadAllText(path))!.AsObject();
    internal string Binding(string section, string alias) => Json(Bindings)[section]![alias]!.GetValue<string>();
    internal string Id(string alias) => Binding("ids", alias);
    internal string Files => string.Join("\n", Directory.EnumerateFiles(root.FullName, "*",
        SearchOption.AllDirectories).Where(p => p != Inputs).Select(File.ReadAllText));

    internal async Task Run(string verb, string? checkpoint = null, bool reject = false, bool partial = false,
        params string[] extra)
    {
        List<string> args = [verb, "--inputs", Inputs, "--bindings", Bindings];
        if (verb != "verify") args.AddRange(["--plan", Plan]);
        if (Fixture != null) args.AddRange(["--fixture", Fixture]);
        if (Scenario != null) args.AddRange(["--scenario", Scenario, "--as-of", "2030-01-11"]);
        if (checkpoint != null) args.AddRange(["--checkpoint", checkpoint]);
        args.AddRange(extra);
        Writes.Clear();
        Reads.Clear();
        using var output = new StringWriter();
        string? PasswordFor(string name) => name == MissingPassword || !Aliases.Any(a => "PWD_" + a == name)
            ? null : Password + name[^1];
        Task Delay(TimeSpan delay)
        {
            Now += delay;
            Waited += delay;
            Check(delay > TimeSpan.Zero && Waited <= TimeSpan.FromSeconds(60), "Invalid polling delay");
            return Task.CompletedTask;
        }
        // Only the explicit local J/K fixture supplies the extra preload argument.
        var entry = typeof(FixtureCommand).GetMethod(nameof(FixtureCommand.RunAsync))!;
        var result = LocalPreload && entry.GetParameters().Length == 11
            ? await (Task<int>)entry.Invoke(null, [args.ToArray(), users.Object, objects.Object, database.Object,
                Caller, CallerRegion, this, (Func<string, string?>)PasswordFor, output, (Func<TimeSpan, Task>)Delay, true])!
            : await FixtureCommand.RunAsync(args.ToArray(), users.Object, objects.Object, database.Object, Caller,
                CallerRegion, this, PasswordFor, output, Delay);
        Output = output.ToString();
        Assert.Empty(errors);
        Assert.True(reject ? result != 0 : result == 0, $"{verb} exited {result}. {Output}");
        if (verb != "apply" || (reject && !partial)) Assert.Empty(Writes);
        Assert.DoesNotContain(Password, Output + Files);
    }

    internal async Task Load()
    {
        await Run("plan");
        await Run("apply");
    }

    // Some loader failures become a nonzero exit. Keep request assertion failures visible to xUnit.
    private void Check(bool valid, string message)
    {
        if (valid) return;
        errors.Add(message);
        throw new InvalidOperationException(message);
    }

    private void ConfigureIdentity()
    {
        users.Setup(c => c.DescribeUserPoolAsync(It.IsAny<DescribeUserPoolRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DescribeUserPoolRequest r, CancellationToken _) =>
            {
                Check(r.UserPoolId == Pool, "Wrong pool");
                Reads.Add("pool");
                return new DescribeUserPoolResponse { UserPool = new UserPoolType
                {
                    Id = Pool, Arn = $"arn:aws:cognito-idp:{Region}:{PoolOwner}:userpool/{Pool}"
                }};
            });
        users.Setup(c => c.GetGroupAsync(It.IsAny<GetGroupRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetGroupRequest r, CancellationToken _) =>
            {
                Check(r.UserPoolId == Pool, "Wrong pool");
                if (!Groups.Contains(r.GroupName)) throw new Amazon.CognitoIdentityProvider.Model.ResourceNotFoundException("Missing");
                return new GetGroupResponse { Group = new GroupType { GroupName = r.GroupName } };
            });
        users.Setup(c => c.CreateGroupAsync(It.IsAny<CreateGroupRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CreateGroupRequest r, CancellationToken _) =>
            {
                Writes.Add("group:" + r.GroupName);
                Check(r.UserPoolId == Pool && Groups.Add(r.GroupName), "Wrong pool or duplicate group");
                return new CreateGroupResponse { Group = new GroupType { GroupName = r.GroupName } };
            });
        users.Setup(c => c.AdminGetUserAsync(It.IsAny<AdminGetUserRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AdminGetUserRequest r, CancellationToken _) =>
            {
                Check(r.UserPoolId == Pool, "Wrong pool");
                Reads.Add("user:" + r.Username);
                if (!Users.TryGetValue(r.Username, out var u)) throw new UserNotFoundException("Missing");
                return new AdminGetUserResponse
                {
                    Username = u.Username, Enabled = true, UserStatus = u.UserStatus, UserAttributes = u.Attributes
                };
            });
        users.Setup(c => c.AdminCreateUserAsync(It.IsAny<AdminCreateUserRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AdminCreateUserRequest r, CancellationToken _) =>
            {
                Writes.Add("user:" + r.Username);
                Check(r.UserPoolId == Pool && r.MessageAction == MessageActionType.SUPPRESS, "Invitation not suppressed");
                var alias = Aliases.Single(a => Email(a) == r.Username);
                var user = new User
                {
                    Username = Subject(alias), UserStatus = UserStatusType.FORCE_CHANGE_PASSWORD, Enabled = true,
                    Attributes = [..r.UserAttributes, new() { Name = "sub", Value = Subject(alias) }]
                };
                Users.Add(r.Username, user);
                Memberships.Add(r.Username, []);
                return new AdminCreateUserResponse { User = user };
            });
        users.Setup(c => c.AdminSetUserPasswordAsync(It.IsAny<AdminSetUserPasswordRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AdminSetUserPasswordRequest r, CancellationToken _) =>
            {
                Writes.Add("password:" + r.Username);
                var alias = Aliases.Single(a => Email(a) == r.Username);
                Check(r.UserPoolId == Pool && r.Permanent == true && r.Password == Password + alias,
                    "Incorrect password source or mode");
                Check(File.Exists(Bindings) && Binding("subjects", alias) == Subject(alias),
                    "Subject was not persisted before password setup");
                if (FailPassword == alias) throw new IOException("Simulated interruption");
                Users[r.Username].UserStatus = UserStatusType.CONFIRMED;
                return new AdminSetUserPasswordResponse();
            });
        users.Setup(c => c.AdminListGroupsForUserAsync(It.IsAny<AdminListGroupsForUserRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AdminListGroupsForUserRequest r, CancellationToken _) =>
            {
                Check(r.UserPoolId == Pool, "Wrong pool");
                Reads.Add("groups:" + r.Username);
                return new AdminListGroupsForUserResponse
                {
                    Groups = Memberships[r.Username].Select(g => new GroupType { GroupName = g }).ToList()
                };
            });
        users.Setup(c => c.AdminAddUserToGroupAsync(It.IsAny<AdminAddUserToGroupRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AdminAddUserToGroupRequest r, CancellationToken _) =>
            {
                Writes.Add("join:" + r.Username);
                Check(r.UserPoolId == Pool && Groups.Contains(r.GroupName) && Memberships[r.Username].Add(r.GroupName),
                    "Invalid membership");
                return new AdminAddUserToGroupResponse();
            });
    }

    private void ConfigureBucket()
    {
        objects.Setup(c => c.HeadBucketAsync(It.IsAny<HeadBucketRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((HeadBucketRequest r, CancellationToken _) =>
            {
                Reads.Add("bucket");
                Check(r.BucketName == Bucket && r.ExpectedBucketOwner == Account, "Missing bucket owner check");
                if (r.ExpectedBucketOwner != BucketOwner)
                    throw new AmazonS3Exception("Wrong owner") { StatusCode = HttpStatusCode.Forbidden };
                return new HeadBucketResponse { BucketRegion = BucketRegion };
            });
        objects.Setup(c => c.GetObjectAsync(It.IsAny<GetObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetObjectRequest r, CancellationToken _) =>
            {
                Reads.Add("object:" + r.Key);
                Check(r.BucketName == Bucket, "Wrong bucket");
                if (!Images.TryGetValue(r.Key, out var bytes))
                    throw new AmazonS3Exception("Missing") { StatusCode = HttpStatusCode.NotFound, ErrorCode = "NoSuchKey" };
                return new GetObjectResponse { ResponseStream = new MemoryStream(bytes, false) };
            });
        objects.Setup(c => c.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PutObjectRequest r, CancellationToken _) =>
            {
                Writes.Add("object:" + r.Key);
                Check(r.BucketName == Bucket && r.ContentType == "image/png", "Wrong object target or type");
                using var buffer = new MemoryStream();
                r.InputStream.CopyTo(buffer);
                Images.Add(r.Key, buffer.ToArray());
                return new PutObjectResponse();
            });
    }

    internal Dictionary<string, Item> Rows(string table)
    {
        if (!Tables.TryGetValue(table, out var rows)) Tables[table] = rows = [];
        return rows;
    }

    internal static string Key(string table, Item row) => table switch
    {
        "Waiters" => row["userId"].S,
        "Orders" => row["orderId"].S + "/" + row["customerId"].S,
        "Reports" => row["waiterId"].S + "/" + row["date"].S,
        "GroupReservations" => row["groupReservationId"].S,
        "GuestSessions" => row["guestSessionId"].S,
        "Feedback" => row["reservationId"].S + "/" + row["createdAt"].S,
        _ => row["id"].S
    };

    internal void Seed<T>(string table, T record)
    {
        var row = StorageMappings.Encode(record);
        Rows(table).Add(Key(table, row), row);
    }

    internal T[] All<T>(string table) => Rows(table).Values.Select(StorageMappings.Decode<T>).ToArray();

    private static Item Copy(Item item) => item.ToDictionary(x => x.Key, x => CopyValue(x.Value));
    private static AttributeValue CopyValue(AttributeValue value) => new()
    {
        S = value.S, N = value.N, BOOL = value.BOOL, NULL = value.NULL,
        L = value.L?.Select(CopyValue).ToList(), M = value.M == null ? null : Copy(value.M)
    };

    private void ConfigureTables()
    {
        database.Setup(c => c.GetItemAsync(It.IsAny<GetItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetItemRequest r, CancellationToken _) =>
            {
                var key = Key(r.TableName, r.Key);
                Reads.Add(r.TableName + ":" + key);
                return new GetItemResponse { Item = Rows(r.TableName).TryGetValue(key, out var row) ? Copy(row) : [] };
            });
        database.Setup(c => c.PutItemAsync(It.IsAny<PutItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PutItemRequest r, CancellationToken _) =>
            {
                var key = Key(r.TableName, r.Item);
                Writes.Add(r.TableName + ":" + key);
                Rows(r.TableName)[key] = Copy(r.Item);
                return new PutItemResponse();
            });
        database.Setup(c => c.QueryAsync(It.IsAny<QueryRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((QueryRequest r, CancellationToken _) =>
            {
                var index = r.IndexName ?? r.TableName;
                var field = index switch
                {
                    "locationId-tableNumber-index" or "locationId-index" => "locationId",
                    "GSI_ByTableId" => "tableId", "GSI_WaiterId" => "waiterId",
                    "GSI_UserId" or "GSI_CustomerId" => "customerId",
                    "GSI_ReservationId" or "Feedback" => "reservationId",
                    _ => index
                };
                var lookup = r.ExpressionAttributeValues.Values.Single().S;
                Reads.Add(index + ":" + lookup);
                var expression = r.KeyConditionExpression;
                foreach (var name in r.ExpressionAttributeNames ?? []) expression = expression.Replace(name.Key, name.Value);
                Check(expression.Contains(field) && (r.IndexName == null || r.ConsistentRead != true), "Wrong index query");
                if (Waited < IndexLag) return new QueryResponse { Items = [] };
                var rows = Rows(r.TableName).Values.Where(i => i.GetValueOrDefault(field)?.S == lookup).Select(Copy).ToList();
                if (r.TableName == "Tables" && rows.Count > 1)
                {
                    var first = rows[0];
                    var cursor = new Item { ["id"] = first["id"], [field] = first[field], ["tableNumber"] = first["tableNumber"] };
                    if (r.ExclusiveStartKey is not { Count: > 0 })
                        return new QueryResponse { Items = [first], LastEvaluatedKey = cursor };
                    Check(r.ExclusiveStartKey["id"].S == first["id"].S, "Index cursor");
                    rows.RemoveAt(0);
                }
                return new QueryResponse { Items = rows };
            });
        database.Setup(c => c.ScanAsync(It.IsAny<ScanRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ScanRequest r, CancellationToken _) =>
            {
                var table = r.TableName;
                Check(table is "Reports" or "ReportsHistory" && r.ConsistentRead == true && r.IndexName == null,
                    "Report preflight needs consistent base-table scans");
                // Exercise continuation even when the first page contains no matching records.
                var cursor = table == "Reports" ? new Item { ["waiterId"] = new() { S = "earlier" },
                    ["date"] = new() { S = StorageMappings.Timestamp(Start.Date.AddDays(-20)) } }
                    : new Item { ["id"] = new() { S = "other" } };
                if (r.ExclusiveStartKey is not { Count: > 0 })
                {
                    Reads.Add(table + ":first");
                    return new ScanResponse { Items = [], LastEvaluatedKey = cursor };
                }
                Check(Key(table, cursor) == Key(table, r.ExclusiveStartKey), "Wrong report cursor");
                Reads.Add(table + ":last");
                return new ScanResponse { Items = Rows(table).Values.Select(Copy).ToList() };
            });
    }
}
