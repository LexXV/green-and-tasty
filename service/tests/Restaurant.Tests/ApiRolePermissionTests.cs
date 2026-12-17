using System.Text.Json.Nodes;
using Xunit.Sdk;

namespace Restaurant.Tests;

public partial class LambdaManifestTests
{
    // Test inputs are independent of the checker, the deployed inventory and the case list.
    private const string Db = "arn:aws:dynamodb:${region}:${account_id}:table/";
    private const string Pool = "arn:aws:cognito-idp:${region}:${account_id}:userpool/${pool_id}";
    private const string Queue = "arn:aws:sqs:${region}:${account_id}:${reports_queue_name}";
    private const string Log = "arn:aws:logs:${region}:${account_id}:log-group:/aws/lambda/api-handler";
    private const string Catalog = "arn:aws:s3:::${imagesBucketName}/";
    private const string Profiles = "arn:aws:s3:::${profileImagesBucketName}/";
    private const string DishImages = Catalog + "assets/img/dishes/*";
    private const string LocationImages = Catalog + "assets/img/locations/*";
    private const string PrivateImages = Profiles + "profile-img/*";
    private const string UserImages = Profiles + "profile-img/user_*";
    private const string Membership = "cognito-idp:AdminListGroupsForUser";

    private sealed class TestPolicy
    {
        internal JsonObject Role { get; } = new()
        {
            ["resource_type"] = "iam_role",
            ["principal_service"] = "lambda",
            ["custom_policies"] = new JsonArray("api-policy")
        };
        internal JsonArray Statements { get; } = [];

        internal JsonObject Read(Lambda function)
        {
            if (function.Key != "API") return new JsonObject();
            return new JsonObject
            {
                ["api-handler-role"] = Role.DeepClone(),
                ["api-policy"] = new JsonObject
                {
                    ["resource_type"] = "iam_policy",
                    ["policy_content"] = new JsonObject
                    {
                        ["Version"] = "2012-10-17", ["Statement"] = Statements.DeepClone()
                    }
                }
            };
        }

        // A mutation must identify one literal grant before any array-valued statement is added.
        private IEnumerable<JsonObject> Matching(string action, string arn) =>
            Statements.OfType<JsonObject>().Where(s =>
                (string?)s["Action"] == action && (string?)s["Resource"] == arn);

        internal void Add(string action, string arn)
        {
            Assert.Empty(Matching(action, arn));
            Statements.Add(new JsonObject { ["Effect"] = "Allow", ["Action"] = action, ["Resource"] = arn });
        }

        internal void Table(string table, string actions)
        {
            foreach (var action in actions.Split(' ')) Add("dynamodb:" + action, Db + table);
        }

        internal JsonObject Grant(string action, string arn) => Assert.Single(Matching(action, arn));

        internal void Remove(string action, string arn)
        {
            Assert.True(Statements.Remove(Grant(action, arn)));
            Assert.Empty(Matching(action, arn));
        }
    }

    private static TestPolicy CommonPolicy()
    {
        var p = new TestPolicy();
        p.Add("logs:CreateLogGroup", Log);
        p.Add("logs:CreateLogStream", Log + ":log-stream:*");
        p.Add("logs:PutLogEvents", Log + ":log-stream:*");
        p.Add("cognito-idp:AdminConfirmSignUp", Pool);
        p.Add("cognito-idp:AdminAddUserToGroup", Pool);
        p.Add("cognito-idp:AdminRemoveUserFromGroup", Pool);
        p.Add("cognito-idp:ListUsers", Pool);
        p.Add("cognito-idp:AdminUpdateUserAttributes", Pool);
        p.Add("cognito-idp:AdminListGroupsForUser", Pool);
        p.Add("sqs:GetQueueUrl", Queue);
        p.Add("sqs:SendMessage", Queue);
        p.Table("Locations", "DescribeTable GetItem Scan PutItem DeleteItem");
        p.Table("Dishes", "DescribeTable GetItem Scan BatchGetItem PutItem DeleteItem");
        p.Table("Tables", "DescribeTable GetItem PutItem DeleteItem");
        p.Table("Waiters", "DescribeTable GetItem PutItem DeleteItem");
        p.Table("Reservations", "DescribeTable GetItem PutItem");
        p.Table("Orders", "DescribeTable GetItem Scan PutItem");
        p.Table("GroupReservations", "DescribeTable GetItem PutItem");
        p.Table("GuestSessions", "DescribeTable GetItem PutItem DeleteItem");
        p.Table("Feedback", "DescribeTable Query PutItem");
        p.Table("ProfileImages", "DescribeTable GetItem PutItem");
        p.Table("Notifications", "DescribeTable GetItem PutItem");
        p.Table("Reports", "DescribeTable Scan");
        p.Table("ReportsHistory", "DescribeTable PutItem");
        p.Add("dynamodb:Query", Db + "Tables/index/locationId-tableNumber-index");
        p.Add("dynamodb:Query", Db + "Waiters/index/locationId-index");
        p.Add("dynamodb:Query", Db + "Reservations/index/GSI_ByTableId");
        p.Add("dynamodb:Query", Db + "Reservations/index/GSI_WaiterId");
        p.Add("dynamodb:Query", Db + "Reservations/index/GSI_UserId");
        p.Add("dynamodb:Query", Db + "Orders/index/GSI_CustomerId");
        p.Add("dynamodb:Query", Db + "Orders/index/GSI_ReservationId");
        p.Add("dynamodb:Query", Db + "GroupReservations/index/reservationToken");
        p.Add("dynamodb:Query", Db + "GroupReservations/index/reservationId");
        p.Add("dynamodb:Query", Db + "GuestSessions/index/groupReservationId");
        p.Add("dynamodb:Query", Db + "GuestSessions/index/guestSessionTokenHash");
        p.Add("dynamodb:Query", Db + "Feedback/index/locationId-createdAt-index");
        p.Add("dynamodb:Query", Db + "Notifications/index/UserIdIndex");
        p.Add("dynamodb:Query", Db + "ReportsHistory/index/UserIdIndex");
        return p;
    }

    private static TestPolicy LegacyPolicy()
    {
        var p = CommonPolicy();
        p.Add("dynamodb:GetItem", Db + "ReportsHistory");
        p.Add("s3:GetObject", Catalog + "*");
        p.Add("s3:PutObject", Catalog + "*");
        p.Add("s3:GetObject", Profiles + "*");
        p.Add("s3:PutObject", Profiles + "*");
        return p;
    }

    private static TestPolicy CorrectedPolicy()
    {
        var p = CommonPolicy();
        p.Add("s3:PutObject", DishImages);
        p.Add("s3:PutObject", LocationImages);
        p.Add("s3:GetObject", PrivateImages);
        p.Add("s3:PutObject", PrivateImages);
        return p;
    }

    private static void AssertApiPolicy(TestPolicy policy) =>
        CheckRole("synthetic API policy", Functions.Single(f => f.Key == "API"), policy.Read, directGroupLookup: true);

    private sealed record Omission(string Action, string Arn, string Diagnostic);

    // Keep case keys short so the runner preserves them in both the TRX and console output.
    private static readonly string[] SaveCases =
    [
        "Locations", "Dishes", "Tables", "Waiters", "Reservations", "GroupReservations",
        "GuestSessions", "Feedback", "ProfileImages", "Notifications", "ReportsHistory"
    ];

    private static Dictionary<string, Omission> OmissionCases()
    {
        var cases = new Dictionary<string, Omission>(StringComparer.Ordinal);
        void Table(string action, params string[] tables)
        {
            foreach (var table in tables)
                cases.Add(action + "." + table, new("dynamodb:" + action, Db + table,
                    $"Missing dynamodb:{action} on {table}."));
        }
        void Index(string key, string resource) =>
            cases.Add("index." + key, new("dynamodb:Query", Db + resource, $"Missing dynamodb:Query on {resource}."));
        void Exact(string action, string arn) =>
            cases.Add(action, new(action, arn, $"Missing {action} on {arn}."));

        Table("DescribeTable", "Locations", "Dishes", "Tables", "Waiters", "Reservations", "Orders",
            "GroupReservations", "GuestSessions", "Feedback", "ProfileImages", "Notifications", "Reports", "ReportsHistory");
        Table("GetItem", "Locations", "Dishes", "Tables", "Waiters", "Reservations", "Orders",
            "GroupReservations", "GuestSessions", "ProfileImages", "Notifications");
        Table("Scan", "Locations", "Dishes", "Orders", "Reports");
        Table("BatchGetItem", "Dishes");
        Table("Query", "Feedback");
        Table("PutItem", "Orders");
        Table("DeleteItem", "Locations", "Dishes", "Tables", "Waiters", "GuestSessions");
        foreach (var table in SaveCases)
            cases.Add("save." + table, new("dynamodb:PutItem", Db + table,
                $"Missing dynamodb:PutItem or dynamodb:UpdateItem on {table}."));

        Index("tables", "Tables/index/locationId-tableNumber-index");
        Index("waiters", "Waiters/index/locationId-index");
        Index("booking-table", "Reservations/index/GSI_ByTableId");
        Index("booking-waiter", "Reservations/index/GSI_WaiterId");
        Index("booking-customer", "Reservations/index/GSI_UserId");
        Index("order-customer", "Orders/index/GSI_CustomerId");
        Index("order-reservation", "Orders/index/GSI_ReservationId");
        Index("group-token", "GroupReservations/index/reservationToken");
        Index("group-reservation", "GroupReservations/index/reservationId");
        Index("session-group", "GuestSessions/index/groupReservationId");
        Index("session-token", "GuestSessions/index/guestSessionTokenHash");
        Index("feedback", "Feedback/index/locationId-createdAt-index");
        Index("notice-user", "Notifications/index/UserIdIndex");
        Index("history-user", "ReportsHistory/index/UserIdIndex");

        Exact("cognito-idp:AdminConfirmSignUp", Pool);
        Exact("cognito-idp:AdminAddUserToGroup", Pool);
        Exact("cognito-idp:AdminRemoveUserFromGroup", Pool);
        Exact("cognito-idp:ListUsers", Pool);
        Exact("cognito-idp:AdminUpdateUserAttributes", Pool);
        cases.Add("group-lookup", new(Membership, Pool,
            $"Missing cognito-idp:AdminListGroupsForUser or cognito-idp:ListUsersInGroup on {Pool}."));
        Exact("sqs:GetQueueUrl", Queue);
        Exact("sqs:SendMessage", Queue);
        Exact("logs:CreateLogGroup", Log);
        Exact("logs:CreateLogStream", Log + ":log-stream:*");
        Exact("logs:PutLogEvents", Log + ":log-stream:*");
        cases.Add("put-dishes", new("s3:PutObject", DishImages, $"Missing s3:PutObject on {DishImages}."));
        cases.Add("put-locations", new("s3:PutObject", LocationImages, $"Missing s3:PutObject on {LocationImages}."));
        cases.Add("get-profile", new("s3:GetObject", PrivateImages, $"Missing s3:GetObject on {PrivateImages}."));
        cases.Add("put-profile", new("s3:PutObject", PrivateImages, $"Missing s3:PutObject on {PrivateImages}."));
        return cases;
    }

    public static IEnumerable<object[]> ApiOmissionKeys => OmissionCases().Keys.Select(key => new object[] { key });

    [Theory]
    [MemberData(nameof(ApiOmissionKeys))]
    public void ApiRequiredPermission(string key)
    {
        var expected = OmissionCases()[key];
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        p.Remove(expected.Action, expected.Arn);
        if (key == "group-lookup")
            CheckRole("no implementation selected", Functions.Single(f => f.Key == "API"), p.Read);
        var error = Assert.ThrowsAny<XunitException>(() => AssertApiPolicy(p));
        Assert.Equal(expected.Diagnostic, error.Message);
    }

    public static IEnumerable<object[]> ApiSaveKeys => SaveCases.Select(table => new object[] { table });

    [Theory]
    [MemberData(nameof(ApiSaveKeys))]
    public void ApiUpdateAlone(string table)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        p.Remove("dynamodb:PutItem", Db + table);
        p.Add("dynamodb:UpdateItem", Db + table);
        AssertApiPolicy(p);
    }

    [Theory]
    [InlineData("Tables")]
    [InlineData("Waiters")]
    [InlineData("Reservations")]
    [InlineData("GroupReservations")]
    [InlineData("GuestSessions")]
    [InlineData("ProfileImages")]
    [InlineData("Notifications")]
    [InlineData("Feedback")]
    public void ApiSubstitution(string table)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        var read = table == "Feedback" ? "Query" : "GetItem";
        var substitute = table == "Feedback" ? "GetItem" : "Query";
        p.Remove("dynamodb:" + read, Db + table);
        p.Table(table, substitute);
        var error = Assert.ThrowsAny<XunitException>(() => AssertApiPolicy(p));
        Assert.Equal($"Missing dynamodb:{read} on {table}.\nUnexpected dynamodb:{substitute} on {Db}{table}.", error.Message);
    }

    [Theory]
    [InlineData("history-index-only")]
    [InlineData("no-catalog-get")]
    [InlineData("catalog-prefixes")]
    [InlineData("profile-get")]
    [InlineData("profile-put")]
    public void ApiNarrowPolicy(string key)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        switch (key)
        {
            case "history-index-only":
                p.Grant("dynamodb:Query", Db + "ReportsHistory/index/UserIdIndex");
                Assert.DoesNotContain(p.Statements.OfType<JsonObject>(), s =>
                    (string?)s["Resource"] == Db + "ReportsHistory" &&
                    (string?)s["Action"] is "dynamodb:GetItem" or "dynamodb:Query" or "dynamodb:Scan");
                break;
            case "no-catalog-get":
                p.Grant("s3:PutObject", DishImages);
                p.Grant("s3:PutObject", LocationImages);
                Assert.DoesNotContain(p.Statements.OfType<JsonObject>(), s =>
                    (string?)s["Action"] == "s3:GetObject" &&
                    s["Resource"]!.GetValue<string>().StartsWith(Catalog, StringComparison.Ordinal));
                break;
            case "catalog-prefixes":
                p.Remove("s3:PutObject", DishImages);
                p.Remove("s3:PutObject", LocationImages);
                p.Statements.Add(new JsonObject
                {
                    ["Effect"] = "Allow", ["Action"] = "s3:PutObject",
                    ["Resource"] = new JsonArray(DishImages, LocationImages)
                });
                break;
            case "profile-get":
                p.Remove("s3:GetObject", PrivateImages);
                p.Add("s3:GetObject", UserImages);
                break;
            case "profile-put":
                p.Remove("s3:PutObject", PrivateImages);
                p.Add("s3:PutObject", UserImages);
                break;
            default: throw new ArgumentOutOfRangeException(nameof(key));
        }
        AssertApiPolicy(p);
    }

    private static readonly Dictionary<string, (string Action, string Arn)> ExcessGrants = new()
    {
        ["delete-booking"] = ("dynamodb:DeleteItem", Db + "Reservations"),
        ["delete-order"] = ("dynamodb:DeleteItem", Db + "Orders"),
        ["delete-group"] = ("dynamodb:DeleteItem", Db + "GroupReservations"),
        ["delete-feedback"] = ("dynamodb:DeleteItem", Db + "Feedback"),
        ["put-reports"] = ("dynamodb:PutItem", Db + "Reports"),
        ["update-reports"] = ("dynamodb:UpdateItem", Db + "Reports"),
        ["scan-profiles"] = ("dynamodb:Scan", Db + "ProfileImages"),
        ["batch-bookings"] = ("dynamodb:BatchGetItem", Db + "Reservations"),
        ["query-locations"] = ("dynamodb:Query", Db + "Locations"),
        ["scan-index"] = ("dynamodb:Scan", Db + "Feedback/index/locationId-createdAt-index"),
        ["transaction"] = ("dynamodb:TransactWriteItems", Db + "Orders"),
        ["condition-check"] = ("dynamodb:ConditionCheckItem", Db + "GroupReservations"),
        ["delete-catalog"] = ("s3:DeleteObject", DishImages),
        ["delete-profile"] = ("s3:DeleteObject", PrivateImages),
        ["broad-catalog-get"] = ("s3:GetObject", Catalog + "*"),
        ["broad-catalog-put"] = ("s3:PutObject", Catalog + "*"),
        ["broad-profile-get"] = ("s3:GetObject", Profiles + "*"),
        ["broad-profile-put"] = ("s3:PutObject", Profiles + "*"),
        ["queue-attributes"] = ("sqs:GetQueueAttributes", Queue)
    };

    public static IEnumerable<object[]> ApiExcessKeys => ExcessGrants.Keys.Select(key => new object[] { key });

    [Theory]
    [MemberData(nameof(ApiExcessKeys))]
    public void ApiExcessPermission(string key)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        var (action, arn) = ExcessGrants[key];
        p.Add(action, arn);
        var error = Assert.ThrowsAny<XunitException>(() => AssertApiPolicy(p));
        Assert.Equal($"Unexpected {action} on {arn}.", error.Message);
    }

    [Theory]
    [InlineData("stream-only")]
    [InlineData("cross-product")]
    [InlineData("condition")]
    [InlineData("managed-policy")]
    [InlineData("other-account")]
    [InlineData("other-trust")]
    public void ApiInvalidScope(string key)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        string expected;
        switch (key)
        {
            case "stream-only":
                p.Remove("logs:CreateLogGroup", Log);
                p.Add("logs:CreateLogGroup", Log + ":log-stream:*");
                expected = $"Missing logs:CreateLogGroup on {Log}.\nUnexpected logs:CreateLogGroup on {Log}:log-stream:*.";
                break;
            case "cross-product":
                p.Statements.Add(new JsonObject
                {
                    ["Effect"] = "Allow", ["Action"] = new JsonArray("dynamodb:Scan", "dynamodb:PutItem"),
                    ["Resource"] = new JsonArray(Db + "Dishes", Db + "Reports")
                });
                expected = $"Unexpected dynamodb:PutItem on {Db}Reports.";
                break;
            case "condition":
                p.Grant("sqs:SendMessage", Queue)["Condition"] = new JsonObject
                {
                    ["StringEquals"] = new JsonObject { ["aws:PrincipalArn"] = "arn:aws:iam::111111111111:role/other" }
                };
                expected = $"Unverified condition for sqs:SendMessage on {Queue}.";
                break;
            case "managed-policy":
                p.Role["predefined_policies"] = new JsonArray("AmazonSQSFullAccess");
                expected = "Unexpected role attachment predefined_policies.";
                break;
            case "other-account":
                p.Role["allowed_accounts"] = new JsonArray("111111111111");
                expected = "Unexpected role trust allowed_accounts.";
                break;
            case "other-trust":
                p.Role["trusted_relationships"] = new JsonObject { ["Service"] = "ec2.amazonaws.com" };
                expected = "Unexpected role trust trusted_relationships.";
                break;
            default: throw new ArgumentOutOfRangeException(nameof(key));
        }
        var error = Assert.ThrowsAny<XunitException>(() => AssertApiPolicy(p));
        Assert.Equal(expected, error.Message);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ApiMultipleFindings(bool reverse)
    {
        var p = LegacyPolicy();
        var legacy = Assert.ThrowsAny<XunitException>(() => AssertApiPolicy(p));
        Assert.Equal(string.Join("\n", new[]
        {
            $"Missing s3:GetObject on {PrivateImages}.",
            $"Missing s3:PutObject on {DishImages}.",
            $"Missing s3:PutObject on {LocationImages}.",
            $"Missing s3:PutObject on {PrivateImages}.",
            $"Unexpected dynamodb:GetItem on {Db}ReportsHistory.",
            $"Unexpected s3:GetObject on {Catalog}*.",
            $"Unexpected s3:GetObject on {Profiles}*.",
            $"Unexpected s3:PutObject on {Catalog}*.",
            $"Unexpected s3:PutObject on {Profiles}*."
        }), legacy.Message);
        p.Remove("dynamodb:PutItem", Db + "Reservations");
        p.Remove("dynamodb:DeleteItem", Db + "GuestSessions");
        p.Add("dynamodb:DeleteItem", Db + "Reservations");
        p.Add("sqs:GetQueueAttributes", Queue);
        if (reverse)
        {
            var statements = p.Statements.Reverse().ToArray();
            p.Statements.Clear();
            foreach (var statement in statements) p.Statements.Add(statement);
        }
        var error = Assert.ThrowsAny<XunitException>(() => AssertApiPolicy(p));
        Assert.Equal(string.Join("\n", new[]
        {
            "Missing dynamodb:DeleteItem on GuestSessions.",
            "Missing dynamodb:PutItem or dynamodb:UpdateItem on Reservations.",
            $"Missing s3:GetObject on {PrivateImages}.",
            $"Missing s3:PutObject on {DishImages}.",
            $"Missing s3:PutObject on {LocationImages}.",
            $"Missing s3:PutObject on {PrivateImages}.",
            $"Unexpected dynamodb:DeleteItem on {Db}Reservations.",
            $"Unexpected dynamodb:GetItem on {Db}ReportsHistory.",
            $"Unexpected s3:GetObject on {Catalog}*.",
            $"Unexpected s3:GetObject on {Profiles}*.",
            $"Unexpected s3:PutObject on {Catalog}*.",
            $"Unexpected s3:PutObject on {Profiles}*.",
            $"Unexpected sqs:GetQueueAttributes on {Queue}."
        }), error.Message);
    }

    [Fact]
    public void ApiMinimumPolicy()
    {
        var p = CorrectedPolicy();
        p.Role["predefined_policies"] = new JsonArray();
        p.Role["allowed_accounts"] = new JsonArray();
        p.Role["trusted_relationships"] = new JsonObject();
        AssertApiPolicy(p);
    }

    [Theory]
    [InlineData("Tables")]
    [InlineData("Waiters")]
    [InlineData("Reservations")]
    [InlineData("Orders")]
    [InlineData("GroupReservations")]
    [InlineData("GuestSessions")]
    [InlineData("Feedback")]
    [InlineData("Notifications")]
    [InlineData("ReportsHistory")]
    public void ApiScopedIndexes(string table)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        var parent = Db + table + "/index/";
        var indexes = OmissionCases().Values.Where(c => c.Arn.StartsWith(parent, StringComparison.Ordinal)).ToArray();
        Assert.NotEmpty(indexes);
        foreach (var index in indexes) p.Remove("dynamodb:Query", index.Arn);
        p.Add("dynamodb:Query", parent + "*");
        AssertApiPolicy(p);
    }

    [Theory]
    [InlineData("logs:CreateLogGroup")]
    [InlineData("logs:CreateLogStream")]
    [InlineData("logs:PutLogEvents")]
    public void ApiOwnLogWildcard(string action)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        p.Remove(action, action == "logs:CreateLogGroup" ? Log : Log + ":log-stream:*");
        p.Add(action, Log + ":*");
        AssertApiPolicy(p);
    }

    [Theory]
    [InlineData("cognito-idp:AdminGetUser")]
    [InlineData("cognito-idp:AdminListGroupsForUser")]
    [InlineData("cognito-idp:ListUsersInGroup")]
    [InlineData("dynamodb:UpdateItem")]
    public void ApiImplementationChoice(string action)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        if (action is "cognito-idp:AdminListGroupsForUser" or "cognito-idp:ListUsersInGroup")
            p.Remove(Membership, Pool);
        p.Add(action, action == "dynamodb:UpdateItem" ? Db + "Orders" : Pool);
        AssertApiPolicy(p);
    }

    [Theory]
    [InlineData("Deny")]
    [InlineData("NotAction")]
    [InlineData("NotResource")]
    [InlineData("trust")]
    [InlineData("shared")]
    [InlineData("action-star")]
    [InlineData("resource-star")]
    [InlineData("alias")]
    public void ApiPolicyStructure(string key)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        var send = p.Grant("sqs:SendMessage", Queue);
        var api = Functions.Single(f => f.Key == "API");
        JsonObject Read(Lambda f) => key == "shared" && f.Key == "WORKER"
            ? new JsonObject { ["api-policy"] = new JsonObject() } : p.Read(f);
        string expected;
        switch (key)
        {
            case "Deny":
                send["Effect"] = "Deny";
                expected = "Assert.Equal()";
                break;
            case "NotAction":
            case "NotResource":
                send[key] = "*";
                expected = "Assert.False()";
                break;
            case "trust":
                p.Role["principal_service"] = "ec2";
                expected = "Assert.Equal()";
                break;
            case "shared":
                expected = "synthetic API policy shared policy name api-policy.";
                break;
            case "action-star":
                p.Add("sqs:*", Queue);
                expected = $"Unexpected sqs:* on {Queue}.";
                break;
            case "resource-star":
                p.Add("sqs:SendMessage", "*");
                expected = "Unexpected sqs:SendMessage on *.";
                break;
            case "alias":
                p.Add("sqs:SendMessage", "arn:aws:sqs:${region}:${account_id}:${unknown_queue}");
                expected = "Assert.DoesNotContain()";
                break;
            default: throw new ArgumentOutOfRangeException(nameof(key));
        }
        var error = Assert.ThrowsAny<XunitException>(() => CheckRole("synthetic API policy", api, Read, directGroupLookup: true));
        if (expected.StartsWith("Assert.", StringComparison.Ordinal))
            Assert.StartsWith(expected, error.Message);
        else Assert.Equal(expected, error.Message);
    }

    [Theory]
    [InlineData("sqs:SendMessage")]
    [InlineData("cognito-idp:ListUsers")]
    [InlineData("logs:CreateLogGroup")]
    [InlineData("index.notice-user")]
    public void ApiWrongTarget(string key)
    {
        var p = CorrectedPolicy();
        AssertApiPolicy(p);
        var expected = OmissionCases()[key];
        var wrong = key switch
        {
            "sqs:SendMessage" => Queue + "-dlq",
            "cognito-idp:ListUsers" => Pool + "-other",
            "logs:CreateLogGroup" => "arn:aws:logs:${region}:${account_id}:log-group:/aws/lambda/reports-handler",
            "index.notice-user" => Db + "Reports/index/UserIdIndex",
            _ => throw new ArgumentOutOfRangeException(nameof(key))
        };
        p.Remove(expected.Action, expected.Arn);
        p.Add(expected.Action, wrong);
        var error = Assert.ThrowsAny<XunitException>(() => AssertApiPolicy(p));
        Assert.Equal($"{expected.Diagnostic}\nUnexpected {expected.Action} on {wrong}.", error.Message);
    }
}
