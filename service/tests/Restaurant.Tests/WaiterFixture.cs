using System.Net;
using System.Text.RegularExpressions;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.S3;
using APIHandler.Storage;
using Moq;
using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;
using Lambda = APIHandler.Function;
using static Restaurant.Tests.InventoryFixture;

namespace Restaurant.Tests;

internal sealed class WaiterFixture : TimeProvider
{
    private const string Pool = "fixture-pool", App = "fixture-app";
    private static readonly Dictionary<string, string> Variables = new()
    {
        ["COGNITO_USER_POOL_ID"] = Pool, ["COGNITO_USER_POOL_CLIENT_ID"] = App,
        ["WaiterListTableName"] = Waiters, ["locationsTable"] = Locations,
        ["waitersGlobalIndex"] = "test-location-index", ["REGION"] = "us-west-2"
    };

    internal sealed record Account(string Id, string First, string Last, string Email);
    internal static readonly Account W = new("W", "Staff", "Baker", "staff.baker@example.com");
    internal static readonly Account V = new("V", "Stacy", "Bakerson", "stacy.bakerson@example.com");
    internal static readonly Account C = new("C", "Stan", "Miller", "stan.miller@example.com");
    private static readonly Account[] Directory =
    [
        V, C, new("X", "Eastaff", "Baker", "eastaff.baker@example.com"),
        new("A", "Alex", "Baker", "alex.baker@example.com"), W
    ];

    private readonly Dictionary<string, Item> rows = [];
    private readonly HashSet<string> members = [];
    private readonly List<string> writes = [];
    private readonly Mock<IAmazonCognitoIdentityProvider> identity = new(MockBehavior.Strict);
    private readonly Mock<IAmazonDynamoDB> database = new(MockBehavior.Strict);
    private readonly Lambda function;
    private Exception? recordingError;

    public override DateTimeOffset GetUtcNow() => new(2030, 1, 7, 10, 0, 0, TimeSpan.Zero);

    internal WaiterFixture(bool staffed = true)
    {
        if (staffed)
        {
            Seed(W, "L");
            Seed(V, "M");
        }

        identity.Setup(x => x.ListUsersAsync(It.IsAny<ListUsersRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ListUsersRequest request, CancellationToken _) => Record(() => DirectoryPage(request)));
        identity.Setup(x => x.AdminAddUserToGroupAsync(It.IsAny<AdminAddUserToGroupRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AdminAddUserToGroupRequest r, CancellationToken _) => Record(() =>
            {
                var id = Member(r.UserPoolId, r.Username, r.GroupName);
                members.Add(id);
                writes.Add($"add {id}");
                return new AdminAddUserToGroupResponse { HttpStatusCode = HttpStatusCode.OK };
            }));
        identity.Setup(x => x.AdminRemoveUserFromGroupAsync(It.IsAny<AdminRemoveUserFromGroupRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AdminRemoveUserFromGroupRequest r, CancellationToken _) => Record(() =>
            {
                var id = Member(r.UserPoolId, r.Username, r.GroupName);
                members.Remove(id);
                writes.Add($"remove {id}");
                return new AdminRemoveUserFromGroupResponse { HttpStatusCode = HttpStatusCode.OK };
            }));

        database.Setup(x => x.GetItemAsync(It.IsAny<GetItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetItemRequest r, CancellationToken _) => Record(() =>
            {
                var item = r.TableName == Locations
                    ? Location(Text(r.Key["id"]))
                    : rows.GetValueOrDefault(Subject(r.TableName, r.Key));
                return new GetItemResponse { HttpStatusCode = HttpStatusCode.OK, Item = item };
            }));
        database.Setup(x => x.PutItemAsync(It.IsAny<PutItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PutItemRequest r, CancellationToken _) => Record(() =>
            {
                Assert.Equal(Waiters, r.TableName);
                var id = Text(r.Item["userId"]);
                if (!string.IsNullOrEmpty(r.ConditionExpression))
                {
                    var condition = Regex.Match(r.ConditionExpression, @"^\s*attribute_not_exists\s*\(\s*(#?\w+)\s*\)\s*$");
                    Assert.True(condition.Success, r.ConditionExpression);
                    var key = condition.Groups[1].Value;
                    Assert.Equal("userId", key.StartsWith('#') ? r.ExpressionAttributeNames[key] : key);
                    if (rows.ContainsKey(id)) throw new ConditionalCheckFailedException("Existing assignment");
                }
                rows[id] = r.Item;
                writes.Add($"put {id}");
                return new PutItemResponse { HttpStatusCode = HttpStatusCode.OK };
            }));
        database.Setup(x => x.DeleteItemAsync(It.IsAny<DeleteItemRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DeleteItemRequest r, CancellationToken _) => Record(() =>
            {
                var id = Subject(r.TableName, r.Key);
                var removed = rows.Remove(id, out var item);
                if (!removed && !string.IsNullOrEmpty(r.ConditionExpression))
                    throw new ConditionalCheckFailedException("Missing assignment");
                if (removed) writes.Add($"delete {id}");
                return new DeleteItemResponse
                {
                    HttpStatusCode = HttpStatusCode.OK,
                    Attributes = r.ReturnValues == ReturnValue.ALL_OLD ? item : null
                };
            }));

        // The pre-implementation run exercises the unbound production routes.
        var constructor = typeof(Lambda).GetConstructor([typeof(IAmazonCognitoIdentityProvider),
            typeof(IAmazonDynamoDB), typeof(IReadOnlyDictionary<string, string>), typeof(TimeProvider)]);
        function = constructor == null
            ? new Lambda(identity.Object, Pool, App, database.Object, Mock.Of<IAmazonS3>(), "private", "bucket", this)
            : (Lambda)constructor.Invoke([identity.Object, database.Object, Variables, this]);
    }

    private void Seed(Account account, string location)
    {
        rows[account.Id] = StorageMappings.Encode(new WaiterEntity(account.Id, location,
            GetUtcNow().UtcDateTime.AddDays(-1), account == W ? ["R"] : []));
        members.Add(account.Id);
    }

    private static Item? Location(string id) => id is "L" or "M"
        ? StorageMappings.Encode(new LocationEntity(id, id == "L" ? "Test Hall" : "Test Annex",
            id == "L" ? "Test Hall" : "Test Annex", id == "L" ? 10 : 4, "0%", null, 0, id == "L" ? Specialties : []))
        : null;

    private static string Subject(string table, Item key)
    {
        Assert.Equal(Waiters, table);
        Assert.Equal("userId", Assert.Single(key).Key);
        return Text(key["userId"]);
    }

    private static string Member(string pool, string username, string group)
    {
        Assert.Equal(Pool, pool);
        Assert.Equal("Waiter", group);
        return Directory.Single(account => account.Id == username || account.Email == username).Id;
    }

    private static ListUsersResponse DirectoryPage(ListUsersRequest request)
    {
        Assert.Equal(Pool, request.UserPoolId);
        IEnumerable<Account> matches = Directory;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filter = Regex.Match(request.Filter, """^\s*(username|email|sub|given_name|family_name)\s*(\^?=)\s*"([^"]*)"\s*$""");
            Assert.True(filter.Success, request.Filter);
            var value = filter.Groups[3].Value;
            matches = matches.Where(a =>
            {
                var attribute = filter.Groups[1].Value switch
                {
                    "username" or "sub" => a.Id, "given_name" => a.First, "family_name" => a.Last, _ => a.Email
                };
                return filter.Groups[2].Value == "^=" ? attribute.StartsWith(value, StringComparison.Ordinal) : attribute == value;
            });
        }

        // W follows the first page even with the given-name prefix filter applied.
        var first = string.IsNullOrEmpty(request.PaginationToken);
        if (!first) Assert.Equal("next-page", request.PaginationToken);
        var page = first ? matches.Take(1) : matches.Skip(1);
        return new ListUsersResponse
        {
            HttpStatusCode = HttpStatusCode.OK,
            PaginationToken = first && matches.Skip(1).Any() ? "next-page" : null,
            Users = page.Select(a => new UserType
            {
                Username = a.Id, Enabled = true, UserStatus = UserStatusType.CONFIRMED,
                Attributes =
                [
                    new() { Name = "sub", Value = a.Id }, new() { Name = "email", Value = a.Email },
                    new() { Name = "given_name", Value = a.First }, new() { Name = "family_name", Value = a.Last }
                ]
            }).ToList()
        };
    }

    // Surface invalid SDK calls even when the Lambda converts an exception to an HTTP error.
    private T Record<T>(Func<T> action)
    {
        try { return action(); }
        catch (ConditionalCheckFailedException) { throw; }
        catch (Exception error)
        {
            recordingError = error;
            throw;
        }
    }

    internal async Task<APIGatewayProxyResponse> Invoke(APIGatewayProxyRequest request, bool direct = false)
    {
        writes.Clear();
        if (!direct) return await function.FunctionHandler(request, Mock.Of<ILambdaContext>());
        var handler = typeof(Lambda).GetMethod("HandleWaiterLocationReadAsync", [typeof(APIGatewayProxyRequest)]);
        Assert.NotNull(handler);
        return await (Task<APIGatewayProxyResponse>)handler.Invoke(function, [request])!;
    }

    internal void Effects(params string[] expected)
    {
        Assert.Null(recordingError);
        Assert.All(identity.Invocations, call => Assert.True(call.MatchingSetup != null, call.Method.Name));
        Assert.All(database.Invocations, call => Assert.True(call.MatchingSetup != null, call.Method.Name));
        Assert.Equal(expected.Order(), writes.Order());
        Assert.Equal(rows.Keys.Order(), members.Order());
    }

    internal void Saved(Account account, string location)
    {
        var row = rows[account.Id];
        Assert.Equal(4, row.Count);
        Assert.Equal(account.Id, Text(row["userId"]));
        Assert.Equal(location, Text(row["locationId"]));
        Assert.Equal(StorageFixture.Timestamp(GetUtcNow().UtcDateTime), Text(row["createdAt"]));
        var list = row["reservations"];
        Assert.Empty(list.L);
        Assert.Null(list.S);
        Assert.Null(list.N);
        Assert.Null(list.B);
        Assert.Null(list.BOOL);
        Assert.False(list.NULL == true);
        Assert.Null(list.SS);
        Assert.Null(list.NS);
        Assert.Null(list.BS);
        Assert.Null(list.M);
    }
}
