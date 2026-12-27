namespace ChangeSharp.Tests;

public class ChangeLogTests
{
    [Test]
    public void ItCanUpdateTheUnreleasedSection()
    {
        var output = new ChangeLog(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.0.1] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
").UpdateUnReleased(@"
        ### Changed
        - Improved existing feature 1.

        ",
            @" ### Fixed
        - Bug fix 1.
        - Bug fix 2.
        ",
            @"
        ### Added
        - New feature 1.
        - New feature 2."
        ).ToString();

        Assert.That(output, Is.EqualTo(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed
- Improved existing feature 1.

### Added
- New feature 1.
- New feature 2.

### Fixed
- Bug fix 1.
- Bug fix 2.

## [0.0.1] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
"));
    }

    [Test]
    public void ItCanUpdateTheUnreleasedSectionByReplacingExistingContent()
    {
        var output = new ChangeLog(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed
- Improved existing feature qsdqsnldnk.

### Added
- New feature fdgdfg.

### Secirity
- Address CVS-2131314

## [0.0.1] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
").UpdateUnReleased(@"
        ### Changed
        - Improved existing feature 1.

        ",
            @" ### Fixed
        - Bug fix 1.
        - Bug fix 2.
        ",
            @"
        ### Added
        - New feature 1.
        - New feature 2."
        ).ToString();

        Assert.That(output, Is.EqualTo(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed
- Improved existing feature 1.

### Added
- New feature 1.
- New feature 2.

### Fixed
- Bug fix 1.
- Bug fix 2.

## [0.0.1] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
"));
    }
    [Test]
    public void ItCanGetLastReleaseWhenUnlreseaseIsPresent()
    {
        ChangeLog changeLog = new ChangeLog(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed
- Improved existing feature qsdqsnldnk.

### Added
- New feature fdgdfg.

### Secirity
- Address CVS-2131314

## [0.1.0] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
");
        
        Assert.That(changeLog.LastVersion, Is.EqualTo("0.1.0"));
    }
    [Test]
    public void ItCanGetLastReleaseWhenUnlreseaseIsNotThere()
    {
        ChangeLog changeLog = new ChangeLog(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
");
        
        Assert.That(changeLog.LastVersion, Is.EqualTo("0.1.0"));
    }
    [Test]
    public void ItCanGetLastReleaseWhenUNoVersion()
    {
        ChangeLog changeLog = new ChangeLog(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).");
        
        Assert.That(changeLog.LastVersion, Is.EqualTo("0.0.0"));
    }


    [Test]
    public void Release_ReaddsUnreleasedSection()
    {
        var result = new ChangeLog(@"# Changelog

## [Unreleased]

### Added
- Feature

## [0.1.0] - 2024-01-01

### Added
- Initial
").ReleaseWithVersion(new DateTime(2024, 6, 1), null, "### Added\n- New feature");

        Assert.That(result.ToString(), Does.Contain("## [Unreleased]"));
        Assert.That(result.ToString(), Does.Contain("## [0.2.0] - 2024-06-01"));

        // [Unreleased] should appear BEFORE the new version
        int unreleasedIdx = result.ToString().IndexOf("## [Unreleased]");
        int versionIdx = result.ToString().IndexOf("## [0.2.0]");
        Assert.That(unreleasedIdx, Is.LessThan(versionIdx));
    }

    [Test]
    public void ItCanProduceARelease()
    {
        ChangeLog changeLog = new ChangeLog(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed
- Improved existing feature qsdqsnldnk.

### Added
- New feature fdgdfg.

### Secirity
- Address CVS-2131314

## [0.1.0] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
").Release(new DateTime(2023, 7, 9, 12, 5, 2, 3, 11),@"
        ### Breaking Changes
        - Improved existing feature 1.

        ",
            @" ### Fixed
        - Bug fix 1.
        - Bug fix 2.
        ",
            @"
        ### Added
        - New feature 1.
        - New feature 2."
        );
        
        Assert.That(changeLog.LastVersion, Is.EqualTo("1.0.0"));
        Assert.That(changeLog.ToString(), Is.EqualTo(@"# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.0] - 2023-07-09

### Breaking Changes
- Improved existing feature 1.

### Added
- New feature 1.
- New feature 2.

### Fixed
- Bug fix 1.
- Bug fix 2.

## [0.1.0] - 2014-05-31

### Added

- This CHANGELOG file to hopefully serve as an evolving example of a
  standardized open source project CHANGELOG.
- CNAME file to enable GitHub Pages custom domain.
- README now contains answers to common questions about CHANGELOGs.
- Good examples and basic guidelines, including proper date formatting.
- Counter-examples: ""What makes unicorns cry?"".
"));
    }

    [Test]
    public void Release_PreservesFreeformProseUnderUnreleased()
    {
        const string prose = "> Maturity is tracked per feature in [docs/status.md](docs/status.md). Entries\n> below include preview and prototype work.";
        var changelog = new ChangeLog($@"# Changelog

## [Unreleased]

{prose}

## [0.1.0] - 2024-01-01

### Added
- Initial
");

        var result = changelog.ReleaseWithVersion(new DateTime(2024, 6, 1), null, "### Added\n- New feature").ToString();

        Assert.That(result, Does.Contain($"## [Unreleased]\n\n{prose}\n\n## [0.2.0] - 2024-06-01"));
        Assert.That(result, Does.Contain("- Initial"));
        Assert.That(new ChangeLog(result).GetUnreleasedProse(), Is.EqualTo(prose));
    }

    [Test]
    public void UpdateUnReleased_PreservesFreeformProseUnderUnreleased()
    {
        const string prose = "> Project-specific note that must not be lost.";
        var changelog = new ChangeLog($@"# Changelog

## [Unreleased]

{prose}

## [0.1.0] - 2024-01-01

### Added
- Initial
");

        var result = changelog.UpdateUnReleased("### Added\n- New feature").ToString();

        Assert.That(result, Does.Contain(prose));
        Assert.That(result, Does.Contain("- New feature"));
    }

    [Test]
    public void Release_PreservesCrlfLineEndings()
    {
        string crlfInput = "# Changelog\r\n\r\n## [Unreleased]\r\n\r\n## [0.1.0] - 2024-01-01\r\n\r\n### Added\r\n- Initial\r\n";

        string result = new ChangeLog(crlfInput)
            .ReleaseWithVersion(new DateTime(2024, 6, 1), null, "### Added\n- New feature")
            .ToString();

        Assert.That(result, Does.Not.Contain("\r\n\r\n\r\n"));
        Assert.That(result.Replace("\r\n", ""), Does.Not.Contain("\n"));
        Assert.That(result, Does.Contain("## [0.2.0] - 2024-06-01\r\n\r\n### Added\r\n- New feature"));
    }

    [Test]
    public void Release_UsesConfiguredHeaderTemplate()
    {
        var changelog = new ChangeLog("# Changelog\n\n## [Unreleased]\n\n## [0.1.0] - wrapper release\n")
        {
            ReleaseHeaderTemplate = "## [{version}] - wrapper release"
        };

        string result = changelog.ReleaseWithVersion(new DateTime(2024, 6, 1), "0.6.0", "### Added\n- New feature").ToString();

        Assert.That(result, Does.Contain("## [0.6.0] - wrapper release"));
        Assert.That(new ChangeLog(result).LastVersion, Is.EqualTo("0.6.0"));
    }
}