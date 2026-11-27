# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [0.2.0]

### Added
- **JSONDiff Studio** — an ASP.NET Core web app (`src/JsonDiff.Web`) over the same comparison
  engine: paste two JSON documents and see summary tiles, a proportion bar, and the changes
  grouped into added/removed/changed, each located by path with old → new values. Includes an
  *ignore array order* toggle, a swap control and worked examples.
- `POST /api/diff` JSON endpoint (`{ left, right, ignoreArrayOrder }` → `{ identical, stats, changes }`)
  and a `/healthz` probe, so the engine is scriptable over HTTP as well as the command line.
- A multi-stage `Dockerfile` that builds and serves the studio.
- `WebApplicationFactory` integration tests for the studio page and the API.

### Changed
- `DiffStats` record and `DiffReport.Summarize(changes)` exposing added/removed/changed
  counts; the text report now reuses it for its summary line.

## [0.1.0]

### Added
- Structural JSON diff by JSON-Pointer path (added/removed/changed).
- `--json` and `--ignore-array-order`; scriptable exit codes; packable as a dotnet tool.
