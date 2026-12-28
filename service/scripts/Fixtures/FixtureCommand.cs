using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.S3;
using static Fixtures.FixtureFiles;

namespace Fixtures;

public static class FixtureCommand
{
    public static async Task<int> RunAsync(string[] args, IAmazonCognitoIdentityProvider users, IAmazonS3 objects,
        IAmazonDynamoDB database, string accountId, string region, TimeProvider clock,
        Func<string, string?> environment, TextWriter output, Func<TimeSpan, Task> delay, bool localPreload = false)
    {
        try
        {
            return await Execute(Load(args, clock, localPreload), users, objects, database, accountId, region,
                clock, environment, output, delay);
        }
        catch (Exception error)
        {
            return Failure(error, output);
        }
    }

    internal static int Failure(Exception error, TextWriter output)
    {
        // SDK diagnostics may contain account and request values. Never relay them to shared logs.
        output.WriteLine(error switch
        {
            TimeoutException => "Index read timed out. Verification pending.",
            InvalidDataException e => e.Message,
            _ => $"Fixture command stopped ({error.GetType().Name}). Reconcile before retrying."
        });
        return error is TimeoutException ? 2 : 1;
    }

    internal static async Task<int> Execute(FixtureFiles files, IAmazonCognitoIdentityProvider users,
        IAmazonS3 objects, IAmazonDynamoDB database, string accountId, string region, TimeProvider clock,
        Func<string, string?> environment, TextWriter output, Func<TimeSpan, Task> delay)
    {
        var input = files.Input;
        var bound = files.Bound;
        Require(accountId == input.AccountId && region == input.Region, "Caller or region mismatch.");
        var accounts = new FixtureAccounts(users, files);
        var storage = new FixtureStorage(database, objects, files);
        await accounts.CheckTarget();
        await storage.CheckBucket();
        var identities = await accounts.Inspect();
        var images = new List<Change>();
        var rows = new List<Row>();
        object? baseline = null;
        if (files.Scenario == null)
        {
            images = await storage.InspectImages();
            rows = FixtureData.Catalog(input, bound);
            await storage.InspectRows(rows);
            if (files.Verb == "verify")
            {
                Require(identities.Concat(images).All(c => c.Action == "reuse") && rows.All(r => r.Action == "reuse"),
                    "Base fixture read-back mismatch.");
                await storage.VerifyIndexes(rows, clock, delay);
                output.WriteLine($"Verified C/X/W/V/A and {bound.Fixture} records.");
                return 0;
            }
        }
        else
        {
            Require(identities.All(c => c.Action == "reuse"), "Base identities must match the bindings.");
            var scenario = new ReportScenarios(files, storage);
            baseline = await scenario.Check(files.Checkpoint ?? "empty");
            if (files.Verb == "verify")
            {
                output.WriteLine($"Verified {files.Scenario} {files.Checkpoint} for A.");
                return 0;
            }
            rows = await scenario.Prepare();
        }

        var changes = identities.Concat(images).Concat(rows.Select(r => r.Describe())).ToArray();
        var target = new { input.RunId, input.AccountId, input.Region, input.PoolId, input.CatalogBucket };
        var proposal = new
        {
            Target = target, bound.Fixture, bound.InputsHash, files.BindingsHash, bound.Ids, bound.Subjects,
            files.Scenario, AsOf = files.Scenario == null ? (DateTime?)null : files.Date,
            Baseline = baseline, Changes = changes
        };
        var plan = Json(new
        {
            bound.SetupUtc, bound.GuestHashes, Proposal = proposal,
            Fingerprint = Hash(new { bound.SetupUtc, bound.GuestHashes, proposal })
        });
        if (files.Verb == "plan")
        {
            Save(files.PlanPath!, plan);
            foreach (var change in changes)
                output.WriteLine($"{change.Resource} {change.Alias} {change.Action}");
        }
        else Require(plan == files.SavedPlan, "Plan, inputs, bindings or current state changed. Reconcile before applying.");
        Require(changes.All(c => c.Action != "conflict"), "Conflict. See the private plan.");
        if (files.Verb == "plan") return 0;

        if (files.Scenario == null)
        {
            await accounts.Apply(identities, environment);
            // The approved alias placeholders now have concrete sub values. Do not write to unexpected rows.
            var resolved = FixtureData.Catalog(input, bound);
            await storage.InspectRows(resolved);
            Require(rows.Select(r => r.Action).SequenceEqual(resolved.Select(r => r.Action)),
                "Resolved storage baseline changed.");
            rows = resolved;
            await storage.ApplyImages(images);
        }

        foreach (var row in rows.Where(r => r.Action != "reuse"))
        {
            await storage.Write(row);
            if (files.Scenario != null) files.Record("applied", row.Describe());
        }
        output.WriteLine($"Applied {files.Scenario ?? bound.Fixture}. Run verify for independent read-back.");
        return 0;
    }
}
