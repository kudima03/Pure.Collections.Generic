# Pure.Collections.Generic

Generic collection types for the **Pure** ecosystem — immutable-friendly collections, most of them backed by `IDeterminedHash` equality.

[![.NET build & test](https://github.com/kudima03/Pure.Collections.Generic/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Collections.Generic/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Collections.Generic/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Collections.Generic/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Collections.Generic)](https://www.nuget.org/packages/Pure.Collections.Generic)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.Collections.Generic` provides collection types designed to integrate with the `IDeterminedHash` equality model. `Set<T>`, `Dictionary<TSource, TKey, TValue>`, `OrderedDictionary<TSource, TKey, TValue>` and `Lookup<TSource, TKey, TValue>` take a `Func<T, IDeterminedHash>` (or `Func<TKey, IDeterminedHash>`) hash factory and compare elements or keys by the byte sequence of the hash it returns. `Array<T>` takes no hash factory and does no hash-based comparison.

The dictionary and lookup types are built from a `source` sequence plus key and value selectors, and every collection builds its contents lazily on first access. The source is enumerated once, and every member reads from that result.

`Dictionary` and `OrderedDictionary` require unique keys: if the source contains duplicates, every member throws `ArgumentException`. Their indexers throw `KeyNotFoundException` for a missing key. Neither message includes the key, because Pure types throw from `ToString`. `Set<T>` drops duplicates silently, and `Lookup` groups them.

## Types

| Type | Description |
|------|-------------|
| `Set<T>` | Hash set (`IEnumerable<T>`); elements are deduplicated by the hash returned from a `Func<T, IDeterminedHash>` |
| `Dictionary<TSource, TKey, TValue>` | Read-only dictionary (`IReadOnlyDictionary<TKey, TValue>`) built from `TSource` items with key and value selectors; keys are compared by `IDeterminedHash` |
| `OrderedDictionary<TSource, TKey, TValue>` | Like `Dictionary`, but enumeration and `Keys`/`Values` follow the source order |
| `Lookup<TSource, TKey, TValue>` | Multi-value lookup (`ILookup<TKey, TValue>`) built from `TSource` items; keys are grouped by `IDeterminedHash` |
| `Array<T>` | Lazily materialized array wrapper over an `IEnumerable<T>`; no hash factory, no hash-based equality |

All types live in the `Pure.Collections.Generic` namespace. The `IEqualityComparer<T>` that the hash-based collections use internally is not part of the public API.

## Usage

```csharp
using Pure.Collections.Generic;
using Pure.HashCodes;
using Pure.Primitives.Abstractions.String;
using String = Pure.Primitives.String.String;

string[] words = ["a", "b", "a"];

// Dictionary<TSource, TKey, TValue>: build from a source sequence.
Dictionary<string, IString, int> lengths = new Dictionary<string, IString, int>(
    words.Distinct(),
    x => new String(x),
    x => x.Length,
    x => new DeterminedHash(x)
);

// Keys are looked up by hash, so a different IString instance with the same
// text finds the same entry.
Console.WriteLine(lengths[new String("a")]); // 1

// Set<T>: elements with equal hashes are deduplicated.
Set<IString> set = new Set<IString>(
    [new String("a"), new String("a"), new String("b")],
    x => new DeterminedHash(x)
);

Console.WriteLine(set.Count()); // 2

// Array<T>: no hash factory.
Array<int> array = new Array<int>([1, 2, 3]);

Console.WriteLine(array.Sum()); // 6
```

## Design Principles

- **Hash-based equality** — `Set<T>`, `Dictionary`, `OrderedDictionary` and `Lookup` compare elements or keys by their `IDeterminedHash` byte sequences, not by `object.GetHashCode()`. `Array<T>` is a plain lazy array wrapper.
- **No structural equality** — `Equals`, `GetHashCode` and `ToString` of the collections themselves throw `NotSupportedException`.
- **AOT-compatible** — no reflection; all generics are constrained at compile time.

## Dependencies

- [`Pure.HashCodes.Abstractions`](https://github.com/kudima03/Pure.HashCodes.Abstractions) — `IDeterminedHash` interface
