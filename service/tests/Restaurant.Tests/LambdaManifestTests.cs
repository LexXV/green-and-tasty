using System.Text.Json.Nodes;
using System.Xml.Linq;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.Lambda.SQSEvents;

namespace Restaurant.Tests;

public class LambdaManifestTests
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
    private const string CatalogObjects = "arn:aws:s3:::${imagesBucketName}/*";
    private const string ProfileObjects = "arn:aws:s3:::${profileImagesBucketName}/*";

    private static string[] Values(JsonNode node) => node is JsonArray array
        ? array.Select(n => n!.GetValue<string>()).ToArray() : [node.GetValue<string>()];

    private static void CheckRole(string id, Lambda function)
    {
        const string filename = "deployment_resources.json";
        var manifest = function.Read(id, filename);
        var role = manifest[function.Role]!.AsObject();
        Assert.Equal("iam_role", (string?)role["resource_type"]);
        Assert.Equal("lambda", (string?)role["principal_service"]);
        var policyName = Assert.Single(role["custom_policies"]!.AsArray())!.GetValue<string>();
        Assert.False(string.IsNullOrWhiteSpace(policyName));
        Assert.Equal(new[] { function.Role, policyName }.Order(), manifest.Select(pair => pair.Key).Order());
        foreach (var other in Functions.Where(f => f != function))
            Assert.False(other.Read(id, filename).ContainsKey(policyName), $"{id} shared policy name {policyName}.");
        var policy = manifest[policyName]!;
        Assert.Equal("iam_policy", (string?)policy["resource_type"]);
        var content = policy["policy_content"]!;
        Assert.Equal("2012-10-17", (string?)content["Version"]);
        var grants = new HashSet<(string Action, string Resource)>();
        foreach (var statement in content["Statement"]!.AsArray())
        {
            Assert.Equal("Allow", (string?)statement!["Effect"]);
            Assert.False(statement.AsObject().ContainsKey("NotAction") || statement.AsObject().ContainsKey("NotResource"));
            var actions = Values(statement["Action"]!);
            var resources = Values(statement["Resource"]!);
            Assert.NotEmpty(actions);
            Assert.NotEmpty(resources);
            foreach (var action in actions)
            foreach (var resource in resources)
            {
                Assert.DoesNotContain("*", action);
                Assert.NotEqual("*", resource);
                Resolve(resource);
                grants.Add((action, resource));
            }
        }
        CheckGrants(function, grants);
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
            ("s3:GetObject", CatalogObjects), ("s3:PutObject", CatalogObjects),
            ("s3:GetObject", ProfileObjects), ("s3:PutObject", ProfileObjects),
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
            ("dynamodb:Query", TableArn + "ReportsHistory/index/UserIdIndex")
        };
        // Keep ordinary reads in both omission cases so only the missing operation can fail.
        foreach (var table in Tables.Values)
        {
            grants.Add(("dynamodb:DescribeTable", TableArn + table));
            grants.Add(("dynamodb:GetItem", TableArn + table));
        }
        foreach (var table in new[] { "Tables", "Waiters", "Reservations", "Orders",
                     "GroupReservations", "GuestSessions", "Feedback", "Notifications" })
            grants.Add(("dynamodb:Query", TableArn + table + "/index/*"));
        return grants;
    }

    private static void CheckGrants(Lambda function, HashSet<(string Action, string Resource)> grants)
    {
        var log = "arn:aws:logs:" + AccountRegion + "log-group:/aws/lambda/" + function.Name;
        string[] mapped = function.Key switch
        {
            "WORKER" => ["Reports"], "SENDER" => ["Reports", "Locations"], _ => Tables.Values.ToArray()
        };
        var tables = mapped.Select(name => TableArn + name).ToHashSet();
        var indexes = new HashSet<string>();
        if (function.Key == "API")
        {
            foreach (var (name, table) in GatewayFixture.ReadObject(Path.Combine(GatewayFixture.Service, "deployment_resources.json")))
            {
                if (table!["global_indexes"] is not JsonArray list) continue;
                foreach (var index in list) indexes.Add(TableArn + name + "/index/" + (string?)index!["name"]);
            }
        }
        var logTargets = new[] { log, log + ":*", log + ":log-stream:*" };
        Assert.Contains(grants, g => g.Action == "logs:CreateLogGroup" && logTargets.Contains(g.Resource));
        foreach (var action in new[] { "logs:CreateLogStream", "logs:PutLogEvents" })
            Assert.Contains(grants, g => g.Action == action && logTargets[1..].Contains(g.Resource));
        foreach (var table in tables) Assert.Contains(("dynamodb:DescribeTable", table), grants);
        foreach (var (action, resource) in grants)
        {
            var permitted = action switch
            {
                "logs:CreateLogGroup" or "logs:CreateLogStream" or "logs:PutLogEvents" => logTargets.Contains(resource),
                "dynamodb:DescribeTable" or "dynamodb:GetItem" or "dynamodb:BatchGetItem" => tables.Contains(resource),
                "dynamodb:Scan" or "dynamodb:Query" => tables.Contains(resource) || indexes.Contains(resource) ||
                    indexes.Any(index => index[..(index.LastIndexOf('/') + 1)] + "*" == resource),
                "dynamodb:UpdateItem" or "dynamodb:PutItem" => function.Key != "SENDER" && tables.Contains(resource),
                "dynamodb:DeleteItem" or "dynamodb:ConditionCheckItem" or "dynamodb:TransactWriteItems" =>
                    function.Key == "API" && tables.Contains(resource),
                "sqs:GetQueueUrl" or "sqs:SendMessage" => function.Key == "API" && resource == QueueArn,
                "sqs:GetQueueAttributes" => function.Key != "SENDER" && resource == QueueArn,
                "sqs:ReceiveMessage" or "sqs:DeleteMessage" => function.Key == "WORKER" && resource == QueueArn,
                "ses:SendRawEmail" => function.Key == "SENDER" && resource == SenderArn,
                "s3:GetObject" or "s3:PutObject" or "s3:DeleteObject" =>
                    function.Key == "API" && resource is CatalogObjects or ProfileObjects,
                "cognito-idp:ListUsersInGroup" => function.Key != "WORKER" && resource == PoolArn,
                "cognito-idp:AdminConfirmSignUp" or "cognito-idp:AdminAddUserToGroup" or
                "cognito-idp:AdminRemoveUserFromGroup" or "cognito-idp:AdminGetUser" or "cognito-idp:ListUsers" or
                "cognito-idp:AdminUpdateUserAttributes" or "cognito-idp:AdminListGroupsForUser" =>
                    function.Key == "API" && resource == PoolArn,
                _ => false
            };
            Assert.True(permitted, $"{function.Role} unexpected {action} on {resource}.");
        }
        switch (function.Key)
        {
            case "API":
                foreach (var action in new[] { "AdminConfirmSignUp", "AdminAddUserToGroup", "AdminRemoveUserFromGroup", "ListUsers" })
                    Assert.Contains(("cognito-idp:" + action, PoolArn), grants);
                foreach (var bucket in new[] { CatalogObjects, ProfileObjects })
                {
                    Assert.Contains(("s3:GetObject", bucket), grants);
                    Assert.Contains(("s3:PutObject", bucket), grants);
                }
                Assert.Contains(("sqs:GetQueueUrl", QueueArn), grants);
                Assert.Contains(("sqs:SendMessage", QueueArn), grants);
                Assert.Contains(("dynamodb:BatchGetItem", TableArn + "Dishes"), grants);
                foreach (var table in new[] { "Dishes", "Orders", "Locations" })
                {
                    var scansTable = grants.Contains(("dynamodb:Scan", TableArn + table));
                    Assert.True(scansTable, $"Missing dynamodb:Scan on {table}.");
                }
                var scansReports = grants.Contains(("dynamodb:Scan", TableArn + "Reports"));
                Assert.True(scansReports, "Missing dynamodb:Scan on Reports.");
                var savesHistory = grants.Contains(("dynamodb:PutItem", TableArn + "ReportsHistory")) ||
                                   grants.Contains(("dynamodb:UpdateItem", TableArn + "ReportsHistory"));
                Assert.True(savesHistory, "Missing dynamodb:PutItem or dynamodb:UpdateItem on ReportsHistory.");
                var savesWaiter = grants.Contains(("dynamodb:PutItem", TableArn + "Waiters")) ||
                                  grants.Contains(("dynamodb:UpdateItem", TableArn + "Waiters"));
                Assert.True(savesWaiter, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Waiters.");
                var deletesWaiter = grants.Contains(("dynamodb:DeleteItem", TableArn + "Waiters"));
                Assert.True(deletesWaiter, "Missing dynamodb:DeleteItem on Waiters.");
                var savesLocation = grants.Contains(("dynamodb:PutItem", TableArn + "Locations")) ||
                                    grants.Contains(("dynamodb:UpdateItem", TableArn + "Locations"));
                Assert.True(savesLocation, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Locations.");
                var deletesLocation = grants.Contains(("dynamodb:DeleteItem", TableArn + "Locations"));
                Assert.True(deletesLocation, "Missing dynamodb:DeleteItem on Locations.");
                var savesTable = grants.Contains(("dynamodb:PutItem", TableArn + "Tables")) ||
                                 grants.Contains(("dynamodb:UpdateItem", TableArn + "Tables"));
                Assert.True(savesTable, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Tables.");
                var deletesTable = grants.Contains(("dynamodb:DeleteItem", TableArn + "Tables"));
                Assert.True(deletesTable, "Missing dynamodb:DeleteItem on Tables.");
                var savesDish = grants.Contains(("dynamodb:PutItem", TableArn + "Dishes")) ||
                                grants.Contains(("dynamodb:UpdateItem", TableArn + "Dishes"));
                Assert.True(savesDish, "Missing dynamodb:PutItem or dynamodb:UpdateItem on Dishes.");
                var deletesDish = grants.Contains(("dynamodb:DeleteItem", TableArn + "Dishes"));
                Assert.True(deletesDish, "Missing dynamodb:DeleteItem on Dishes.");
                foreach (var table in tables)
                    Assert.Contains(grants, g => g.Resource == table &&
                        g.Action is "dynamodb:GetItem" or "dynamodb:Scan" or "dynamodb:Query");
                foreach (var index in indexes)
                    Assert.Contains(grants, g => g.Action == "dynamodb:Query" &&
                        (g.Resource == index || g.Resource == index[..(index.LastIndexOf('/') + 1)] + "*"));
                // Check the individual writes needed inside a transaction as well
                // as the table targets. The transaction spans order and group state.
                Assert.Contains(("dynamodb:PutItem", TableArn + "Orders"), grants);
                foreach (var table in new[] { "Orders", "GroupReservations", "GuestSessions" })
                    Assert.Contains(grants, g => g.Resource == TableArn + table &&
                        g.Action is "dynamodb:UpdateItem" or "dynamodb:PutItem");
                break;
            case "WORKER":
                foreach (var action in new[] { "sqs:ReceiveMessage", "sqs:DeleteMessage", "sqs:GetQueueAttributes" })
                    Assert.Contains((action, QueueArn), grants);
                Assert.Contains(("dynamodb:GetItem", TableArn + "Reports"), grants);
                Assert.Contains(grants, g => g.Action is "dynamodb:PutItem" or "dynamodb:UpdateItem");
                break;
            case "SENDER":
                foreach (var table in tables)
                {
                    Assert.Contains(("dynamodb:Scan", table), grants);
                    Assert.Contains(("dynamodb:GetItem", table), grants);
                }
                Assert.Contains(("cognito-idp:ListUsersInGroup", PoolArn), grants);
                Assert.Contains(("ses:SendRawEmail", SenderArn), grants);
                break;
        }
    }
}
