using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Restaurant.Tests;

public class GatewayRendererTests
{
    [Theory]
    [InlineData("API-GW-CIDR-IPV4", "192.0.2.10/32", "192.0.2.10/32")]
    [InlineData("API-GW-CIDR-IPV6", "2001:0db8:0000:0000:0000:0000:0000:0000/64", "2001:db8::/64")]
    [InlineData("API-GW-CIDR-PREFIX", "2001:db8::/64", "2001:db8::/64")]
    public async Task WritesCanonicalNetworks(string id, string input, string canonical)
    {
        var document = await GatewayFixture.Render(id, JsonSerializer.Serialize(new[] { input }));
        CheckPolicy(document, input);
        Assert.Equal(canonical, Assert.Single(SourceNetworks(document)));
        if (id == "API-GW-CIDR-PREFIX")
            Assert.False(SameNetworks(SourceNetworks(document), ["2001:db8::/48"]));
    }

    [Theory]
    [InlineData("API-GW-CIDR-EMPTY", "[]")]
    [InlineData("API-GW-CIDR-JSON", "[\"192.0.2.10/32\"")]
    [InlineData("API-GW-CIDR-SHAPE", "\"192.0.2.10/32\"")]
    [InlineData("API-GW-CIDR-MALFORMED", """["192.0.2.10/33"]""")]
    [InlineData("API-GW-CIDR-MIXED", """["192.0.2.10/32","invalid"]""")]
    [InlineData("API-GW-CIDR-ZERO4", """["0.0.0.0/0"]""")]
    [InlineData("API-GW-CIDR-ZERO6", """["::/0"]""")]
    public async Task RejectsBeforeWriting(string id, string input)
    {
        // A broken interpreter or renderer must not make every negative case pass.
        CheckPolicy(await GatewayFixture.Render(id), GatewayFixture.Tester);
        var variants = new List<string> { input };
        if (id == "API-GW-CIDR-MIXED")
            variants.Add("""["192.0.2.10/32",123]"""); // ip_network also accepts integers.
        foreach (var variant in variants)
        {
            await GatewayFixture.Reject(id, variant, sentinel: false);
            await GatewayFixture.Reject(id, variant, sentinel: true);
        }
    }

    private static JsonObject PolicyFixture(params string[] networks)
    {
        var document = JsonNode.Parse("""
            {
              "x-amazon-apigateway-policy": {
                "Version": "2012-10-17",
                "Statement": [
                  { "Effect":"Allow", "Principal":"*", "Action":"execute-api:Invoke", "Resource":"execute-api:/*" },
                  { "Effect":"Deny", "Principal":"*", "Action":"execute-api:Invoke", "Resource":"execute-api:/*",
                    "Condition":{"NotIpAddress":{"aws:SourceIp":[]}} }
                ]
              }
            }
            """)!.AsObject();
        document["x-amazon-apigateway-policy"]!["Statement"]![1]!["Condition"]!["NotIpAddress"]!["aws:SourceIp"]
            = JsonSerializer.SerializeToNode(networks);
        return document;
    }

    [Fact]
    public void R18RefusalValid()
    {
        GatewayFixture.CheckRejection(1, "Invalid input", "");
        GatewayFixture.CheckRejection(2, "", "");
        CheckPolicy(PolicyFixture("2001:db8::/64", "192.0.2.10/32"),
            "192.0.2.10/32", "2001:0db8:0000:0000:0000:0000:0000:0000/64");
    }

    [Fact]
    public void R18RefusalRejects()
    {
        void Fault(int exit, string stderr, string stdout = "") =>
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => GatewayFixture.CheckRejection(exit, stderr, stdout));

        const string trace = "Traceback (most recent call last):\n  File \"render-gateway.py\", line 18\n";
        Fault(1, trace + "NameError: name 'reason' is not defined");
        Fault(1, trace + "ValueError: input\nDuring handling of the above exception, another exception occurred:\n"
            + trace + "TypeError: broken error handler");
        Fault(1, "", "RuntimeError: process fault");
        Fault(1, "ModuleNotFoundError: missing module");
        Fault(2, "python3.11: can't open file 'scripts/render-gateway.py'");
        Fault(0, "");
        Fault(-1, "");
        Fault(139, "");

        void WrongPolicy(params string[] actual) =>
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() =>
                CheckPolicy(PolicyFixture(actual), "192.0.2.10/32", "2001:db8::/64"));

        WrongPolicy("192.0.2.10/32");
        WrongPolicy("192.0.2.10/32", "2001:db8::/64", "198.51.100.1/32");
        WrongPolicy("192.0.2.10/32", "2001:db8::/48");
        WrongPolicy("192.0.2.10/32", "2001:0db8:0000:0000:0000:0000:0000:0000/64");
    }

    private static JsonArray Statements(JsonObject document)
    {
        var policy = document["x-amazon-apigateway-policy"]!.AsObject();
        Assert.Equal(new[] { "Statement", "Version" }, policy.Select(property => property.Key).Order(StringComparer.Ordinal));
        Assert.Equal("2012-10-17", (string?)policy["Version"]);
        return policy["Statement"]!.AsArray();
    }

    private static string[] SourceNetworks(JsonObject document)
    {
        var deny = Assert.Single(Statements(document), node => (string?)node!["Effect"] == "Deny");
        return deny!["Condition"]!["NotIpAddress"]!["aws:SourceIp"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
    }

    private static bool SameNetworks(string[] actual, string[] expected) =>
        actual.Select(value => IPNetwork.Parse(value)).ToHashSet()
            .SetEquals(expected.Select(value => IPNetwork.Parse(value)));

    internal static void CheckPolicy(JsonObject document, params string[] networks)
    {
        var statements = Statements(document);
        var allow = Assert.Single(statements, node => (string?)node!["Effect"] == "Allow");
        var deny = Assert.Single(statements, node => (string?)node!["Effect"] == "Deny");
        Assert.Equal(2, statements.Count);
        var expected = JsonNode.Parse("""
            { "Effect":"Allow", "Principal":"*", "Action":"execute-api:Invoke", "Resource":"execute-api:/*" }
            """)!;
        Assert.True(JsonNode.DeepEquals(expected, allow), "Expected an unconditional Allow on the whole API.");
        var actual = SourceNetworks(document);
        Assert.True(SameNetworks(actual, networks), $"Unexpected tester networks [{string.Join(", ", actual)}].");
        foreach (var value in actual)
            Assert.Equal(IPNetwork.Parse(value).ToString(), value);
        expected["Effect"] = "Deny";
        expected["Condition"] = new JsonObject
        {
            ["NotIpAddress"] = new JsonObject { ["aws:SourceIp"] = JsonSerializer.SerializeToNode(actual) }
        };
        Assert.True(JsonNode.DeepEquals(expected, deny), "Expected only the tester network exception on Deny.");
    }
}

internal static class GatewayFixture
{
    internal const string Tester = "192.0.2.10/32";
    internal const string Region = "us-west-2";
    internal const string Account = "000000000000";
    internal const string Pool = "us-west-2_example";
    internal const string Queue = "restaurant-reports-queue";
    private const string Input = "openapi.json";
    private const string Output = "restaurant_oas_v3.json";
    private const string Renderer = "scripts/render-gateway.py";

    internal static string Service
    {
        get
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Restaurant.slnx")))
                directory = directory.Parent;
            return directory?.FullName ?? throw new DirectoryNotFoundException("Cannot locate service/Restaurant.slnx.");
        }
    }

    internal static JsonObject ReadObject(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path),
            new JsonDocumentOptions { AllowDuplicateProperties = false });
        return JsonNode.Parse(document.RootElement.GetRawText())!.AsObject();
    }

    internal static async Task<JsonObject> Render(string id, string cidrs = """["192.0.2.10/32"]""") =>
        (await Run(id, cidrs, reject: false, sentinel: false))!;

    internal static Task Reject(string id, string cidrs, bool sentinel) =>
        Run(id, cidrs, reject: true, sentinel);

    internal static void CheckRejection(int exit, string stderr, string stdout)
    {
        // Accept an ordinary nonzero process exit without depending on application wording.
        // Signals, command-launch failures and unhandled Python exceptions are setup or runtime failures.
        var diagnostic = $"renderer exit {exit}: {stderr} {stdout}";
        Assert.True(exit is > 0 and < 126, diagnostic);
        const string fault = """(?im)^\s*(?:Traceback \(most recent call last\)|File ".+", line \d+|(?:[\w.]+(?:Error|Exception|Warning)|KeyboardInterrupt|SystemExit)\b|Fatal Python error\b|.*python(?:\d+(?:\.\d+)?)?(?:\.exe)?: can't open file\b)""";
        Assert.DoesNotMatch(fault, stderr);
        Assert.DoesNotMatch(fault, stdout);
    }

    private static async Task<JsonObject?> Run(string id, string cidrs, bool reject, bool sentinel)
    {
        var script = Path.Combine(Service, Renderer);
        Assert.True(File.Exists(script), $"{id} missing service/{Renderer}.");
        var scratch = Directory.CreateTempSubdirectory("restaurant-gateway-");
        try
        {
            var root = scratch.FullName;
            var input = Path.Combine(root, Input);
            var output = Path.Combine(root, Output);
            var original = File.ReadAllBytes(Path.Combine(Service, Input));
            File.WriteAllBytes(input, original);
            scratch.CreateSubdirectory("scripts");
            File.Copy(script, Path.Combine(root, Renderer));
            byte[] marker = [0x00, 0xFE, 0xFF, 0x0A, 0x5C];
            if (sentinel) File.WriteAllBytes(output, marker);

            var start = new ProcessStartInfo("python3.11", Renderer)
            {
                WorkingDirectory = root, UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true
            };
            start.Environment.Clear();
            foreach (var key in new[] { "PATH", "SystemRoot", "TEMP", "TMP", "TMPDIR", "PATHEXT" })
                if (Environment.GetEnvironmentVariable(key) is { } value) start.Environment[key] = value;
            start.Environment["AWS_REGION"] = Region;
            start.Environment["TF_VAR_account_id"] = Account;
            start.Environment["POOL_ID"] = Pool;
            start.Environment["TEST_CIDRS"] = cidrs;
            using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start Python 3.11.");
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                throw new TimeoutException($"{id} gateway renderer timed out.");
            }

            var diagnostic = $"{id} renderer exit {process.ExitCode}: {await stderr} {await stdout}";
            Assert.Equal(original, File.ReadAllBytes(input));
            Assert.Equal(File.ReadAllBytes(script), File.ReadAllBytes(Path.Combine(root, Renderer)));
            if (reject)
            {
                CheckRejection(process.ExitCode, await stderr, await stdout);
                if (sentinel) Assert.Equal(marker, File.ReadAllBytes(output));
                else Assert.False(Path.Exists(output), id);
            }
            else
            {
                Assert.True(process.ExitCode == 0, diagnostic);
                Assert.True(File.Exists(output), $"{id} renderer did not write {Output}.");
            }
            var expected = new List<string> { Input, Renderer };
            if (!reject || sentinel) expected.Add(Output);
            Assert.Equal(expected.Order(), Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/')).Order());
            return reject ? null : ReadObject(output);
        }
        finally
        {
            scratch.Delete(recursive: true);
        }
    }
}
