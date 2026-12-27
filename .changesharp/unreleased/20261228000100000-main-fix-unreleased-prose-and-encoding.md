### Fixed
- Preserve freeform prose under `## [Unreleased]` when releasing or updating the unreleased section, and warn on status/validate/release when handwritten entries are not backed by fragments.
- Preserve UTF-8 BOM (or absence of BOM) and LF/CRLF line endings across written files instead of injecting a BOM and `Environment.NewLine`.
- Suppress `git` stderr when no repository is present so JSON output is clean.
