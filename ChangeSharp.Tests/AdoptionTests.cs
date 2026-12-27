using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ChangeSharp.Tests;

[TestFixture]
public class AdoptionTests
{
    private string _tempPath = string.Empty;

    [SetUp]
    public void SetUp()
    {
        _tempPath = Path.Combine(Path.GetTempPath(), "ChangeSharpAdoption_" + Guid.NewGuid());
        Directory.CreateDirectory(_tempPath);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempPath)) Directory.Delete(_tempPath, true);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "ChangeSharp.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Repository root not found.");
    }

    private static void WriteUtf8NoBom(string path, string content, string newLine = "\n")
    {
        File.WriteAllText(path, content.Replace("\r\n", "\n").Replace("\n", newLine), new UTF8Encoding(false));
    }

    [Test]
    public void InitializeAndRelease_DoNotAddBom_AndPreserveLf()
    {
        var manager = new WorkspaceManager(_tempPath);
        manager.Initialize();
        string fragmentPath = manager.CreateFragment("Added a feature", "Added");

        Assert.That(File.ReadAllBytes(fragmentPath).Take(3), Is.Not.EqualTo(new byte[] { 0xEF, 0xBB, 0xBF }));
        Assert.That(File.ReadAllBytes(fragmentPath), Does.Not.Contain((byte)0x0D));

        manager.Release(DateTime.Today);

        foreach (string path in new[]
        {
            Path.Combine(_tempPath, "changesharp.json"),
            Path.Combine(_tempPath, "CHANGELOG.md")
        })
        {
            if (path.Length == 0) continue;
            byte[] bytes = File.ReadAllBytes(path);
            Assert.That(bytes.Take(3), Is.Not.EqualTo(new byte[] { 0xEF, 0xBB, 0xBF }), $"Unexpected UTF-8 BOM in {path}");
            Assert.That(bytes, Does.Not.Contain((byte)0x0D), $"Unexpected CR in {path}");
        }
    }

    [Test]
    public void Release_PreservesExistingBomAndCrlf()
    {
        string changelogPath = Path.Combine(_tempPath, "CHANGELOG.md");
        const string changelog = "# Changelog\r\n\r\n## [Unreleased]\r\n\r\n## [0.1.0] - 2024-01-01\r\n\r\n### Added\r\n- Initial\r\n";
        File.WriteAllText(changelogPath, changelog, new UTF8Encoding(true));
        WriteUtf8NoBom(Path.Combine(_tempPath, "changesharp.json"), "{}");

        var manager = new WorkspaceManager(_tempPath);
        manager.CreateFragment("Added a feature", "Added");
        manager.Release(new DateTime(2024, 6, 1));

        byte[] bytes = File.ReadAllBytes(changelogPath);
        Assert.That(bytes.Take(3), Is.EqualTo(new byte[] { 0xEF, 0xBB, 0xBF }));
        string content = new UTF8Encoding(true).GetString(bytes, 3, bytes.Length - 3);
        Assert.That(content, Does.Contain("## [0.2.0] - 2024-06-01\r\n\r\n### Added\r\n- Added a feature"));
        Assert.That(content.Replace("\r\n", ""), Does.Not.Contain("\n"));
    }

    [Test]
    public void Release_PreservesUnreleasedProse_AndWarnsAboutHandwrittenContent()
    {
        const string prose = "> Maturity is tracked per feature in [docs/status.md](docs/status.md). Entries\n> below include preview and prototype work; ...";
        string changelogPath = Path.Combine(_tempPath, "CHANGELOG.md");
        WriteUtf8NoBom(changelogPath, $"# Changelog\n\n## [Unreleased]\n\n{prose}\n\n## [0.1.0] - 2024-01-01\n\n### Added\n- Initial\n");
        WriteUtf8NoBom(Path.Combine(_tempPath, "changesharp.json"), "{}");

        var manager = new WorkspaceManager(_tempPath);
        Assert.That(manager.GetUnreleasedWarning(), Does.Contain("freeform prose"));

        manager.CreateFragment("Added a feature", "Added");
        var (version, warnings) = manager.Release(new DateTime(2024, 6, 1));

        Assert.That(version, Is.EqualTo("0.2.0"));
        Assert.That(warnings.Any(w => w.Contains("freeform prose")), Is.True);
        string updated = File.ReadAllText(changelogPath);
        Assert.That(updated, Does.Contain(prose));
        Assert.That(updated, Does.Contain("- Added a feature"));
        Assert.That(manager.GetLatestRelease().Body, Does.Contain("- Added a feature"));
    }

    [Test]
    public void GetUnreleasedWarning_FlagsHandwrittenBulletEntries()
    {
        string changelogPath = Path.Combine(_tempPath, "CHANGELOG.md");
        WriteUtf8NoBom(changelogPath, "# Changelog\n\n## [Unreleased]\n\n### CLI: custom heading\n- Handwritten entry\n\n## [0.1.0] - 2024-01-01\n");
        WriteUtf8NoBom(Path.Combine(_tempPath, "changesharp.json"), "{}");

        var warning = new WorkspaceManager(_tempPath).GetUnreleasedWarning();

        Assert.That(warning, Is.Not.Null);
        Assert.That(warning, Does.Contain("handwritten entries that are not fragments"));
    }

    [Test]
    public void DiscoverVersionTargets_CanBeDisabledOrFiltered()
    {
        Directory.CreateDirectory(Path.Combine(_tempPath, "src"));
        Directory.CreateDirectory(Path.Combine(_tempPath, "tests"));
        Directory.CreateDirectory(Path.Combine(_tempPath, "samples"));
        WriteUtf8NoBom(Path.Combine(_tempPath, "src/App.csproj"), "<Project />");
        WriteUtf8NoBom(Path.Combine(_tempPath, "tests/App.Tests.csproj"), "<Project />");
        WriteUtf8NoBom(Path.Combine(_tempPath, "samples/Sample.csproj"), "<Project />");
        WriteUtf8NoBom(Path.Combine(_tempPath, "Directory.Build.props"), "<Project><PropertyGroup><Version>1.0.0</Version></PropertyGroup></Project>");

        WriteUtf8NoBom(Path.Combine(_tempPath, "changesharp.json"), """
            {
              "VersionDiscovery": {
                "Enabled": false
              }
            }
            """);
        Assert.That(new WorkspaceManager(_tempPath).DiscoverNewTargets(), Is.Empty);

        WriteUtf8NoBom(Path.Combine(_tempPath, "changesharp.json"), """
            {
              "VersionDiscovery": {
                "IgnoredPaths": ["tests/**", "*.csproj"]
              }
            }
            """);
        var remaining = new WorkspaceManager(_tempPath).DiscoverNewTargets();
        Assert.That(remaining.Select(t => t.Path), Is.EquivalentTo(new[] { "Directory.Build.props" }));
    }

    [Test]
    public void Release_UsesConfiguredHeaderTemplate_AndRejectsInvalidTemplate()
    {
        string changelogPath = Path.Combine(_tempPath, "CHANGELOG.md");
        WriteUtf8NoBom(changelogPath, "# Changelog\n\n## [Unreleased]\n\n## [0.6.0] - wrapper release\n");
        WriteUtf8NoBom(Path.Combine(_tempPath, "changesharp.json"), """
            {
              "ReleaseHeaderTemplate": "## [{version}] - wrapper release"
            }
            """);
        var manager = new WorkspaceManager(_tempPath);
        manager.CreateFragment("Added a feature", "Added");

        var (version, _) = manager.Release(new DateTime(2024, 6, 1), forcedVersion: "0.7.0");

        Assert.That(version, Is.EqualTo("0.7.0"));
        Assert.That(File.ReadAllText(changelogPath), Does.Contain("## [0.7.0] - wrapper release"));
        Assert.That(manager.GetLatestRelease().Version, Is.EqualTo("0.7.0"));

        WriteUtf8NoBom(Path.Combine(_tempPath, "changesharp.json"), """
            {
              "ReleaseHeaderTemplate": "## {version} - no bracket"
            }
            """);
        manager.CreateFragment("Fixed a bug", "Fixed");
        Assert.Throws<InvalidOperationException>(() => manager.Release(DateTime.Today));
    }

    [Test]
    public void DocExamples_DeserializeWithRealConfigTypes()
    {
        string docPath = Path.Combine(FindRepoRoot(), "docs/features/ContinuousDiscovery.md");
        string doc = File.ReadAllText(docPath);
        int start = doc.IndexOf("### Examples for Common Ecosystems", StringComparison.Ordinal);
        int end = doc.IndexOf("## Additive Initialization", StringComparison.Ordinal);
        Assert.That(start, Is.GreaterThanOrEqualTo(0));
        Assert.That(end, Is.GreaterThan(start));

        var blocks = Regex.Matches(doc[start..end], @"```json\s*(?<json>.*?)```", RegexOptions.Singleline);
        Assert.That(blocks.Count, Is.EqualTo(3));

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        foreach (Match block in blocks)
        {
            string json = block.Groups["json"].Value;
            Assert.That(json, Does.Not.Contain("\"Handler\""), "Doc example still uses the removed 'Handler' property.");
            var target = JsonSerializer.Deserialize<VersionTargetConfig>(json, options);
            Assert.That(target, Is.Not.Null);
            Assert.That(target!.Type, Is.EqualTo("regex"), $"Doc example Type mismatch: {json}");
            Assert.That(target.Regex, Is.Not.Null.And.Not.Empty, $"Doc example missing Regex: {json}");
        }
    }
}
