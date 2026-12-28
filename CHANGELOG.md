# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [3.1.0] - 2026-12-28

### Added
- Complete `renovate.json` with NuGet/pip/GitHub Actions managers, digest pinning, grouped minor/patch updates, dependency dashboard and a custom manager for the `dotnet-stryker` CLI version.

### Fixed
- Rebase the release commit onto the latest `main` before tagging so an approved release does not fail its atomic push when `main` advances during environment approval.
- Include the 128x128 PNG project icon (`PackageIcon`), MIT license expression and README in both NuGet tool packages (`ChangeSharp.Cli` and `ChangeSharp.Mcp`).

## [3.0.0] - 2026-12-28

### Breaking Changes
- `changesharp prerelease --promote` now enforces `--api-min-level` and `SemverPolicy.MaxImpact` gates before promoting. Automation that relies on bypassing them must pass `--allow-unsafe-promote` explicitly.

### Changed
- Migrate `ChangeSharp.sln` to `ChangeSharp.slnx` and update CI, Stryker config, and repo-root discovery in tests to use the new solution format.

### Added
- Run the release prepare job on every push to main; keep the release job manual via a protected environment with required reviewers
- Roadmap: document the on-demand (workflow_dispatch) release option
- Add FsCheck property-based tests (`FsCheck.NUnit`) covering SemVer monotonicity, change-set merge idempotence, parser round-trip, `[Unreleased]` prose preservation and branch-name sanitization.
- Add Stryker.NET mutation testing (`stryker-config.json` + `mutation` CI job, report-only with `break: 0`).
- Add a project icon (`docs/assets/logo.svg`) used as the documentation logo/favicon and in the README.
- Trigger the release workflow manually (workflow_dispatch) instead of on every push to main
- Add command: append a change to the open changelist (--separate/--fragment/--changelist), trunk-safe on the default branch
- SemverPolicy.BranchMaxImpact: per-branch impact caps (e.g. release/* only accepts fixes)
- Validate the public API surface with a single command (changesharp validate --api-surface): regenerate surfaces, check baselines, derive impact vs origin/main, gate fragments - CI job reduced to one step
- Support piping the fragment description via stdin or a file (--file) in changesharp new
- Interactive category menu in changesharp new: arrow-key navigation, descriptions with SemVer impact, Enter/Esc/number shortcuts
- Add `VersionDiscovery.Enabled` and `VersionDiscovery.IgnoredPaths` (glob patterns) to disable or limit automatic target discovery on centrally versioned repositories.
- Add `ReleaseHeaderTemplate` with `{version}` and `{date}` placeholders for custom release headers.
- Add `--allow-unsafe-promote`, `--api-min-level` and `--api-min-level-warn` to `changesharp prerelease --promote`.
- SemverPolicy.MaxImpact cap: block fragments/releases that would force a Major bump unless --allow-major is passed (new + release)
- Sample workspace samples/maximpact-gate demonstrating the MaxImpact cap (run-demo.sh)
- Dogfood the API Surface Gate on ChangeSharp itself: committed baselines (CLI help, MCP tools, library public API) + update script + api-surface CI job + PublicApiBaselineTests
- Expose the safety gates on MCP tools: validate_fragments apiMinLevel, perform_release allowMajor/apiMinLevel
- Unify safety-gate orchestration in the library (GetCreateFragmentError, GetReleaseGateResult) so the CLI and MCP share the same gate sequence
- Record explicit --allow-major decisions in release output (audit trail, CLI + MCP)
- Document the full release flow (commit, tag, forge release) after changesharp release in the README

### Fixed
- Preserve freeform prose under `## [Unreleased]` when releasing or updating the unreleased section, and warn on status/validate/release when handwritten entries are not backed by fragments.
- Preserve UTF-8 BOM (or absence of BOM) and LF/CRLF line endings across written files instead of injecting a BOM and `Environment.NewLine`.
- Suppress `git` stderr when no repository is present so JSON output is clean.
- Exclude thin CLI/MCP entry points from Codecov coverage (they are not unit-tested by design)
- Require an explicit category when changesharp new is non-interactive (no silent default to Added)
- Fix `VersionTargets` doc examples to use `"Type": "regex"` instead of the removed `"Handler": "Regex"` property, with a test deserializing examples against the real config types.
- Mark `docs/CodeReview.md` and `docs/AuditPlan.md` as historical documents and document the tool version required for features added after 2.9.0.
- `MSBuildVersionHandler` no longer creates `<Version>` in files that omit it; it only updates existing `<Version>` / `<VersionPrefix>` elements and returns a warning when skipped.
- Preserve comments, blank lines, XML declaration and line endings when updating MSBuild version files.
- Upgrade actions/checkout and actions/setup-dotnet to v5 (Node 24)
- Keep CLI/MCP measured in Codecov (no masking); lower patch gate to 70%
- Reduce CodeFactor cognitive-complexity findings in the interactive category menu and version-bump computation (behavior-preserving refactor)

## [2.9.0] - 2026-08-21

### Added
- Add --version option to changesharp publish to output any released version

## [2.8.0] - 2026-08-21

### Added
- Add changesharp publish command: output latest release version and changelog segment for forge releases

## [2.7.1] - 2026-08-21

### Fixed
- Push NuGet packages before creating the git release commit/tag so a failed publish does not leave a release without packages

## [2.7.0] - 2026-08-21

### Added
- Publish ChangeSharp tools to NuGet.org via the Trusted Publishing (OIDC) flow

## [2.6.1] - 2026-08-21

### Fixed
- Add explicit permissions block to the build job (CodeQL missing-workflow-permissions)

## [2.6.0] - 2026-08-21

### Added
- Add Snyk badge to README (license and vulnerability scanning)
- Add CodeFactor badge to README

## [2.5.0] - 2026-08-21

### Added
- Add CodeQL workflow and badge to the README

## [2.4.1] - 2026-08-21

### Fixed
- Fix SonarCloud quality gate findings: regex timeouts, absolute git path, job-scoped workflow permissions, locked docs dependencies, pinned Codecov action

## [2.4.0] - 2026-08-21

### Added
- Add SonarCloud analysis and Codecov coverage upload to the CI workflow

### Fixed
- Release workflow skipped only when no unreleased fragments exist (gate on fragment count, not the 0.0.0 sentinel)

## [2.3.0] - 2026-08-21

### Added
- Add a CocoIndex pipeline (cocoindex/) that incrementally indexes docs/ into searchable sections

## [2.2.0] - 2026-08-21

### Added
- Honor Security.DryRunByDefault config in the CLI release command (default to dry-run when enabled)

### Fixed
- Align docs with implementation: API surface gate is CI-driven, fragments are deleted (not archived) after release, config keys use PascalCase, monorepo marked as roadmap

## [2.1.0] - 2026-08-21

### Added
- Add a Getting Started guide to the documentation site

## [2.0.2] - 2026-08-21

### Fixed
- Convert Obsidian wikilinks to standard Markdown links in docs so they resolve in MkDocs

## [2.0.1] - 2026-08-21

### Fixed
- Skip the release workflow when there are no unreleased fragments instead of failing on dry-run

## [2.0.0] - 2026-08-21

### Changed
- github-release.yml sample: switch from on-push to manual workflow_dispatch trigger
- Version propagation handlers now return warnings when target files are missing instead of silently skipping
- Remove unused System.CommandLine.NamingConventionBinder dependency
- Add PackAsTool to ChangeSharp.Mcp
- Remove unnecessary Version from test project
- MSBuildVersionHandler no longer overwrites VersionPrefix when Version exists (preserves MinVer compatibility)
- MCP: default AllowAgentRelease to true, document security config in McpIntegration.md
- ChangeSet: mark hardcoded category properties as Obsolete
- ChangeLog: re-add [Unreleased] section after each release
- LoadConfig throws on corrupt JSON instead of returning a silent default config
- VersionTargetConfig: omit null Regex/JsonPath/Replacement in JSON output
- WorkspaceManager: return warnings instead of writing to Console.Error
- ComputeVersionWithWarning warns when current version is not valid SemVer instead of silently falling back to 0.0.0
- docs: align Changed default across all docs (code default is Minor)
- Release order: version propagation now happens before fragment cleanup to make failures recoverable
- Roadmap Step 16 aligned with actual --api-min-level implementation

### Added
- Approval gates: Security config section (RequireApproval, AllowAgentRelease, DryRunByDefault)
- --require-approval flag on release command
- CHANGESHARP_ALLOW_UNSAFE_RELEASE environment variable check
- tests: slug truncation, Deindent common indent, prerelease dry-run
- Repository root README.md
- AGENTS.md with high-level guardrails to prevent docs/code drift and silent error handling
- tests: add coverage for hierarchical JsonPath, null Regex, and headingless parser input
- CLI --json output for all commands (init, new, status, validate, release, prerelease)
- RegexVersionHandler: Replacement field with $VERSION placeholder support
- Publish documentation site via MkDocs Material on GitHub Pages
- MCP perform_release tool enforces security policy from changesharp.json
- changesharp remove command to list, delete individual fragments, or remove all

### Fixed
- CI samples updated from .NET 8 to .NET 10 SDK
- CreateFragment timestamp changed from second to millisecond resolution to prevent filename collisions
- tests: fix test naming typos (ComputeAPath->ComputeAPatch, typo fixes)
- SemVer Rules.md Safety Gates section aligned with actual --api-min-level approach
- ExitCodes.md transactional integrity section aligned with actual resume behavior
- ChangelogParser: fix Deindent falsely treating non-heading hash lines as headings
- Prereleases.md: channel examples now include branch slug (matches actual output)
- Prereleases.md: added --dry-run to CLI commands
- MCP: consistent DateTime.Today, ToChangelogString, dynamic server version
- ChangeLog.UpdateUnReleased: handle both \r\n and \n newlines
- CreatePrerelease: warn on corrupt info.json instead of silent reset
- SanitizeBranchName: avoid redundant LoadConfig call
- CLI: decouple --api-min-level from --dry-run so dry-run previews are not blocked
- NextVersionComputer: throw on invalid SemVer instead of silent fallback to 0.0.0
- Grant contents:write permission to the GitHub Actions release workflow so it can push the release commit
- PromotePrerelease no longer forces an outdated BaseVersion, avoiding version/content mismatch when fragments were added between prerelease creation and promotion
- MSBuildVersionHandler: update both Version and VersionPrefix elements
- JsonVersionHandler: warn when JSON path creates intermediate nodes
- Release: validate all fragments before moving to releasing directory
- JsonVersionHandler now supports nested JSON paths via dot notation (e.g. "meta.version")
- SemVer Rules doc: corrected Changed default from Major to Minor to match code
- FragmentNaming.md and Prereleases.md: filename format aligned with code (yyyyMMddHHmmssfff)
- Prereleases.md: --channel marked as implemented (was "Future Enhancement")
- Validator and parser now agree: only level-3 headings (###) are accepted in fragments
- Validator flags each unrecognized category individually instead of only when all are unknown
- Release: respect forcedVersion parameter on resume path

## [1.0.0] - 2026-06-24

### Changed
- Improved determinism of changesharp.json to reduce merge conflicts

### Added
- Documented frictionless merge workflow
- Added MCP server for AI agent integration
