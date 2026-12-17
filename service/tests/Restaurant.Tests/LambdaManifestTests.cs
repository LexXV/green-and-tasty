using System.Text.Json.Nodes;
using System.Xml.Linq;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.Lambda.SQSEvents;

namespace Restaurant.Tests;

public partial class LambdaManifestTests
{
    private sealed record Lambda(string Key, string Name, string Assembly, Type Function, Type[] Arguments, Type Result)
    {
        internal string Directory => Path.Combine(GatewayFixture.Service, "dnapp", "lambdas", Name);
        internal string Role => Name + "-role";
        internal string Handler => $"{Assembly}::{Assembly}.Function::FunctionHandler";

        internal JsonObject Read(string id, string filename = "lambda_config.json")
        {
            var path = Path.Combine(Directory, filename);
            Assert.True(File.Exists(path), $"{id} missing service/dnapp/lambdas/{Name}/{filename}.");
            return GatewayFixture.ReadObject(path);
        }
    }

    private static readonly Lambda[] Functions =
    [
        new("API", "api-handler", "APIHandler", typeof(APIHandler.Function),
            [typeof(APIGatewayProxyRequest), typeof(ILambdaContext)], typeof(Task<APIGatewayProxyResponse>)),
        new("WORKER", "reports-handler", "ReportsHandler", typeof(ReportsHandler.Function),
            [typeof(SQSEvent), typeof(ILambdaContext)], typeof(Task<SQSBatchResponse>)),
        new("SENDER", "report-sender", "ReportSender", typeof(ReportSender.Function),
            [typeof(ILambdaContext)], typeof(Task))
    ];

    public static IEnumerable<object[]> Cases =>
        from function in Functions
        from check in new[] { "CONFIG", "ENV", "ROLE", "LINUX" }
        select new object[] { $"API-GW-FUNCTION-{function.Key}-{check}", function.Key, check };

    [Theory]
    [MemberData(nameof(Cases))]
    public void FunctionDeclaration(string id, string key, string check)
    {
        var function = Functions.Single(f => f.Key == key);
        switch (check)
        {
            case "CONFIG": CheckConfig(function, function.Read(id)); break;
            case "ENV": CheckEnvironment(function, function.Read(id)["env_variables"]!.AsObject()); break;
            case "ROLE": CheckRole(id, function); break;
            case "LINUX": CheckProject(id, function); break;
            default: throw new ArgumentOutOfRangeException(nameof(check));
        }
    }

    private static readonly Dictionary<string, string> Aliases = new()
    {
        ["${region}"] = GatewayFixture.Region,
        ["${account_id}"] = GatewayFixture.Account,
        ["${pool_id}"] = GatewayFixture.Pool,
        ["${client_id}"] = "synthetic-client",
        ["${imagesBucketName}"] = "synthetic-catalog",
        ["${profileImagesBucketName}"] = "synthetic-profiles",
        ["${reports_queue_name}"] = GatewayFixture.Queue,
        ["${lambdas_alias_name}"] = "dev",
        ["${email_from}"] = "sender@example.invalid"
    };

    private static string Resolve(string raw)
    {
        foreach (var (key, value) in Aliases) raw = raw.Replace(key, value);
        Assert.DoesNotContain("${", raw);
        return raw;
    }

    private static void CheckConfig(Lambda function, JsonObject config)
    {
        Assert.Equal("1.0", (string?)config["version"]);
        Assert.Equal("lambda", (string?)config["resource_type"]);
        Assert.Equal(function.Name, (string?)config["name"]);
        Assert.Equal(function.Handler, (string?)config["func_name"]);
        Assert.Equal(function.Role, (string?)config["iam_role_name"]);
        Assert.Equal("lambdas/" + function.Name, (string?)config["lambda_path"]);
        Assert.Equal("dotnet10", (string?)config["runtime"]);
        Assert.Equal(128, config["memory"]!.GetValue<int>());
        Assert.Equal(100, config["timeout"]!.GetValue<int>());
        Assert.Equal(512, config["ephemeral_storage"]!.GetValue<int>());
        Assert.True(config["publish_version"]!.GetValue<bool>());
        Assert.Equal("${lambdas_alias_name}", (string?)config["alias"]);
        Assert.Equal("dev", Resolve(config["alias"]!.GetValue<string>()));
        Assert.Empty(config["dependencies"]!.AsArray());
        if (function.Key == "API") Assert.Equal(30, config["logs_expiration"]!.GetValue<int>());
        else Assert.False(config.ContainsKey("logs_expiration"));
        CheckEvents(function, config);

        var type = function.Function;
        Assert.True(type.IsPublic);
        Assert.Equal(function.Assembly, type.Assembly.GetName().Name);
        Assert.Equal(function.Assembly + ".Function", type.FullName);
        Assert.NotNull(type.GetConstructor(Type.EmptyTypes));
        var handler = type.GetMethod("FunctionHandler", function.Arguments);
        Assert.NotNull(handler);
        Assert.Equal(function.Result, handler!.ReturnType);
        var serializer = Assert.Single(type.Assembly.GetCustomAttributesData(),
            attribute => attribute.AttributeType == typeof(LambdaSerializerAttribute));
        Assert.Equal(typeof(DefaultLambdaJsonSerializer), (Type?)Assert.Single(serializer.ConstructorArguments).Value);
    }

    [Fact(DisplayName = "API-GW-WORKER-MAPPING")]
    public void OnlyTheWorkerConsumesTheExistingQueue()
    {
        foreach (var function in Functions.OrderByDescending(f => f.Key == "WORKER"))
            CheckEvents(function, function.Read("API-GW-WORKER-MAPPING"));
    }

    private static void CheckEvents(Lambda function, JsonObject config)
    {
        var sources = config["event_sources"]!.AsArray();
        if (function.Key != "WORKER")
        {
            Assert.Empty(sources);
            return;
        }
        var trigger = Assert.Single(sources)!;
        Assert.Equal("sqs_trigger", (string?)trigger["resource_type"]);
        Assert.Equal("${reports_queue_name}", (string?)trigger["target_queue"]);
        Assert.Equal("restaurant-reports-queue", Resolve(trigger["target_queue"]!.GetValue<string>()));
        Assert.Equal(10, trigger["batch_size"]!.GetValue<int>());
        Assert.Equal(0, trigger["batch_window"]!.GetValue<int>());
        Assert.Equal("ReportBatchItemFailures", (string?)Assert.Single(trigger["function_response_types"]!.AsArray()));
    }

    private static readonly Dictionary<string, string> Tables = new()
    {
        ["locationsTable"] = "Locations", ["dishesTable"] = "Dishes", ["tablesTable"] = "Tables",
        ["WaiterListTableName"] = "Waiters", ["reservationsTable"] = "Reservations", ["ordersTable"] = "Orders",
        ["groupReservationsTable"] = "GroupReservations", ["guestSessionTable"] = "GuestSessions",
        ["FEEDBACK_TABLE_NAME"] = "Feedback", ["profileImagesTable"] = "ProfileImages",
        ["reportsTable"] = "Reports", ["reportsHistoryTable"] = "ReportsHistory", ["notificationsTable"] = "Notifications"
    };

    private static void CheckEnvironment(Lambda function, JsonObject environment)
    {
        Dictionary<string, string> expected = function.Key switch
        {
            "WORKER" => new() { ["ReportsTableName"] = "Reports", ["AwsRegion"] = "${region}" },
            "SENDER" => new()
            {
                ["ReportTableName"] = "Reports", ["LocationTableName"] = "Locations", ["Region"] = "${region}",
                ["CognitoUserPoolId"] = "${pool_id}", ["EmailFrom"] = "${email_from}"
            },
            _ => new(Tables)
            {
                ["REGION"] = "${region}", ["reports_queue_name"] = "${reports_queue_name}",
                ["COGNITO_USER_POOL_ID"] = "${pool_id}", ["COGNITO_USER_POOL_CLIENT_ID"] = "${client_id}",
                ["imagesBucketName"] = "${imagesBucketName}", ["profileImagesBucketName"] = "${profileImagesBucketName}",
                ["notificationsUserIdIndex"] = "UserIdIndex", ["reservationsTableGlobalIndex"] = "GSI_ByTableId",
                ["reservationsWaiterIdGlobalIndex"] = "GSI_WaiterId", ["reservationsCustomerIdGlobalIndex"] = "GSI_UserId",
                ["OrderIndexReservationId"] = "GSI_ReservationId", ["waitersGlobalIndex"] = "locationId-index",
                ["tableLocationIdIndex"] = "locationId-tableNumber-index", ["feedbackGlobalIndex"] = "locationId-createdAt-index"
            }
        };
        Assert.Equal(expected.Keys.Order(StringComparer.Ordinal), environment.Select(pair => pair.Key).Order(StringComparer.Ordinal));
        foreach (var (name, value) in expected)
        {
            var actual = environment[name]!.GetValue<string>();
            Assert.Equal(value, actual);
            Assert.Equal(Resolve(value), Resolve(actual));
        }
        if (function.Key != "API") return;
        // The reviewed M2b inventory checks ordered key types, capacities and projections
        // for all 13 tables and all 14 indexes, including both UserIdIndex parents.
        var storage = new StorageManifestTests();
        storage.ManifestContainsExactlyThePhysicalTablesAndTheirIndexes();
        foreach (var row in StorageManifestTests.TableIds)
            storage.TableHasTheDeclaredKeysAndCapacity((string)row[0]);
        foreach (var row in StorageManifestTests.IndexIds)
            storage.IndexHasTheDeclaredParentKeysProjectionAndCapacity((string)row[0]);
    }

    private static void CheckProject(string id, Lambda function)
    {
        var project = XDocument.Load(Path.Combine(function.Directory, function.Assembly + ".csproj"));
        var defaults = XDocument.Load(Path.Combine(GatewayFixture.Service, "Directory.Build.props"));
        string? Property(string name) => project.Descendants(name).LastOrDefault()?.Value ??
            defaults.Descendants(name).LastOrDefault()?.Value;
        Assert.Equal("net10.0", Property("TargetFramework"));
        var targets = (Property("RuntimeIdentifiers") ?? "").Split(';', StringSplitOptions.TrimEntries);
        Assert.True(Array.IndexOf(targets, "linux-x64") >= 0, $"{id} {function.Assembly}.csproj missing linux-x64 in RuntimeIdentifiers.");
        Assert.Equal("enable", Property("Nullable"));
        Assert.Equal("true", Property("GenerateRuntimeConfigurationFiles"));
        Assert.Equal("true", Property("RestorePackagesWithLockFile"));
        var pins = new Dictionary<string, string>
        {
            ["Amazon.Lambda.Core"] = "2.2.0", ["Amazon.Lambda.Serialization.SystemTextJson"] = "2.2.0"
        };
        if (function.Key == "API")
        {
            pins["Amazon.Lambda.APIGatewayEvents"] = "2.4.0";
            pins["AWSSDK.Core"] = "4.0.101";
            pins["AWSSDK.DynamoDBv2"] = "4.0.1.5";
        }
        if (function.Key == "WORKER") pins["Amazon.Lambda.SQSEvents"] = "2.2.0";
        var references = project.Descendants("PackageReference").ToDictionary(
            item => item.Attribute("Include")!.Value, item => item.Attribute("Version")!.Value);
        foreach (var (package, version) in pins) Assert.Equal(version, references[package]);
        var dependencies = GatewayFixture.ReadObject(Path.Combine(function.Directory, "packages.lock.json"))["dependencies"]!;
        // NuGet stores only RID-specific differences under the Linux key. The
        // restored assets file contains the full resolved graph for that target.
        var linux = dependencies["net10.0/linux-x64"]!.AsObject();
        var assets = GatewayFixture.ReadObject(Path.Combine(function.Directory, "obj", "project.assets.json"));
        var resolved = assets["targets"]!["net10.0/linux-x64"]!.AsObject();
        foreach (var (package, version) in references)
        {
            var entry = dependencies["net10.0"]![package]!;
            Assert.Equal("Direct", (string?)entry["type"]);
            Assert.Equal(version, (string?)entry["resolved"]);
            Assert.False(string.IsNullOrWhiteSpace((string?)entry["contentHash"]));
            Assert.True(resolved.ContainsKey($"{package}/{version}"), $"{id} unresolved Linux package {package}/{version}.");
        }
        foreach (var (package, detail) in linux)
        {
            var version = detail!["resolved"]!.GetValue<string>();
            Assert.True(resolved.ContainsKey($"{package}/{version}"), $"{id} Linux lock disagrees on {package}.");
        }
    }

    private const string AccountRegion = "${region}:${account_id}:";
    private const string TableArn = "arn:aws:dynamodb:" + AccountRegion + "table/";
    private const string PoolArn = "arn:aws:cognito-idp:" + AccountRegion + "userpool/${pool_id}";
    private const string QueueArn = "arn:aws:sqs:" + AccountRegion + "${reports_queue_name}";
    private const string SenderArn = "arn:aws:ses:" + AccountRegion + "identity/${email_from}";

    private static string[] Values(JsonNode node) => node is JsonArray array
        ? array.Select(n => n!.GetValue<string>()).ToArray() : [node.GetValue<string>()];

    private static void CheckRole(string id, Lambda function, Func<Lambda, JsonObject>? fixture = null,
        bool directGroupLookup = false)
    {
        const string filename = "deployment_resources.json";
        JsonObject Read(Lambda f) => fixture?.Invoke(f) ?? f.Read(id, filename);
        var manifest = Read(function);
        var role = manifest[function.Role]!.AsObject();
        Assert.Equal("iam_role", (string?)role["resource_type"]);
        Assert.Equal("lambda", (string?)role["principal_service"]);
        var policyName = Assert.Single(role["custom_policies"]!.AsArray())!.GetValue<string>();
        Assert.False(string.IsNullOrWhiteSpace(policyName));
        Assert.Equal(new[] { function.Role, policyName }.Order(), manifest.Select(pair => pair.Key).Order());
        foreach (var other in Functions.Where(f => f != function))
            Assert.False(Read(other).ContainsKey(policyName), $"{id} shared policy name {policyName}.");
        var policy = manifest[policyName]!;
        Assert.Equal("iam_policy", (string?)policy["resource_type"]);
        var content = policy["policy_content"]!;
        Assert.Equal("2012-10-17", (string?)content["Version"]);
        var grants = new HashSet<(string Action, string Resource)>();
        var conditional = new HashSet<(string Action, string Resource)>();
        foreach (var statement in content["Statement"]!.AsArray())
        {
            Assert.Equal("Allow", (string?)statement!["Effect"]);
            Assert.False(statement.AsObject().ContainsKey("NotAction") || statement.AsObject().ContainsKey("NotResource"));
            var actions = Values(statement["Action"]!);
            var resources = Values(statement["Resource"]!);
            Assert.NotEmpty(actions);
            Assert.NotEmpty(resources);
            var target = statement.AsObject().ContainsKey("Condition") ? conditional : grants;
            foreach (var action in actions)
            foreach (var resource in resources)
            {
                if (function.Key != "API")
                {
                    Assert.DoesNotContain("*", action);
                    Assert.NotEqual("*", resource);
                }
                Resolve(resource);
                target.Add((action, resource));
            }
        }
        if (function.Key == "API") CheckApiGrants(grants, role, conditional, directGroupLookup);
        else CheckServiceRole(function, role, grants, conditional);
    }

    private const string MailIdentity = "arn:aws:ses:${region}:${account_id}:identity/${email_from}";

    private static string FixtureLog(string key) =>
        "arn:aws:logs:" + AccountRegion + "log-group:/aws/lambda/" +
        (key == "WORKER" ? "reports-handler" : "report-sender");

    private static TestPolicy ServicePolicy(string key)
    {
        var p = new TestPolicy();
        p.Role["custom_policies"] = new JsonArray(key + "-policy");
        var log = FixtureLog(key);
        p.Add("logs:CreateLogGroup", log);
        p.Add("logs:CreateLogStream", log + ":log-stream:*");
        p.Add("logs:PutLogEvents", log + ":log-stream:*");
        if (key == "WORKER")
        {
            p.Table("Reports", "DescribeTable GetItem PutItem");
            p.Add("sqs:ReceiveMessage", Queue);
            p.Add("sqs:DeleteMessage", Queue);
            p.Add("sqs:GetQueueAttributes", Queue);
        }
        else
        {
            p.Table("Reports", "DescribeTable GetItem Scan");
            p.Table("Locations", "DescribeTable GetItem Scan");
            p.Add("cognito-idp:ListUsersInGroup", Pool);
            p.Add("ses:SendRawEmail", MailIdentity);
        }
        return p;
    }

    private static void InspectServicePolicy(string key, TestPolicy p)
    {
        JsonObject Read(Lambda f)
        {
            if (f.Key == "API") return CorrectedPolicy().Read(f);
            var source = f.Key == key ? p : ServicePolicy(f.Key);
            return new JsonObject
            {
                [f.Role] = source.Role.DeepClone(),
                [f.Key + "-policy"] = new JsonObject
                {
                    ["resource_type"] = "iam_policy",
                    ["policy_content"] = new JsonObject
                    {
                        ["Version"] = "2012-10-17", ["Statement"] = source.Statements.DeepClone()
                    }
                }
            };
        }

        CheckRole(key, Functions.Single(f => f.Key == key), Read);
    }

    private static JsonObject OtherPrincipal() => new()
    {
        ["StringEquals"] = new JsonObject { ["aws:PrincipalArn"] = "arn:aws:iam::111111111111:role/other" }
    };

    [Fact]
    public void R18WorkerValid() => ValidServiceRoles("WORKER");

    [Fact]
    public void R18WorkerRejects() => InvalidServiceRoles("WORKER", "sqs:ReceiveMessage", Queue);

    [Fact]
    public void R18SenderValid() => ValidServiceRoles("SENDER");

    [Fact]
    public void R18SenderRejects() => InvalidServiceRoles("SENDER", "ses:SendRawEmail", MailIdentity);

    private static void ValidServiceRoles(string key)
    {
        InspectServicePolicy(key, ServicePolicy(key));
        var p = ServicePolicy(key);
        p.Role.Add("predefined_policies", new JsonArray());
        p.Role.Add("allowed_accounts", new JsonArray());
        p.Role.Add("trusted_relationships", new JsonObject());
        var log = FixtureLog(key);
        p.Grant("logs:CreateLogGroup", log)["Resource"] = log + ":*";
        foreach (var action in new[] { "logs:CreateLogStream", "logs:PutLogEvents" })
            p.Grant(action, log + ":log-stream:*")["Resource"] = log + ":*";
        if (key == "WORKER")
            p.Grant("dynamodb:PutItem", Db + "Reports")["Action"] = "dynamodb:UpdateItem";
        InspectServicePolicy(key, p);
    }

    private static void InvalidServiceRoles(string key, string action, string arn)
    {
        void Reject(Action<TestPolicy> change, string expected)
        {
            var p = ServicePolicy(key);
            InspectServicePolicy(key, p);
            change(p);
            var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => InspectServicePolicy(key, p));
            Assert.Equal(expected, failure.Message);
        }

        Reject(p => p.Role.Add("predefined_policies", new JsonArray("AmazonSQSFullAccess")),
            "Unexpected role attachment predefined_policies.");
        Reject(p => p.Role.Add("allowed_accounts", new JsonArray("111111111111")),
            "Unexpected role trust allowed_accounts.");
        Reject(p => p.Role.Add("trusted_relationships", new JsonObject { ["Service"] = "ec2.amazonaws.com" }),
            "Unexpected role trust trusted_relationships.");

        Reject(p => p.Remove(action, arn), $"Missing {action} on {arn}.");
        var unverified = $"Unverified condition for {action} on {arn}.";
        Reject(p => p.Grant(action, arn).Add("Condition", OtherPrincipal()), unverified);
        Reject(p =>
        {
            var copy = p.Grant(action, arn).DeepClone().AsObject();
            copy.Add("Condition", OtherPrincipal());
            p.Statements.Add(copy);
        }, unverified);

        var log = FixtureLog(key);
        var streams = log + ":log-stream:*";
        Reject(p => p.Grant("logs:CreateLogGroup", log)["Resource"] = streams,
            $"Missing logs:CreateLogGroup on {log}.\nUnexpected logs:CreateLogGroup on {streams}.");
        foreach (var write in new[] { "logs:CreateLogStream", "logs:PutLogEvents" })
            Reject(p => p.Grant(write, streams)["Resource"] = log,
                $"Missing {write} on {streams}.\nUnexpected {write} on {log}.");
    }

    [Theory]
    [InlineData(true, "PutItem", null)]
    [InlineData(true, "UpdateItem", null)]
    [InlineData(false, "PutItem", "Missing dynamodb:Scan on Reports.")]
    [InlineData(true, null, "Missing dynamodb:PutItem or dynamodb:UpdateItem on ReportsHistory.")]
    public void ApiReportPermissions(bool scan, string? save, string? expectedError)
    {
        var grants = ApiGrantFixture();
        if (scan) grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        if (save != null) grants.Add(("dynamodb:" + save, TableArn + "ReportsHistory"));
        var api = Functions.Single(f => f.Key == "API");
        if (expectedError == null) CheckGrants(api, grants);
        else
        {
            var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
            Assert.Equal(expectedError, error.Message);
        }
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("Dishes", "Missing dynamodb:Scan on Dishes.")]
    [InlineData("Orders", "Missing dynamodb:Scan on Orders.")]
    [InlineData("Locations", "Missing dynamodb:Scan on Locations.")]
    public void ApiCatalogScanPermissions(string? omittedTable, string? expectedError)
    {
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        if (omittedTable != null)
            Assert.True(grants.Remove(("dynamodb:Scan", TableArn + omittedTable)));
        if (omittedTable == "Locations")
            Assert.Contains(("dynamodb:GetItem", TableArn + "Locations"), grants);
        var api = Functions.Single(f => f.Key == "API");
        if (expectedError == null) CheckGrants(api, grants);
        else
        {
            var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
            Assert.Equal(expectedError, error.Message);
        }
    }

    [Theory]
    [InlineData("PutItem", null)]
    [InlineData("UpdateItem", null)]
    [InlineData(null, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Waiters.")]
    public void ApiWaiterWritePermissions(string? save, string? expectedError)
    {
        const string waiters = TableArn + "Waiters";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        Assert.True(grants.Remove(("dynamodb:PutItem", waiters)));
        Assert.DoesNotContain(("dynamodb:UpdateItem", waiters), grants);
        if (save != null) Assert.True(grants.Add(("dynamodb:" + save, waiters)));
        Assert.Contains(("dynamodb:DescribeTable", waiters), grants);
        Assert.Contains(("dynamodb:GetItem", waiters), grants);
        Assert.Contains(("dynamodb:Query", waiters + "/index/*"), grants);
        var api = Functions.Single(f => f.Key == "API");
        if (expectedError == null) CheckGrants(api, grants);
        else
        {
            var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
            Assert.Equal(expectedError, error.Message);
        }
    }

    [Fact]
    public void ApiWaiterDeletePermission()
    {
        const string waiters = TableArn + "Waiters";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        var api = Functions.Single(f => f.Key == "API");
        CheckGrants(api, grants);
        Assert.True(grants.Remove(("dynamodb:DeleteItem", waiters)));
        Assert.Contains(("dynamodb:PutItem", waiters), grants);
        Assert.Contains(("dynamodb:DescribeTable", waiters), grants);
        Assert.Contains(("dynamodb:GetItem", waiters), grants);
        Assert.Contains(("dynamodb:Query", waiters + "/index/*"), grants);
        Assert.Contains(("cognito-idp:AdminRemoveUserFromGroup", PoolArn), grants);
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
        Assert.Equal("Missing dynamodb:DeleteItem on Waiters.", error.Message);
    }

    [Theory]
    [InlineData("PutItem", null)]
    [InlineData("UpdateItem", null)]
    [InlineData(null, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Locations.")]
    public void ApiLocationWritePermissions(string? save, string? expectedError)
    {
        const string locations = TableArn + "Locations";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        Assert.True(grants.Remove(("dynamodb:PutItem", locations)));
        Assert.DoesNotContain(("dynamodb:UpdateItem", locations), grants);
        if (save != null) Assert.True(grants.Add(("dynamodb:" + save, locations)));
        Assert.Contains(("dynamodb:Scan", locations), grants);
        Assert.Contains(("dynamodb:DescribeTable", locations), grants);
        Assert.Contains(("dynamodb:GetItem", locations), grants);
        var api = Functions.Single(f => f.Key == "API");
        if (expectedError == null) CheckGrants(api, grants);
        else
        {
            var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
            Assert.Equal(expectedError, error.Message);
        }
    }

    [Fact]
    public void ApiLocationDeletePermission()
    {
        const string locations = TableArn + "Locations";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        var api = Functions.Single(f => f.Key == "API");
        CheckGrants(api, grants);
        Assert.True(grants.Remove(("dynamodb:DeleteItem", locations)));
        Assert.Contains(("dynamodb:PutItem", locations), grants);
        Assert.Contains(("dynamodb:Scan", locations), grants);
        Assert.Contains(("dynamodb:DescribeTable", locations), grants);
        Assert.Contains(("dynamodb:GetItem", locations), grants);
        Assert.Contains(("dynamodb:DeleteItem", TableArn + "Waiters"), grants);
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
        Assert.Equal("Missing dynamodb:DeleteItem on Locations.", error.Message);
    }

    [Theory]
    [InlineData("PutItem", null)]
    [InlineData("UpdateItem", null)]
    [InlineData(null, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Tables.")]
    public void ApiTableWritePermissions(string? save, string? expectedError)
    {
        const string tables = TableArn + "Tables";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        Assert.True(grants.Remove(("dynamodb:PutItem", tables)));
        Assert.DoesNotContain(("dynamodb:UpdateItem", tables), grants);
        if (save != null) Assert.True(grants.Add(("dynamodb:" + save, tables)));
        Assert.Contains(("dynamodb:DescribeTable", tables), grants);
        Assert.Contains(("dynamodb:GetItem", tables), grants);
        Assert.Contains(("dynamodb:Query", tables + "/index/*"), grants);
        var api = Functions.Single(f => f.Key == "API");
        if (expectedError == null) CheckGrants(api, grants);
        else
        {
            var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
            Assert.Equal(expectedError, error.Message);
        }
    }

    [Fact]
    public void ApiTableDeletePermission()
    {
        const string tables = TableArn + "Tables";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        var api = Functions.Single(f => f.Key == "API");
        CheckGrants(api, grants);
        Assert.True(grants.Remove(("dynamodb:DeleteItem", tables)));
        Assert.Contains(("dynamodb:PutItem", tables), grants);
        Assert.Contains(("dynamodb:DescribeTable", tables), grants);
        Assert.Contains(("dynamodb:GetItem", tables), grants);
        Assert.Contains(("dynamodb:Query", tables + "/index/*"), grants);
        Assert.Contains(("dynamodb:DeleteItem", TableArn + "Waiters"), grants);
        Assert.Contains(("dynamodb:DeleteItem", TableArn + "Locations"), grants);
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
        Assert.Equal("Missing dynamodb:DeleteItem on Tables.", error.Message);
    }

    [Theory]
    [InlineData("PutItem", null)]
    [InlineData("UpdateItem", null)]
    [InlineData(null, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Dishes.")]
    public void ApiDishWritePermissions(string? save, string? expectedError)
    {
        const string dishes = TableArn + "Dishes";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        Assert.True(grants.Remove(("dynamodb:PutItem", dishes)));
        Assert.DoesNotContain(("dynamodb:UpdateItem", dishes), grants);
        if (save != null) Assert.True(grants.Add(("dynamodb:" + save, dishes)));
        Assert.Contains(("dynamodb:DescribeTable", dishes), grants);
        Assert.Contains(("dynamodb:GetItem", dishes), grants);
        Assert.Contains(("dynamodb:BatchGetItem", dishes), grants);
        Assert.Contains(("dynamodb:Scan", dishes), grants);
        var api = Functions.Single(f => f.Key == "API");
        if (expectedError == null) CheckGrants(api, grants);
        else
        {
            var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
            Assert.Equal(expectedError, error.Message);
        }
    }

    [Fact]
    public void ApiDishDeletePermission()
    {
        const string dishes = TableArn + "Dishes";
        var grants = ApiGrantFixture();
        grants.Add(("dynamodb:Scan", TableArn + "Reports"));
        grants.Add(("dynamodb:PutItem", TableArn + "ReportsHistory"));
        var api = Functions.Single(f => f.Key == "API");
        CheckGrants(api, grants);
        Assert.True(grants.Remove(("dynamodb:DeleteItem", dishes)));
        Assert.Contains(("dynamodb:PutItem", dishes), grants);
        Assert.Contains(("dynamodb:DescribeTable", dishes), grants);
        Assert.Contains(("dynamodb:GetItem", dishes), grants);
        Assert.Contains(("dynamodb:BatchGetItem", dishes), grants);
        Assert.Contains(("dynamodb:Scan", dishes), grants);
        Assert.Contains(("dynamodb:DeleteItem", TableArn + "Waiters"), grants);
        Assert.Contains(("dynamodb:DeleteItem", TableArn + "Locations"), grants);
        Assert.Contains(("dynamodb:DeleteItem", TableArn + "Tables"), grants);
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckGrants(api, grants));
        Assert.Equal("Missing dynamodb:DeleteItem on Dishes.", error.Message);
    }

    private static HashSet<(string Action, string Resource)> ApiGrantFixture()
    {
        const string log = "arn:aws:logs:" + AccountRegion + "log-group:/aws/lambda/api-handler";
        var grants = new HashSet<(string Action, string Resource)>
        {
            ("logs:CreateLogGroup", log),
            ("logs:CreateLogStream", log + ":log-stream:*"),
            ("logs:PutLogEvents", log + ":log-stream:*"),
            ("cognito-idp:AdminConfirmSignUp", PoolArn),
            ("cognito-idp:AdminAddUserToGroup", PoolArn),
            ("cognito-idp:AdminRemoveUserFromGroup", PoolArn),
            ("cognito-idp:ListUsers", PoolArn),
            ("cognito-idp:AdminUpdateUserAttributes", PoolArn),
            ("cognito-idp:AdminListGroupsForUser", PoolArn),
            ("s3:PutObject", DishImages), ("s3:PutObject", LocationImages),
            ("s3:GetObject", PrivateImages), ("s3:PutObject", PrivateImages),
            ("sqs:GetQueueUrl", QueueArn), ("sqs:SendMessage", QueueArn),
            ("dynamodb:BatchGetItem", TableArn + "Dishes"),
            ("dynamodb:Scan", TableArn + "Dishes"),
            ("dynamodb:PutItem", TableArn + "Dishes"),
            ("dynamodb:DeleteItem", TableArn + "Dishes"),
            ("dynamodb:Scan", TableArn + "Orders"),
            ("dynamodb:Scan", TableArn + "Locations"),
            ("dynamodb:PutItem", TableArn + "Locations"),
            ("dynamodb:DeleteItem", TableArn + "Locations"),
            ("dynamodb:PutItem", TableArn + "Tables"),
            ("dynamodb:DeleteItem", TableArn + "Tables"),
            ("dynamodb:PutItem", TableArn + "Waiters"),
            ("dynamodb:DeleteItem", TableArn + "Waiters"),
            ("dynamodb:PutItem", TableArn + "Orders"),
            ("dynamodb:UpdateItem", TableArn + "GroupReservations"),
            ("dynamodb:UpdateItem", TableArn + "GuestSessions"),
            ("dynamodb:DeleteItem", TableArn + "GuestSessions"),
            ("dynamodb:PutItem", TableArn + "Reservations"),
            ("dynamodb:Query", TableArn + "Feedback"),
            ("dynamodb:PutItem", TableArn + "Feedback"),
            ("dynamodb:PutItem", TableArn + "ProfileImages"),
            ("dynamodb:PutItem", TableArn + "Notifications"),
            ("dynamodb:Query", TableArn + "ReportsHistory/index/UserIdIndex")
        };
        // Keep ordinary reads in both omission cases so only the missing operation can fail.
        foreach (var table in Tables.Values)
        {
            grants.Add(("dynamodb:DescribeTable", TableArn + table));
            if (table is not ("Feedback" or "Reports" or "ReportsHistory"))
                grants.Add(("dynamodb:GetItem", TableArn + table));
        }
        foreach (var table in new[] { "Tables", "Waiters", "Reservations", "Orders",
                     "GroupReservations", "GuestSessions", "Feedback", "Notifications" })
            grants.Add(("dynamodb:Query", TableArn + table + "/index/*"));
        return grants;
    }

    // The local API policy contract is independent of both the storage manifest and the fixtures.
    private static readonly (string Table, string[] Operations, string[] Indexes)[] ApiAccess =
    [
        ("Locations", ["GetItem", "Scan", "DeleteItem"], []),
        ("Dishes", ["GetItem", "Scan", "BatchGetItem", "DeleteItem"], []),
        ("Tables", ["GetItem", "DeleteItem"], ["locationId-tableNumber-index"]),
        ("Waiters", ["GetItem", "DeleteItem"], ["locationId-index"]),
        ("Reservations", ["GetItem"], ["GSI_ByTableId", "GSI_WaiterId", "GSI_UserId"]),
        ("Orders", ["GetItem", "Scan", "PutItem"], ["GSI_CustomerId", "GSI_ReservationId"]),
        ("GroupReservations", ["GetItem"], ["reservationToken", "reservationId"]),
        ("GuestSessions", ["GetItem", "DeleteItem"], ["groupReservationId", "guestSessionTokenHash"]),
        ("Feedback", ["Query"], ["locationId-createdAt-index"]),
        ("ProfileImages", ["GetItem"], []),
        ("Notifications", ["GetItem"], ["UserIdIndex"]),
        ("Reports", ["Scan"], []),
        ("ReportsHistory", [], ["UserIdIndex"])
    ];

    private const string CatalogImageRoot = "arn:aws:s3:::${imagesBucketName}/assets/img/";
    private const string ProfileImageRoot = "arn:aws:s3:::${profileImagesBucketName}/profile-img/";

    private static void CheckApiGrants(HashSet<(string Action, string Resource)> grants, JsonObject? role,
        HashSet<(string Action, string Resource)> conditional, bool directGroupLookup)
    {
        var missing = new SortedSet<string>(StringComparer.Ordinal);
        var allowed = new HashSet<(string Action, string Resource)>();

        void Require(string diagnostic, params (string Action, string Resource)[] choices)
        {
            allowed.UnionWith(choices);
            // A conditional declaration alone leaves the result unverified.
            if (!grants.Overlaps(choices) && !conditional.Overlaps(choices)) missing.Add(diagnostic);
        }

        void Exact(string action, string arn) => Require($"Missing {action} on {arn}.", (action, arn));

        foreach (var (table, operations, indexes) in ApiAccess)
        {
            var arn = TableArn + table;
            Require($"Missing dynamodb:DescribeTable on {table}.", ("dynamodb:DescribeTable", arn));
            foreach (var operation in operations)
                Require($"Missing dynamodb:{operation} on {table}.", ("dynamodb:" + operation, arn));

            // Orders already requires PutItem. The worker owns aggregate writes to Reports.
            if (table is not ("Orders" or "Reports"))
                Require($"Missing dynamodb:PutItem or dynamodb:UpdateItem on {table}.",
                    ("dynamodb:PutItem", arn), ("dynamodb:UpdateItem", arn));
            foreach (var index in indexes)
                Require($"Missing dynamodb:Query on {table}/index/{index}.",
                    ("dynamodb:Query", arn + "/index/" + index), ("dynamodb:Query", arn + "/index/*"));
        }
        // The order and group writes authorize the transaction's operations. M5e checks atomicity.
        allowed.Add(("dynamodb:UpdateItem", TableArn + "Orders"));

        foreach (var operation in new[] { "AdminConfirmSignUp", "AdminAddUserToGroup", "AdminRemoveUserFromGroup",
                     "ListUsers", "AdminUpdateUserAttributes" })
            Exact("cognito-idp:" + operation, PoolArn);
        allowed.Add(("cognito-idp:AdminGetUser", PoolArn));
        var byUser = ("cognito-idp:AdminListGroupsForUser", PoolArn);
        var byGroup = ("cognito-idp:ListUsersInGroup", PoolArn);
        // Only synthetic controls select direct Cognito lookup. M6c owns the actual identity choice.
        if (directGroupLookup)
            Require($"Missing cognito-idp:AdminListGroupsForUser or cognito-idp:ListUsersInGroup on {PoolArn}.",
                byUser, byGroup);
        else
        {
            allowed.Add(byUser);
            allowed.Add(byGroup);
        }

        Exact("s3:PutObject", CatalogImageRoot + "dishes/*");
        Exact("s3:PutObject", CatalogImageRoot + "locations/*");
        foreach (var action in new[] { "s3:GetObject", "s3:PutObject" })
            Require($"Missing {action} on {ProfileImageRoot}*.",
                (action, ProfileImageRoot + "*"), (action, ProfileImageRoot + "user_*"));
        Exact("sqs:GetQueueUrl", QueueArn);
        Exact("sqs:SendMessage", QueueArn);

        const string logGroup = "arn:aws:logs:" + AccountRegion + "log-group:/aws/lambda/api-handler";
        Require($"Missing logs:CreateLogGroup on {logGroup}.",
            ("logs:CreateLogGroup", logGroup), ("logs:CreateLogGroup", logGroup + ":*"));
        foreach (var action in new[] { "logs:CreateLogStream", "logs:PutLogEvents" })
            Require($"Missing {action} on {logGroup}:log-stream:*.",
                (action, logGroup + ":log-stream:*"), (action, logGroup + ":*"));

        ReportRoleFindings(role, grants, conditional, allowed, missing);
    }

    private static void ReportRoleFindings(JsonObject? role,
        HashSet<(string Action, string Resource)> grants, HashSet<(string Action, string Resource)> conditional,
        HashSet<(string Action, string Resource)> allowed, SortedSet<string> missing)
    {
        var excessive = new SortedSet<string>(StringComparer.Ordinal);
        var unverified = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var pair in grants)
            if (!allowed.Contains(pair)) excessive.Add($"Unexpected {pair.Action} on {pair.Resource}.");
        foreach (var pair in conditional)
            unverified.Add($"Unverified condition for {pair.Action} on {pair.Resource}.");
        if (role != null)
        {
            foreach (var key in new[] { "predefined_policies", "allowed_accounts", "trusted_relationships" })
            {
                if (!role.TryGetPropertyValue(key, out var value)) continue;
                if (key == "trusted_relationships" ? value is JsonObject { Count: 0 } : value is JsonArray { Count: 0 })
                    continue;
                excessive.Add(key == "predefined_policies"
                    ? "Unexpected role attachment predefined_policies."
                    : $"Unexpected role trust {key}.");
            }
        }

        var findings = missing.Concat(excessive).Concat(unverified).ToArray();
        if (findings.Length != 0) throw new Xunit.Sdk.XunitException(string.Join("\n", findings));
    }

    private static void CheckGrants(Lambda function, HashSet<(string Action, string Resource)> grants)
    {
        Assert.Equal("API", function.Key);
        CheckApiGrants(grants, null, [], directGroupLookup: false);
    }

    private static void CheckServiceRole(Lambda function, JsonObject role,
        HashSet<(string Action, string Resource)> grants, HashSet<(string Action, string Resource)> conditional)
    {
        var missing = new SortedSet<string>(StringComparer.Ordinal);
        var allowed = new HashSet<(string Action, string Resource)>();

        void Require(string action, string target, params (string Action, string Resource)[] alternatives)
        {
            var choices = alternatives.Append((action, target)).ToArray();
            allowed.UnionWith(choices);
            if (!grants.Overlaps(choices) && !conditional.Overlaps(choices))
                missing.Add($"Missing {action} on {target}.");
        }

        var log = "arn:aws:logs:" + AccountRegion + "log-group:/aws/lambda/" + function.Name;
        Require("logs:CreateLogGroup", log, ("logs:CreateLogGroup", log + ":*"));
        foreach (var action in new[] { "logs:CreateLogStream", "logs:PutLogEvents" })
            Require(action, log + ":log-stream:*", (action, log + ":*"));

        string[] tables = function.Key == "WORKER" ? ["Reports"] : ["Reports", "Locations"];
        foreach (var table in tables)
        {
            var arn = TableArn + table;
            Require("dynamodb:DescribeTable", arn);
            Require("dynamodb:GetItem", arn);
            allowed.Add(("dynamodb:BatchGetItem", arn));
            allowed.Add(("dynamodb:Query", arn));
            if (function.Key == "SENDER") Require("dynamodb:Scan", arn);
            else allowed.Add(("dynamodb:Scan", arn));
        }

        if (function.Key == "WORKER")
        {
            foreach (var action in new[] { "sqs:ReceiveMessage", "sqs:DeleteMessage", "sqs:GetQueueAttributes" })
                Require(action, QueueArn);
            Require("dynamodb:PutItem", TableArn + "Reports", ("dynamodb:UpdateItem", TableArn + "Reports"));
        }
        else
        {
            Require("cognito-idp:ListUsersInGroup", PoolArn);
            Require("ses:SendRawEmail", SenderArn);
        }
        ReportRoleFindings(role, grants, conditional, allowed, missing);
    }
}
