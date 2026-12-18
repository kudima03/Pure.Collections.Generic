# Changelog

All notable changes to Pure.Collections.Generic are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.4.0.0] — 2026-12-18

### Changed

- **Breaking:** `Equals` now throws `NotSupportedException` on every
  collection, as `GetHashCode` and `ToString` already did. Previously, two
  collections with equal contents silently compared as different. This also
  affects `==` and `!=` between two different instances of the same collection
  type, and `x == null` on a non-null variable: use `x is null` instead.
- **Breaking:** `OrderedDictionary<TSource, TKey, TValue>` now throws
  `ArgumentException` from every member when the source contains duplicate
  keys. Previously, enumeration, `Keys` and `Values` returned the same key
  more than once. Remove the duplicates from the source, or use
  `Lookup<TSource, TKey, TValue>` to keep several values per key.

### Fixed

- `OrderedDictionary<TSource, TKey, TValue>` now enumerates its source once, on
  first access, and calls each selector once per item. Previously, lookups and
  enumeration could disagree when the source returned different items on each
  enumeration.
- Duplicate keys in `Dictionary<TSource, TKey, TValue>` and
  `OrderedDictionary<TSource, TKey, TValue>` now cause an `ArgumentException`,
  and a missing key in their indexers causes a `KeyNotFoundException`.
  Previously, keys that throw from `ToString`, as all Pure primitives do,
  turned both into a `NotSupportedException`.

---

## [0.1.0-preview.3.1.0] — 2026-11-11

### Added

- .NET 11 support: the package now also targets `net11.0`.

### Changed

- Updated `Pure.HashCodes.Abstractions` to `1.0.0`, the .NET 11 release.

---

## [0.1.0-preview.3.0.0] — 2025-12-08

### Added

- Multi-targeting: the package now targets `net8.0`, `net9.0`, and `net10.0`,
  in addition to `net9.0`.

### Changed

- Removed the direct package dependency on `Pure.HashCodes`; the library now
  depends only on `Pure.HashCodes.Abstractions`.
- `OrderedDictionary<TSource, TKey, TValue>` no longer copies its source
  sequence eagerly on construction; the source is enumerated lazily again,
  restoring deferred-evaluation semantics (reverts the eager copy introduced
  in `0.1.0-preview.2.0.1`).

---

## [0.1.0-preview.2.0.1] — 2025-11-18

### Fixed

- `OrderedDictionary<TSource, TKey, TValue>` no longer enumerated its source
  sequence more than once during construction.

---

## [0.1.0-preview.2.0.0] — 2025-11-04

### Changed

- **Breaking:** `IDeterminedHash` — used throughout every collection
  constructor's `determinedHashFactory` parameter — moved from the
  `Pure.HashCodes` namespace/package to `Pure.HashCodes.Abstractions`.
  Consumers must update their `using` directives and package references
  accordingly.

---

## [0.1.0-preview.1.1.0] — 2025-10-12

### Added

- **`OrderedDictionary<TSource, TKey, TValue>`** — an
  `IReadOnlyDictionary<TKey, TValue>` that preserves the source sequence's
  enumeration order while providing key-based lookup, keyed by
  `IDeterminedHash` equality.

---

## [0.1.0-preview.1.0.0] — 2025-10-06

### Added

- **`Lookup<TSource, TKey, TValue>`** implementing `ILookup<TKey, TValue>`,
  grouping multiple values per key using `IDeterminedHash`-based equality.

### Changed

- Declared the package as AOT-compatible (`IsAotCompatible`), replacing the
  separate trim/AOT analyzer flags.

---

## [0.1.0-preview.0.1.0] — 2025-08-07

Initial preview release.

### Added

- **`Array<T>`** — an immutable, lazily materialized wrapper over
  `IEnumerable<T>`.
- **`Set<T>`** — a lazily materialized, immutable hash set with membership
  and equality determined by `IDeterminedHash`.
- **`Dictionary<TSource, TKey, TValue>`** — a lazily materialized, immutable
  `IReadOnlyDictionary<TKey, TValue>` keyed by `IDeterminedHash` equality.
- **`EqualityComparerByDeterminedHash<T>`** — an `IEqualityComparer<T>` that
  compares and hashes values via their `IDeterminedHash` byte sequences.
