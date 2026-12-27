using FsCheck;
using FsCheck.Fluent;
using FsCheck.NUnit;
using Semver;

namespace ChangeSharp.Tests;

/// <summary>
/// Property-based tests (FsCheck) for the pure core invariants of ChangeSharp.
/// </summary>
[TestFixture]
public class PropertyTests
{
    private static readonly Gen<int> SmallInt = Gen.Choose(0, 50);
    private static readonly Gen<string> Word = Gen.Elements("alpha", "beta", "gamma", "delta", "feature", "fix", "cli", "docs");

    private static readonly FsCheck.Arbitrary<string> VersionString = Arb.From(
        from major in SmallInt
        from minor in SmallInt
        from patch in SmallInt
        select $"{major}.{minor}.{patch}");

    private static readonly FsCheck.Arbitrary<(string Category, string Impact)> ImpactCategory =
        Arb.From(Gen.Elements(
            ("Breaking Changes", "Major"),
            ("Removed", "Major"),
            ("Added", "Minor"),
            ("Changed", "Minor"),
            ("Deprecated", "Minor"),
            ("Fixed", "Patch"),
            ("Security", "Patch")));

    private static readonly FsCheck.Arbitrary<List<(string Category, string Bullet)>> ChangeEntries =
        Arb.From(
            from count in Gen.Choose(0, 8)
            from categories in Gen.ArrayOf(ImpactCategory.Generator, count)
            from words in Gen.ArrayOf(Word, count)
            select categories.Zip(words, (c, w) => (c.Category, $"- {w}")).ToList());

    private static readonly FsCheck.Arbitrary<List<string>> ProseLines =
        Arb.From(
            from count in Gen.Choose(1, 5)
            from words in Gen.ArrayOf(Word, count)
            select words.Select(w => $"> Note about {w}.").ToList());

    private static ChangeSet MakeChangeSet(string category, string bullet)
    {
        var cs = new ChangeSet();
        cs.GetSection(category).Add(bullet);
        return cs;
    }

    [FsCheck.NUnit.Property(QuietOnSuccess = true)]
    public Property ComputeVersion_IsValidSemVer_AndNeverDecreases() =>
        Prop.ForAll(VersionString, ImpactCategory, Word.ToArbitrary(), (version, category, word) =>
        {
            var changeSet = MakeChangeSet(category.Category, $"- {word}");
            string next = NextVersionComputer.ComputeVersion(version, changeSet);
            var before = SemVersion.Parse(version, SemVersionStyles.Strict);
            var after = SemVersion.Parse(next, SemVersionStyles.Strict);
            return SemVersion.ComparePrecedence(after, before) >= 0;
        });

    [FsCheck.NUnit.Property(QuietOnSuccess = true)]
    public Property ComputeVersion_ImpactOrdering_IsMonotonic() =>
        Prop.ForAll(VersionString, (version) =>
        {
            string patch = NextVersionComputer.ComputeVersion(version,
                MakeChangeSet("Fixed", "- fix"));
            string minor = NextVersionComputer.ComputeVersion(version,
                MakeChangeSet("Added", "- feature"));
            string major = NextVersionComputer.ComputeVersion(version,
                MakeChangeSet("Breaking Changes", "- break"));

            return Compare(patch, minor) <= 0 && Compare(minor, major) <= 0;
        });

    [FsCheck.NUnit.Property(QuietOnSuccess = true)]
    public Property ChangeSet_Merge_IsIdempotent() =>
        Prop.ForAll(ChangeEntries, entries =>
        {
            var original = BuildChangeSet(entries);
            var merged = original.Merge(original);
            return Normalize(merged) == Normalize(original);
        });

    [FsCheck.NUnit.Property(QuietOnSuccess = true)]
    public Property ChangelogParser_RoundTrip_PreservesGeneratedSections() =>
        Prop.ForAll(ChangeEntries, entries =>
        {
            string markdown = string.Join("\n", entries
                .GroupBy(e => e.Category, StringComparer.OrdinalIgnoreCase)
                .Select(g => $"### {g.Key}\n" + string.Join("\n", g.Select(e => e.Bullet))));
            var parsed = new ChangelogParser().Parse(markdown);
            return entries.All(e => parsed.GetSection(e.Category).Contains(e.Bullet));
        });

    [FsCheck.NUnit.Property(QuietOnSuccess = true)]
    public Property ChangeLog_Release_PreservesFreeformProse() =>
        Prop.ForAll(ProseLines, VersionString, (lines, version) =>
        {
            string prose = string.Join("\n", lines);
            var log = new ChangeLog($"# Changelog\n\n## [Unreleased]\n\n{prose}\n\n## [{version}] - 2024-01-01\n\n### Added\n- Initial\n");
            string released = log.ReleaseWithVersion(new DateTime(2024, 6, 1), "9.9.9", "### Fixed\n- A fix").ToString();
            var updated = new ChangeLog(released);
            return updated.GetUnreleasedProse() == prose
                   && updated.GetVersionContent("9.9.9")!.Contains("- A fix")
                   && updated.GetVersionContent(version)!.Contains("- Initial");
        });

    [FsCheck.NUnit.Property(QuietOnSuccess = true)]
    public Property SanitizeBranchName_IsIdempotent_AndRespectsMaxLength() =>
        Prop.ForAll(Word.ToArbitrary(), SmallInt.ToArbitrary(), (word, maxLength) =>
        {
            int limit = Math.Max(1, Math.Min(30, maxLength));
            var config = new PreReleaseConfig { MaxIdentifierLength = limit };
            var manager = new WorkspaceManager();
            string sanitized = manager.SanitizeBranchName($"feature/{word}/sub-1", config);
            return sanitized.Length <= limit
                   && sanitized == sanitized.ToLowerInvariant()
                   && sanitized.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-')
                   && manager.SanitizeBranchName(sanitized, config) == sanitized;
        });

    private static int Compare(string a, string b)
    {
        var left = SemVersion.Parse(a, SemVersionStyles.Strict);
        var right = SemVersion.Parse(b, SemVersionStyles.Strict);
        return SemVersion.ComparePrecedence(left, right);
    }

    private static ChangeSet BuildChangeSet(IEnumerable<(string Category, string Bullet)> entries)
    {
        var cs = new ChangeSet();
        foreach (var (category, bullet) in entries)
            cs.GetSection(category).Add(bullet);
        return cs;
    }

    private static string Normalize(ChangeSet cs) => string.Join("|", cs.Sections
        .OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
        .Select(kv => kv.Key + ":" + string.Join(";", kv.Value.OrderBy(x => x, StringComparer.Ordinal))));

}
