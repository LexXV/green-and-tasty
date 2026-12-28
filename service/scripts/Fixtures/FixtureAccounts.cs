using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using static Fixtures.FixtureFiles;

namespace Fixtures;

internal sealed class FixtureAccounts(IAmazonCognitoIdentityProvider users, FixtureFiles files)
{
    internal static readonly string[] Aliases = ["C", "X", "W", "V", "A"];
    private static readonly string[] Roles = ["Customer", "Waiter", "Admin"];
    private readonly string pool = files.Input.PoolId;
    private readonly Bindings bound = files.Bound;

    private static string Role(string alias) => alias switch { "W" or "V" => "Waiter", "A" => "Admin", _ => "Customer" };
    private static string Given(string alias) => alias switch
    {
        "C" => "Casey", "X" => "Xavier", "W" => "Staff", "V" => "Vic", "A" => "Alex", _ => throw new InvalidDataException()
    };
    public static string FullName(string alias) => Given(alias) + " Fixture";

    private sealed record Identity(string? Subject, string? Email, string? GivenName, string? FamilyName,
        string? Status, bool Enabled, string[] Groups);

    public async Task CheckTarget()
    {
        var response = await users.DescribeUserPoolAsync(new DescribeUserPoolRequest { UserPoolId = pool });
        var arn = $"arn:aws:cognito-idp:{files.Input.Region}:{files.Input.AccountId}:userpool/{pool}";
        Require(response.UserPool?.Id == pool && response.UserPool.Arn == arn, "Pool target mismatch.");
    }

    private async Task<Identity?> Read(string email)
    {
        AdminGetUserResponse user;
        try
        {
            user = await users.AdminGetUserAsync(new AdminGetUserRequest { UserPoolId = pool, Username = email });
        }
        catch (UserNotFoundException) { return null; }

        var groups = new List<string>();
        string? token = null;
        do
        {
            var result = await users.AdminListGroupsForUserAsync(new AdminListGroupsForUserRequest
            {
                UserPoolId = pool, Username = email, NextToken = token
            });
            groups.AddRange((result.Groups ?? []).Select(g => g.GroupName));
            token = result.NextToken;
        } while (!string.IsNullOrEmpty(token));

        string? Attribute(string name) => user.UserAttributes.SingleOrDefault(a => a.Name == name)?.Value;
        return new(Attribute("sub"), Attribute("email"), Attribute("given_name"), Attribute("family_name"),
            user.UserStatus?.Value, user.Enabled == true, groups.Order(StringComparer.Ordinal).ToArray());
    }

    public async Task<List<Change>> Inspect()
    {
        var changes = new List<Change>();
        foreach (var role in Roles)
        {
            string? found;
            try
            {
                var response = await users.GetGroupAsync(new GetGroupRequest { UserPoolId = pool, GroupName = role });
                found = response.Group.GroupName;
            }
            catch (ResourceNotFoundException) { found = null; }
            changes.Add(new("Group", role, found == null ? "create" : found == role ? "reuse" : "conflict",
                role, found, role));
        }

        foreach (var alias in Aliases)
        {
            var email = files.Input.Accounts[alias].Email;
            var found = await Read(email);
            var expected = new Identity(bound.Subject(alias), email, Given(alias), "Fixture", "CONFIRMED", true, [Role(alias)]);
            var known = bound.Subjects.TryGetValue(alias, out var subject);
            var action = "conflict";
            if (found == null && !known) action = "create";
            if (found != null && known && found.Subject == subject && found.Email == email && found.Enabled
                && found.GivenName == expected.GivenName && found.FamilyName == expected.FamilyName
                && (found.Groups.Length == 0 || found.Groups.SequenceEqual(expected.Groups)))
            {
                if (found.Status == "FORCE_CHANGE_PASSWORD") action = "resume";
                if (found.Status == "CONFIRMED") action = found.Groups.Length == 0 ? "join" : "reuse";
            }
            changes.Add(new("User", alias, action, email, found, expected));
        }
        return changes;
    }

    public async Task Apply(List<Change> changes, Func<string, string?> environment)
    {
        var passwords = new Dictionary<string, string>();
        foreach (var change in changes.Where(c => c.Resource == "User" && c.Action is "create" or "resume"))
        {
            var password = environment(files.Input.Accounts[change.Alias].PasswordEnv);
            Require(!string.IsNullOrWhiteSpace(password), $"Missing password for {change.Alias}.");
            passwords.Add(change.Alias, password!);
        }
        if (files.BindingsHash == null) Save(files.BindingsPath, Json(bound));
        foreach (var change in changes.Where(c => c.Action != "reuse"))
        {
            var alias = change.Alias;
            if (change.Resource == "Group")
            {
                await users.CreateGroupAsync(new CreateGroupRequest { UserPoolId = pool, GroupName = alias });
                continue;
            }

            var email = change.Key;
            if (change.Action == "create")
            {
                var response = await users.AdminCreateUserAsync(new AdminCreateUserRequest
                {
                    UserPoolId = pool, Username = email, MessageAction = MessageActionType.SUPPRESS,
                    UserAttributes =
                    [
                        new() { Name = "email", Value = email },
                        new() { Name = "given_name", Value = Given(alias) },
                        new() { Name = "family_name", Value = "Fixture" }
                    ]
                });
                var subject = response.User.Attributes.Single(a => a.Name == "sub").Value;
                Require(!string.IsNullOrWhiteSpace(subject) && !bound.Subjects.ContainsValue(subject), "Invalid new subject.");
                bound.Subjects.Add(alias, subject);
                Save(files.BindingsPath, Json(bound));
            }
            if (passwords.TryGetValue(alias, out var password))
                await users.AdminSetUserPasswordAsync(new AdminSetUserPasswordRequest
                {
                    UserPoolId = pool, Username = email, Password = password, Permanent = true
                });
            if (change.Before is not Identity { Groups.Length: > 0 })
                await users.AdminAddUserToGroupAsync(new AdminAddUserToGroupRequest
                {
                    UserPoolId = pool, Username = email, GroupName = Role(alias)
                });
        }
        Require((await Inspect()).All(c => c.Action == "reuse"), "Account read-back failed.");
    }
}
