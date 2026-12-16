using System.Text.RegularExpressions;

namespace Restaurant.Tests;

public class SwaggerUiTests
{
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

        var html = Regex.Replace(index, @"(?s)<!--.*?-->", "");
        Assert.Matches("""(?i)<link\b(?=[^>]*\brel\s*=\s*["']stylesheet["'])[^>]*\bhref\s*=\s*["'](?:\./)?swagger-ui\.css["']""", html);
        Assert.Matches("""<[^>]+\bid\s*=\s*["']swagger-ui["']""", html);
        foreach (var script in new[] { "swagger-ui-bundle.js", "swagger-ui-standalone-preset.js" })
            Assert.Matches("""(?i)<script\b[^>]*\bsrc\s*=\s*["'](?:\./)?""" + Regex.Escape(script) + "[\"']", html);

        var scripts = Regex.Matches(html, @"(?is)<script\b[^>]*>(.*?)</script\s*>")
            .Select(match => Regex.Replace(match.Groups[1].Value, @"(?sm)/\*.*?\*/|^\s*//[^\r\n]*", ""));
        var initializer = Assert.Single(scripts, script => Regex.IsMatch(script, @"\bSwaggerUIBundle\s*\("));
        var config = Regex.Match(initializer, @"(?s)\bSwaggerUIBundle\s*\(\s*\{(.*?)\}\s*\)").Groups[1].Value;
        Assert.Single(Regex.Matches(config, """\burl\b["']?\s*:"""));
        Assert.Matches("""\burl\b["']?\s*:\s*["']\./openapi\.json["']\s*(?:,|$)""", config);
        Assert.DoesNotMatch("""\b(?:urls|configUrl|spec)\b["']?\s*:""", config);
        Assert.Matches("""\bdom_id\b["']?\s*:\s*["']#swagger-ui["']""", config);
        Assert.Matches("""\bpresets\b["']?\s*:\s*\[\s*SwaggerUIBundle\.presets\.apis\s*,\s*SwaggerUIStandalonePreset\s*,?\s*\]""", config);
        Assert.Matches("""\blayout\b["']?\s*:\s*["']StandaloneLayout["']""", config);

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
