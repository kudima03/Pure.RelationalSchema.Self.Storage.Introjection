# Changelog

All notable changes to Pure.RelationalSchema.Self.Storage.Introjection are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.3.0.0] — 2026-12-21

### Changed

- **Breaking:** `SchemasIntrojection` reads the stored column order. The columns of a table and of an index, and the column pairs of a foreign key, are sorted by their numeric `position` and no longer depend on the order in which the storage returns rows. Foreign key column pairs are read from the single `foreign_keys_to_columns` table of Pure.RelationalSchema.Self.Schema 0.1.0-preview.7.0.0 instead of the two foreign key link tables. Storage written by Pure.RelationalSchema.Self.Storage.Projection 0.1.0-preview.6.x has neither and is not converted: create the storage again from the new self-schema and re-project the schemas with Projection 0.1.0-preview.7.0.0 or later.
- **Breaking:** `Equals` of the introjected schema, table, column, column type, index and foreign key throws `NotSupportedException`, as `GetHashCode` and `ToString` already did. Before, an instance compared equal to itself.
- Updated `Pure.Primitives.Switches` to 3.0.0, `Pure.RelationalSchema.Self.Schema` to 0.1.0-preview.7.0.0 and `Pure.RelationalSchema.Storage.HashCodes` to 0.1.0-preview.3.0.0.

## [0.1.0-preview.2.0.0] — 2026-11-11

### Added

- The package now targets .NET 11 (`net11.0`) in addition to the existing
  target frameworks.

### Changed

- Updated the `Pure.Primitives.Switches` dependency from 1.2.0 to 2.0.0.
- Updated the `Pure.RelationalSchema.Self.Schema` dependency from
  0.1.0-preview.6.1.0 to 0.1.0-preview.6.2.0.
- Updated the `Pure.RelationalSchema.Storage.HashCodes` dependency from
  0.1.0-preview.2.2.0 to 0.1.0-preview.2.3.0.

### Fixed

- `SchemasIntrojection` now materializes schemas on the client.

## [0.1.0-preview.1.2.0] — 2026-10-23

### Added

- The package now includes `README.md`, shown on its nuget.org page.

### Changed

- Updated the `Pure.Primitives.Switches` dependency from 1.1.3 to 1.2.0.
- Updated the `Pure.RelationalSchema.Self.Schema` dependency from
  0.1.0-preview.6.0.1 to 0.1.0-preview.6.1.0.
- The assembly version is now derived from the release tag's major version, so
  it is `0.0.0.0` for 0.x releases (previously `1.0.0.0`). The public API is
  unchanged.

## [0.1.0-preview.1.1.1] — 2026-08-04

- Maintenance release: dependency and build updates.

## [0.1.0-preview.1.1.0] — 2026-06-07

- Maintenance release: dependency and build updates.

## [0.1.0-preview.1.0.0] — 2026-03-16

### Added

- Target framework support extended to `net7.0`, `net8.0`, and `net10.0`
  (previously `net9.0` only).

### Changed

- **Breaking:** the package is no longer marked AOT-compatible
  (`IsAotCompatible` set to `false`).

## [0.1.0-preview.0.1.0] — 2025-11-04

### Added

- **`SchemasIntrojection`** — the package's single public entry point, an
  `IQueryable<ISchema>` over an `IStoredSchemaDataSet`. Reads raw storage
  rows and lazily projects them into the `Pure.RelationalSchema` domain
  model: schemas, tables, columns, column types, indexes, and foreign
  keys.
