using System.Diagnostics;
using System.Text.Json;
using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.Runtime;
using Amazon.S3;

namespace Fixtures;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        try
        {
            var files = FixtureFiles.Load(args, TimeProvider.System);
            var region = Environment.GetEnvironmentVariable("AWS_REGION")
                ?? Environment.GetEnvironmentVariable("AWS_DEFAULT_REGION");
            FixtureFiles.Require(region == files.Input.Region, "Select the expected AWS region.");

            // Freeze the selected profile's credentials for the identity check and all three clients.
            var exported = await Aws(["configure", "export-credentials", "--format", "process"]);
            using var json = JsonDocument.Parse(exported);
            var key = json.RootElement.GetProperty("AccessKeyId").GetString()!;
            var secret = json.RootElement.GetProperty("SecretAccessKey").GetString()!;
            var token = json.RootElement.TryGetProperty("SessionToken", out var value) ? value.GetString() : null;
            AWSCredentials credentials = string.IsNullOrEmpty(token)
                ? new BasicAWSCredentials(key, secret) : new SessionAWSCredentials(key, secret, token);
            var caller = await Aws(["sts", "get-caller-identity", "--query", "Account", "--output", "text",
                "--region", region!], credentials.GetCredentials());
            var target = RegionEndpoint.GetBySystemName(region);
            using var users = new AmazonCognitoIdentityProviderClient(credentials, target);
            using var objects = new AmazonS3Client(credentials, target);
            using var database = new AmazonDynamoDBClient(credentials, target);
            return await FixtureCommand.Execute(files, users, objects, database, caller, region!,
                TimeProvider.System, Environment.GetEnvironmentVariable, Console.Out, Task.Delay);
        }
        catch (Exception error)
        {
            return FixtureCommand.Failure(error, Console.Error);
        }
    }

    private static async Task<string> Aws(string[] arguments, ImmutableCredentials? credentials = null)
    {
        var info = new ProcessStartInfo("aws")
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true
        };
        foreach (var arg in arguments) info.ArgumentList.Add(arg);
        info.Environment["AWS_PAGER"] = "";
        if (credentials != null)
        {
            info.Environment.Remove("AWS_PROFILE");
            info.Environment.Remove("AWS_DEFAULT_PROFILE");
            info.Environment["AWS_ACCESS_KEY_ID"] = credentials.AccessKey;
            info.Environment["AWS_SECRET_ACCESS_KEY"] = credentials.SecretKey;
            info.Environment.Remove("AWS_SECURITY_TOKEN");
            info.Environment["AWS_SESSION_TOKEN"] = credentials.Token;
        }
        using var process = Process.Start(info) ?? throw new InvalidOperationException();
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        await errors;
        FixtureFiles.Require(process.ExitCode == 0, "AWS CLI credential or identity check failed.");
        return (await output).Trim();
    }
}
