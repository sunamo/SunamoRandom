# SunamoRandom

## Short description

Lehká knihovna pro generování náhodných hodnot: celých čísel, desetinných čísel, bajtů, řetězců, logických hodnot, DateTime i hodnot enumu. Obsahuje Runner a testy.


A lightweight .NET library for generating random values of various types including integers, floats, bytes, strings, booleans, DateTimes, and enum values.

## Overview

SunamoRandom is part of the Sunamo package ecosystem, providing modular, platform-independent utilities for .NET development.

## Main Components

### Key Classes

- **RandomHelper** - Core static class with methods for generating random primitives, strings, and collection elements
- **RandomHelperList** - Generates lists of random numbers with specified digit lengths
- **RandomStringHelper** - Generates random strings with configurable alphanumeric and special character composition

### Key Methods

- `RandomInt()`, `RandomInt2()` - Random integers with various bound options
- `RandomFloat()` - Random floats with configurable precision
- `RandomByte()`, `RandomBytes()` - Random bytes and byte arrays
- `RandomString()`, `RandomStringWithoutSpecial()` - Random strings with character type control
- `RandomBool()` - Random boolean values
- `RandomDateTime()` - Random DateTime values
- `RandomEnum<T>()` - Random enum values
- `RandomElementOfCollectionT<T>()` - Random element from a typed collection
- `RandomColorPart()` - Random color component bytes

## Installation

```bash
dotnet add package SunamoRandom
```

## Target Frameworks

`net10.0`, `net9.0`, `net8.0`

## Dependencies

- **Microsoft.Extensions.Logging.Abstractions**

## License

MIT

<!-- sunamo:test-coverage:start -->
## Test coverage

| Metric | Value |
|---|---|
| Method | static |
| Test projects | 1 |
| Public types referenced by tests | 1/3 (33.3 %) |
| Public methods referenced by tests | 1/18 (5.6 %) |
| Line coverage | n/a |
| Branch coverage | n/a |
| Generated (UTC) | 2026-11-22 21:24 |

<!-- sunamo:test-coverage:data {"package":"SunamoRandom","container":"pinp","testProjects":1,"publicTypes":3,"typesReferencedByTests":1,"publicMethods":18,"methodsReferencedByTests":1,"lineRate":null,"branchRate":null,"method":"static","generatedUtc":"2026-11-22 21:24"} -->
<!-- sunamo:test-coverage:end -->
