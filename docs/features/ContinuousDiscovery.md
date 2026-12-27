# Continuous Discovery and Smart Init

ChangeSharp is designed to evolve with your project. As you add new components (projects, packages) to your workspace, ChangeSharp can automatically discover and track them.

## Auto-discovery on Init

The `changesharp init` command is the entry point for configuring your workspace. It scans the current directory and its subdirectories for common project files:

- `.csproj` (C# Projects)
- `package.json` (Node.js/NPM packages)
- `Directory.Build.props` (MSBuild common properties)

These are automatically added to the `VersionTargets` in your `changesharp.json`.

## 🌍 Polyglot Support (Non-.NET Projects)

While ChangeSharp has native handlers for the files above, it is designed to be **polyglot-first**. You can track versions in any text file using `"Type": "regex"` in `changesharp.json`.

### Examples for Common Ecosystems

#### Python (`pyproject.toml`)
```json
{
  "Path": "pyproject.toml",
  "Type": "regex",
  "Regex": "version\\s*=\\s*\"(?<version>.*?)\""
}
```

#### Rust (`Cargo.toml`)
```json
{
  "Path": "Cargo.toml",
  "Type": "regex",
  "Regex": "^version\\s*=\\s*\"(?<version>.*?)\""
}
```

#### Java (`pom.xml`)
```json
{
  "Path": "pom.xml",
  "Type": "regex",
  "Regex": "<version>(?<version>.*?)</version>"
}
```

These examples ensure ChangeSharp is a first-class citizen in any multi-language monorepo or enterprise environment. Native handlers for these formats are planned in the roadmap.

## Additive Initialization

`init` is **additive**. If you run it in a workspace that already has a `changesharp.json`, it will:
1. Scan for components.
2. Filter out those already tracked in the configuration.
3. Add only the **newly discovered** components.
4. Leave existing configurations (like custom regex or versioning policies) untouched.

## Smart Warnings

The `changesharp status` command performs a background check for untracked components. If it finds a `.csproj` or `package.json` file that is not listed in your `changesharp.json`, it will display a warning:

```text
Warning: New components discovered but not tracked in changesharp.json:
  - NewService/NewService.csproj (MSBuild)
Run 'changesharp init' to add them to your configuration.
```

This ensures that you never forget to update your versioning configuration when the project structure grows.

## Opting out or limiting discovery

For repositories where the version is injected at build time (e.g. `/p:Version=...` in CI) or centralized in `Directory.Build.props`, auto-discovery can report dozens of irrelevant `.csproj` files as untracked. Configure `VersionDiscovery` in `changesharp.json`:

```json
{
  "VersionTargets": [
    { "Path": "Directory.Build.props", "Type": "msbuild" }
  ],
  "VersionDiscovery": {
    "Enabled": false,
    "IgnoredPaths": ["tests/**", "samples/**", "*.Tests.csproj"]
  }
}
```

Defaults (defined in `ChangeSharpConfig.cs`): `Enabled` is `true` and `IgnoredPaths` is empty. `IgnoredPaths` accepts `/`-separated glob patterns (`*`, `**`, `?`); a pattern without `/` also matches file names at any depth. Setting `Enabled: false` disables both `init` auto-discovery and the `status` untracked-targets warning.

## Preserving an existing changelog

`ReleaseHeaderTemplate` customizes the header written for each new release. Placeholders are `{version}` and `{date}` (`yyyy-MM-dd`); the template must contain `## [{version}]` so future releases can detect the current version. The default is `## [{version}] - {date}`.

```json
{
  "ReleaseHeaderTemplate": "## [{version}] - wrapper release"
}
```

Freeform prose (paragraphs, blockquotes, tables) under `## [Unreleased]` is preserved on `release`. Handwritten bullet entries there are **not** fragments and are not included in release notes: `status`, `validate`, and `release` emit a warning recommending that you move them into `.changesharp/unreleased/` fragments. Existing files keep their UTF-8 BOM (or lack of BOM) and LF/CRLF line endings.
