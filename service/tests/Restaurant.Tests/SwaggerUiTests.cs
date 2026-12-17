using System.Text.RegularExpressions;

namespace Restaurant.Tests;

public class SwaggerUiTests
{
    private const string Example = """
        <html><head><link rel="stylesheet" href="swagger-ui.css"></head><body>
        <div id="swagger-ui"></div>
        <script src="swagger-ui-bundle.js"></script>
        <script src="swagger-ui-standalone-preset.js"></script>
        <script>
        window.ui = SwaggerUIBundle({
            url: "./openapi.json", dom_id: "#swagger-ui",
            presets: [SwaggerUIBundle.presets.apis, SwaggerUIStandalonePreset], layout: "StandaloneLayout"
        });
        </script></body></html>
        """;

    [Fact]
    public void R18SwaggerValid()
    {
        CheckActiveAssetsAndInitializer(Example);
        var withDecoys = Example
            .Replace("url:", "\"url\":")
            .Replace("layout:", "'layout':")
            .Replace("window.ui =", """
                // SwaggerUIBundle({url: 'fake'})
                const message = 'SwaggerUIBundle({})';
                /* SwaggerUIBundle({}) */
                window.ui =
                """)
            .Replace("<body>", """
                <body>
                <!-- <script>SwaggerUIBundle({})</script> -->
                <template><div id="swagger-ui"></div></template>
                <script type="application/json">"SwaggerUIBundle({})"</script>
                """);
        CheckActiveAssetsAndInitializer(withDecoys);
    }

    [Fact]
    public void R18SwaggerRejects()
    {
        static void Reject(string original, string replacement)
        {
            var changed = Example.Replace(original, replacement);
            Assert.NotEqual(Example, changed);
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => CheckActiveAssetsAndInitializer(changed));
        }

        foreach (var script in new[] { "swagger-ui-bundle.js", "swagger-ui-standalone-preset.js" })
            Reject($"src=\"{script}\"", $"data-src=\"{script}\"");
        Reject("href=", "data-href=");
        Reject("rel=", "data-rel=");
        Reject("id=\"swagger-ui\"", "data-id=\"swagger-ui\"");
        Reject("<div id=", "<div id=\"swagger-ui\"></div><div id=");
        Reject("href=\"swagger-ui.css\"", "title='x > href=\"swagger-ui.css\"'");
        Reject("<script>", "<script type=\"application/json\">");
        Reject("<script>", "<script src=\"other.js\">");
        Reject("<script>", "<textarea><script>");
        Reject("window.ui =", "SwaggerUIBundle({}); window.ui =");
        Reject("window.ui =", "/* window.ui =");
        Reject("window.ui =", "const text = 'SwaggerUIBundle({})'; // window.ui =");
        foreach (var key in new[] { "url", "dom_id", "presets", "layout", "urls", "configUrl", "spec", "domNode" })
        foreach (var spelling in new[] { key, $"'{key}'", $"\"{key}\"" })
            Reject("});", $", {spelling}: 'conflict' " + "});");
        Reject("});", ", ...override });");
        Reject("});", ", ['layout']: 'conflict' });");
    }

    private static string InitializerBeforeAssets()
    {
        var assets = Example.IndexOf("<script src=", StringComparison.Ordinal);
        var call = Example.IndexOf("<script>", StringComparison.Ordinal);
        var end = Example.IndexOf("</body>", StringComparison.Ordinal);
        return Example[..assets] + Example[call..end] + Example[assets..call] + Example[end..];
    }

    [Fact]
    public void R19SwaggerDeferredValid() => CheckActiveAssetsAndInitializer(InitializerBeforeAssets()
        .Replace("window.ui =", "window.onload = () => { window.ui =")
        .Replace("});", "}); };"));

    [Fact]
    public void R19SwaggerBaseRejects() => Assert.ThrowsAny<Xunit.Sdk.XunitException>(() =>
        CheckActiveAssetsAndInitializer(Example.Replace("<head>", "<head><base href=\"https://other.invalid/\">")));

    [Fact]
    public void R19SwaggerEarlyRejects() => Assert.ThrowsAny<Xunit.Sdk.XunitException>(() =>
        CheckActiveAssetsAndInitializer(InitializerBeforeAssets()));

    [Fact]
    public void R19SwaggerInertRejects() => Assert.ThrowsAny<Xunit.Sdk.XunitException>(() =>
        CheckActiveAssetsAndInitializer(Example.Replace("window.ui =", "if (false) { window.ui =")
            .Replace("});", "}); }")));

    [Fact(DisplayName = "API-GW-SWAGGER")]
    public void LocalSiteUsesPinnedAssetsAndRelativeDefinition()
    {
        var root = Path.Combine(GatewayFixture.Service, "swagger-ui");
        Assert.True(Directory.Exists(root), "API-GW-SWAGGER missing service/swagger-ui/.");
        string Read(string filename)
        {
            var file = Path.Combine(root, filename);
            Assert.True(File.Exists(file), $"API-GW-SWAGGER missing service/swagger-ui/{filename}.");
            var text = File.ReadAllText(file);
            Assert.False(string.IsNullOrWhiteSpace(text));
            return text;
        }

        var index = Read("index.html");
        var error = Read("error.html");
        var css = Read("swagger-ui.css");
        var bundle = Read("swagger-ui-bundle.js");
        var preset = Read("swagger-ui-standalone-preset.js");
        Assert.Contains(".swagger-ui", css);
        Assert.Contains("SwaggerUIBundle", bundle);
        Assert.Contains("SwaggerUIStandalonePreset", preset);
        foreach (var page in new[] { index, error })
        {
            Assert.Matches(@"(?i)<html\b", page);
            Assert.DoesNotContain("restaurant_oas_v3.json", page);
            Assert.DoesNotMatch(@"(?i)\.execute-api\.[\w-]+\.amazonaws\.com|https?://api\.invalid", page);
        }

        CheckActiveAssetsAndInitializer(index);
        CheckPin(root, index, css, bundle, preset);
    }

    private static void CheckActiveAssetsAndInitializer(string index)
    {
        // Inspect the static page without loading its assets or executing arbitrary scripts.
        var tags = new Regex("""(?is)<!--.*?-->|<(?<close>/?)(?<tag>[a-z][\w:-]*)(?<attrs>(?:[^<>"']|"[^"]*"|'[^']*')*)>""");
        var rawEnd = new Regex(@"(?i)</script\s*>");
        const string bundle = "swagger-ui-bundle.js";
        const string preset = "swagger-ui-standalone-preset.js";
        var page = new Uri("https://docs.invalid/index.html");
        Uri? baseHref = null;
        var scripts = new List<(string Body, bool Ready, bool Module, Uri Base)>();
        var loaded = new List<string>();
        var blocking = new HashSet<string>(StringComparer.Ordinal);
        var containers = 0;
        var styles = 0;
        var inert = 0;
        var position = 0;
        while (tags.Match(index, position) is { Success: true } match)
        {
            position = match.Index + match.Length;
            if (!match.Groups["tag"].Success) continue;
            var tag = match.Groups["tag"].Value.ToLowerInvariant();
            var closing = match.Groups["close"].Length != 0;
            if (tag is "template" or "noscript")
            {
                inert += closing ? -1 : 1;
                continue;
            }
            if (closing) continue;
            if (tag is "style" or "textarea" or "title" or "iframe" or "xmp")
            {
                var close = new Regex($@"(?i)</{tag}\s*>").Match(index, position);
                Assert.True(close.Success, $"Unclosed {tag}.");
                position = close.Index + close.Length;
                continue;
            }
            var body = "";
            if (tag == "script")
            {
                var end = rawEnd.Match(index, position);
                Assert.True(end.Success, "Unclosed script.");
                body = index[position..end.Index];
                position = end.Index + end.Length;
            }
            if (inert != 0) continue;
            var attributes = ReadAttributes(match.Groups["attrs"].Value);
            if (tag == "base" && attributes.TryGetValue("href", out var href))
                baseHref ??= new Uri(page, System.Net.WebUtility.HtmlDecode(href));
            if (tag == "link" && !attributes.ContainsKey("disabled") &&
                string.Equals(attributes.GetValueOrDefault("rel"), "stylesheet", StringComparison.OrdinalIgnoreCase) &&
                attributes.GetValueOrDefault("href") is "swagger-ui.css" or "./swagger-ui.css")
            {
                Assert.Equal(new Uri(page, "swagger-ui.css"), new Uri(baseHref ?? page, "swagger-ui.css"));
                styles++;
            }

            if (tag != "script")
            {
                if (attributes.GetValueOrDefault("id") == "swagger-ui" &&
                    tag is not ("html" or "head" or "link" or "meta" or "style" or "title" or "input" or "img"))
                    containers++;
                continue;
            }

            var type = attributes.GetValueOrDefault("type")?.Trim().ToLowerInvariant();
            if (type is not (null or "" or "module" or "text/javascript" or "application/javascript")) continue;
            if (attributes.ContainsKey("nomodule")) continue;
            if (attributes.TryGetValue("src", out var src))
            {
                var name = src.StartsWith("./", StringComparison.Ordinal) ? src[2..] : src;
                if (name is not (bundle or preset)) continue;
                Assert.Equal(new Uri(page, name), new Uri(baseHref ?? page, src));
                loaded.Add(name);
                if (type != "module" && !attributes.ContainsKey("defer") && !attributes.ContainsKey("async"))
                    blocking.Add(name);
            }
            else
                scripts.Add((body, blocking.Contains(bundle) && blocking.Contains(preset), type == "module", baseHref ?? page));
        }

        Assert.Equal(1, styles);
        Assert.Equal(1, containers);
        Assert.Contains(bundle, loaded);
        Assert.Contains(preset, loaded);
        var calls = from script in scripts
                    from call in Initializers(script.Body)
                    select (Script: script, Call: call);
        var (source, initializer) = Assert.Single(calls);
        var deferred = source.Module || initializer.Deferred;
        Assert.True(deferred || source.Ready, "Immediate Swagger initialization precedes its dependencies.");
        var effectiveBase = deferred ? baseHref ?? page : source.Base;
        Assert.Equal(new Uri(page, "./openapi.json"), new Uri(effectiveBase, "./openapi.json"));
        CheckConfiguration(initializer.Configuration);
    }

    private static Dictionary<string, string> ReadAttributes(string text)
    {
        var attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        const string attribute = """\G\s+([^\s=/>]+)(?:\s*=\s*(?:"([^"]*)"|'([^']*)'|([^\s>]+)))?""";
        foreach (Match match in Regex.Matches(text, attribute))
        {
            var value = match.Groups[2].Value + match.Groups[3].Value + match.Groups[4].Value;
            Assert.True(attributes.TryAdd(match.Groups[1].Value, value), "Duplicate HTML attribute.");
        }
        return attributes;
    }

    // Keep strings as atomic tokens and strip comments before looking for actual calls.
    private static IEnumerable<(string[] Configuration, bool Deferred)> Initializers(string body)
    {
        const string token = """(?s)//[^\r\n]*|/\*.*?(?:\*/|\z)|"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|\x60(?:\\.|[^\x60\\])*\x60|[\w$]+|\S""";
        var tokens = Regex.Matches(body, token).Select(match => match.Value)
            .Where(value => !value.StartsWith("//", StringComparison.Ordinal) &&
                            !value.StartsWith("/*", StringComparison.Ordinal)).ToArray();
        for (var i = 0; i + 1 < tokens.Length; i++)
        {
            if (tokens[i] != "SwaggerUIBundle" || tokens[i + 1] != "(") continue;
            // Inspect the enclosing statement only. General script execution belongs to browser evidence.
            var deferred = false;
            var inert = false;
            for (var j = i - 1; j >= 0 && tokens[j] is not (";" or "}"); j--)
            {
                if (tokens[j] == "if" && tokens[j..i] is ["if", "(", "false", ")", ..]) inert = true;
                if (tokens[j] == "onload" && tokens[j..i] is ["onload", "=", ..]) deferred = true;
                if (tokens[j] == "addEventListener" && tokens[j..i] is ["addEventListener", "(", var evt, ",", ..]
                    && evt.Trim('"', '\'') is "load" or "DOMContentLoaded") deferred = true;
            }
            if (!inert) yield return (tokens[(i + 2)..], deferred);
        }
    }

    private static void CheckConfiguration(string[] tokens)
    {
        Assert.True(tokens is ["{", ..], "Expected a static SwaggerUIBundle configuration.");
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        var i = 1;
        while (i < tokens.Length && tokens[i] != "}")
        {
            var key = tokens[i++];
            Assert.Matches("""^(?:[\w$]+|"[\w$]+"|'[\w$]+')$""", key);
            Assert.True(i < tokens.Length && tokens[i++] == ":", "Expected a property value.");
            var start = i;
            var depth = 0;
            while (i < tokens.Length)
            {
                var token = tokens[i];
                if (depth == 0 && token is "," or "}") break;
                if (token is "[" or "{" or "(") depth++;
                if (token is "]" or "}" or ")") depth--;
                Assert.True(depth >= 0, "Unbalanced property.");
                i++;
            }
            Assert.True(i > start && i < tokens.Length && depth == 0, "Invalid property value.");
            Assert.True(fields.TryAdd(key.Trim('"', '\''), string.Concat(tokens[start..i])),
                $"Duplicate Swagger property {key}.");
            if (tokens[i] == ",") i++;
        }
        Assert.True(i + 1 < tokens.Length && tokens[i] == "}" && tokens[i + 1] == ")", "Expected one configuration.");
        foreach (var alternate in new[] { "urls", "spec", "configUrl", "domNode" })
            Assert.False(fields.ContainsKey(alternate), $"Unexpected Swagger property {alternate}.");
        foreach (var (key, value) in new[] { ("url", "./openapi.json"), ("dom_id", "#swagger-ui"), ("layout", "StandaloneLayout") })
            Assert.True(fields.TryGetValue(key, out var actual) && (actual == $"\"{value}\"" || actual == $"'{value}'"),
                $"Unexpected Swagger property {key}.");
        Assert.Matches(@"^\[SwaggerUIBundle\.presets\.apis,SwaggerUIStandalonePreset,?\]$", fields.GetValueOrDefault("presets") ?? "");
    }

    private static void CheckPin(string root, string index, string css, string bundle, string preset)
    {
        // Check the local distribution pin. A source comment identifies the intended
        // version, while verification against the downloaded package belongs to BUILD.
        var evidence = new[] { index, css, bundle, preset };
        var packagePath = Path.Combine(root, "package.json");
        if (File.Exists(packagePath))
        {
            var package = GatewayFixture.ReadObject(packagePath);
            Assert.Equal("swagger-ui-dist", (string?)package["name"]);
            Assert.Equal("4.5.0", (string?)package["version"]);
        }
        else
        {
            Assert.True(evidence.Any(text => Regex.IsMatch(text,
                @"(?i)\bswagger[- ]ui(?:-dist)?(?:@|\s+v?)4\.5\.0(?![.\w-])")),
                "API-GW-SWAGGER missing local swagger-ui-dist@4.5.0 provenance. Package verification is pending.");
        }
    }
}
