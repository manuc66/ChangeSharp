### Fixed
- `MSBuildVersionHandler` no longer creates `<Version>` in files that omit it; it only updates existing `<Version>` / `<VersionPrefix>` elements and returns a warning when skipped.
- Preserve comments, blank lines, XML declaration and line endings when updating MSBuild version files.
