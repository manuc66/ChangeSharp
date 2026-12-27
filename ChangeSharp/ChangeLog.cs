using System.Globalization;
using System.Text;

namespace ChangeSharp;

public class ChangeLog
{
    private readonly string _content;
    private readonly string _newLine;
    private string? _lastVersion = null;

    /// <summary>
    /// Template for the release header. Supported placeholders: {version}, {date} (yyyy-MM-dd).
    /// Must contain "## [{version}]" for subsequent releases to detect the current version.
    /// Defaults to <see cref="ChangeSharpConfig.ReleaseHeaderTemplate"/> when null.
    /// </summary>
    public string? ReleaseHeaderTemplate { get; set; }

    public string LastVersion
    {
        get {
            if (_lastVersion != null)
            {
                return _lastVersion;
            }
            Parse(out List<string> _, out string lastRelease);

            return lastRelease;
        }
    }


    public ChangeLog(string content)
    {
        _content = content;
        _newLine = TextFileFormat.DetectNewLine(content);
    }

    /// <summary>
    /// Returns the raw text under "## [Unreleased]" (excluding the header),
    /// or an empty string when the section is empty or missing.
    /// </summary>
    public string GetUnreleasedContent()
    {
        var (_, body, _) = SplitUnreleased();
        return string.Join(_newLine, body).Trim();
    }

    /// <summary>
    /// Returns freeform prose under "## [Unreleased]" (paragraphs, blockquotes,
    /// tables, ...) that is neither a fragment category heading nor a bullet item.
    /// This content is preserved across releases.
    /// </summary>
    public string GetUnreleasedProse()
    {
        var (_, body, _) = SplitUnreleased();
        return TextFileFormat.NormalizeLineEndings(string.Join("\n", body.Where(IsProseLine)).Trim(), _newLine);
    }

    internal string GetUnreleasedNonProseContent()
    {
        var (_, body, _) = SplitUnreleased();
        return string.Join("\n", body.Where(l => !IsProseLine(l))).Trim();
    }

    public ChangeLog UpdateUnReleased(params string[] changesets)
    {
        string unreleasedChanges = ChangeSetMerger.Merge(changesets).ToChangelogString();
        return ComposeWithUnreleased("## [Unreleased]", unreleasedChanges);
    }

    public override string ToString()
    {
        return _content;
    }

    public string? GetVersionContent(string version)
    {
        string[] lines = _content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        string headerPrefix = $"## [{version}]";

        int startIndex = -1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith(headerPrefix))
            {
                startIndex = i;
                break;
            }
        }

        if (startIndex == -1) return null;

        var contentLines = new List<string>();
        for (int i = startIndex + 1; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("## ")) break;
            contentLines.Add(lines[i]);
        }

        return TextFileFormat.NormalizeLineEndings(string.Join("\n", contentLines), _newLine).Trim();
    }

    public ChangeLog Release(DateTime dateTime, params string[] changesets)
    {
        return ReleaseWithVersion(dateTime, null, changesets);
    }

    public ChangeLog ReleaseWithVersion(DateTime dateTime, string? forcedVersion, params string[] changesets)
    {
        ChangeSet unreleasedChanges = ChangeSetMerger.Merge(changesets);

        List<string> beforeUnreleased = Parse(out List<string> afterUnreleased, out string lastRelease);

        string newVersion = forcedVersion ?? NextVersionComputer.ComputeVersion(lastRelease, unreleasedChanges);

        string template = string.IsNullOrWhiteSpace(ReleaseHeaderTemplate)
            ? new ChangeSharpConfig().ReleaseHeaderTemplate
            : ReleaseHeaderTemplate;
        string header = template
            .Replace("{version}", newVersion, StringComparison.Ordinal)
            .Replace("{date}", dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), StringComparison.Ordinal);

        string newContent = ComposeWithUnreleased(
            "## [Unreleased]",
            unreleasedChanges.ToChangelogString(),
            header,
            beforeUnreleased,
            afterUnreleased).ToString();

        ChangeLog changeLog = new(newContent)
        {
            _lastVersion = newVersion
        };
        return changeLog;
    }

    private ChangeLog ComposeWithUnreleased(
        string unreleasedHeader,
        string unreleasedChanges,
        string? releaseHeader = null,
        List<string>? beforeOverride = null,
        List<string>? afterOverride = null)
    {
        List<string> before;
        List<string> after;

        if (beforeOverride != null && afterOverride != null)
        {
            before = beforeOverride;
            after = afterOverride;
        }
        else
        {
            (before, _, after) = SplitUnreleased();
        }

        string prose = TextFileFormat.NormalizeLineEndings(GetUnreleasedProse(), "\n");
        string changes = TextFileFormat.NormalizeLineEndings(unreleasedChanges, _newLine).TrimEnd('\r', '\n');

        var parts = new List<string>(before) { unreleasedHeader, "" };
        if (prose.Length > 0)
        {
            parts.Add(TextFileFormat.NormalizeLineEndings(prose, _newLine));
            parts.Add("");
        }
        if (releaseHeader != null)
        {
            parts.Add(releaseHeader);
            parts.Add("");
        }
        parts.Add(changes);
        parts.Add("");
        parts.AddRange(after);

        return new ChangeLog(string.Join(_newLine, parts));
    }

    private (List<string> Before, List<string> Body, List<string> After) SplitUnreleased()
    {
        string[] lines = _content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        int header = Array.FindIndex(lines, x => x.StartsWith("## [Unreleased]", StringComparison.Ordinal));
        if (header < 0) return (lines.ToList(), new List<string>(), new List<string>());

        int next = -1;
        for (int i = header + 1; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("## ", StringComparison.Ordinal))
            {
                next = i;
                break;
            }
        }

        var before = lines.Take(header).ToList();
        var body = lines.Skip(header + 1)
            .Take(next < 0 ? lines.Length - header - 1 : next - header - 1)
            .ToList();
        var after = next < 0 ? new List<string>() : lines.Skip(next).ToList();
        return (before, body, after);
    }

    private static bool IsProseLine(string line)
    {
        string trimmed = line.Trim();
        if (trimmed.Length == 0) return false;
        if (trimmed.StartsWith("###", StringComparison.Ordinal)) return false;
        if (trimmed.StartsWith("- ", StringComparison.Ordinal)
            || trimmed.StartsWith("* ", StringComparison.Ordinal)
            || trimmed.StartsWith("+ ", StringComparison.Ordinal)) return false;
        return true;
    }

    private List<string> Parse(out List<string> afterUnreleased, out string lastRelease)
    {
        string[] lines = _content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

        List<string> beforeUnreleased = lines.TakeWhile(x => !x.StartsWith("## [Unreleased]") && !x.StartsWith("## [")).ToList();

        if (lines.Length > beforeUnreleased.Count && lines[beforeUnreleased.Count].StartsWith("## [Unreleased]"))
        {
            afterUnreleased = lines.Skip(beforeUnreleased.Count + 1)
                .SkipWhile(x => !x.StartsWith("## ")).ToList();
        }
        else
        {
            afterUnreleased = lines.Skip(beforeUnreleased.Count).ToList();
        }

        string? lastReleaseLine = afterUnreleased.Count > 0 ? afterUnreleased[0] : null;

        string? tempLastRelease = null;
        if (lastReleaseLine != null)
        {
            // Extract version from ## [version] - date
            var match = System.Text.RegularExpressions.Regex.Match(
                lastReleaseLine, @"##\s*\[(.*?)\]", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(5));
            if (match.Success)
            {
                tempLastRelease = match.Groups[1].Value;
            }
        }

        tempLastRelease ??= "0.0.0";
        lastRelease = tempLastRelease;

        return beforeUnreleased;
    }
}
