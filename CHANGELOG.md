# Changelog

All notable changes to Pure.Diagram.RichRelationalModel.HashCodes are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.2.0.0] — 2026-12-17

### Changed

- **Breaking:** `DiagramSeriesRichRelationalModelHash` now includes the series
  `Color` (a `#RRGGBB` hex string), hashed after `Source`. Every field-by-field
  constructor takes a trailing `color` argument, either the raw `IString` or a
  precomputed `IDeterminedHash`; the four-argument constructors are removed.
- **Breaking:** Series and diagram hash values change, because series colors are
  now part of `DiagramSeriesRichRelationalModelHash` and of the series hashes inside
  `DiagramRichRelationalModelHash`.
- Updated `Pure.Diagram.Model.HashCodes` and
  `Pure.Diagram.RichRelationalModel.Abstractions` to `0.1.0-preview.2.0.0`.

## [0.1.0-preview.1.1.0] — 2026-11-11

### Added

- Added the `net11.0` target framework.

### Changed

- Updated `Pure.Diagram.Model.HashCodes` and
  `Pure.Diagram.RichRelationalModel.Abstractions` to `0.1.0-preview.1.1.0` and
  `Pure.HashCodes` to `2.2.0`.
- CI and the devcontainer now use the .NET 11 SDK.

## [0.1.0-preview.1.0.0] — 2026-04-20

### Changed

- **Breaking:** `SeriesRichRelationalModelHash` renamed to
  `DiagramSeriesRichRelationalModelHash`, matching the `Series` → `DiagramSeries`
  rename in `Pure.Diagram.RichRelationalModel.Abstractions`. Its constructors now
  take `IDiagramSeriesRichRelationalModel` instead of `ISeriesRichRelationalModel`.
- **Breaking:** `DiagramRichRelationalModelHash` constructors now accept
  `IEnumerable<IDiagramSeries>` instead of `IEnumerable<ISeries>` for the series
  parameter.
- Updated `Pure.Diagram.Model.HashCodes`, `Pure.Diagram.RichRelationalModel`, and
  `Pure.Diagram.RichRelationalModel.Abstractions` dependencies to
  `0.1.0-preview.1.0.0`.

## [0.1.0-preview.0.1.0] — 2026-04-01

### Added

- **`DiagramRichRelationalModelHash`** — deterministic `IDeterminedHash` over an
  `IDiagramRichRelationalModel`, combining hashes of its id, title, description,
  type id, diagram type, and series collection.
- **`DiagramTypeRichRelationalModelHash`** — deterministic `IDeterminedHash` over
  an `IDiagramTypeRichRelationalModel`, combining hashes of its id and name.
- **`SeriesRichRelationalModelHash`** — deterministic `IDeterminedHash` over an
  `ISeriesRichRelationalModel`, combining hashes of its id, diagram id, label, and
  source.
