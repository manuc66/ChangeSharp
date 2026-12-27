### Breaking Changes
- `changesharp prerelease --promote` now enforces `--api-min-level` and `SemverPolicy.MaxImpact` gates before promoting. Automation that relies on bypassing them must pass `--allow-unsafe-promote` explicitly.
