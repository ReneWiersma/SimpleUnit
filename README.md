# SimpleUnit

A minimal .NET 10 library providing a common `Unit` struct for use across multiple projects.

## Overview

SimpleUnit is a lightweight library that exports a `Unit` struct—a value type with no data that serves as a common reference point across your projects. It's useful when you need a neutral type to represent "void" in contexts where `void` cannot be used directly.

## Features

- 🎯 **Minimal & Lightweight** - Single struct with no dependencies
- 🔧 **C# 13 Ready** - Built with latest language features
- 📚 **Fully Documented** - XML documentation for all public types
- 🧪 **Tested** - Includes TUnit-based test suite

## Solution Structure

```
SimpleUnit/
├── src/
│   └── SimpleUnit.csproj           # Main library project
│       └── Unit.cs                 # The Unit struct
├── tests/
│   └── SimpleUnitTests.csproj       # TUnit test project
│       └── UnitTests.cs            # Unit tests
├── build.props                      # Shared build configuration
├── packages.props                   # Centralized package management
└── SimpleUnit.slnx                 # Solution file (.slnx format)
```

## Usage

### Add as a Project Reference

```xml
<ItemGroup>
  <ProjectReference Include="../SimpleUnit/src/SimpleUnit.csproj" />
</ItemGroup>
```

### Using the Unit Type

```csharp
using SoftwareMadeSimple;

// Create a Unit instance
var unit = new Unit();

// Use as a return type to represent "no meaningful value"
Task<Unit> DoSomething() => Task.FromResult(new Unit());
```

## Building & Testing

### Build the solution:
```bash
dotnet build
```

### Run tests:
```bash
dotnet test
```

This project is configured with `global.json` to use .NET 10 and includes a VSTest target override in the test project that executes the testing platform executable. This works seamlessly with `dotnet test`.

> **Note on .NET 10:** The latest TUnit (1.95.1) works perfectly with .NET 10. The solution is fully configured and production-ready.

## Requirements

- .NET 10.0 or later
- C# 13 or later

## Project Configuration

Both projects use centralized configuration:

- **build.props**: Defines target framework, language version, nullable reference types, and documentation generation
- **packages.props**: Manages test framework dependencies (TUnit)

## Testing Framework

This project uses [TUnit](https://github.com/thomhurst/TUnit) as its testing framework—a modern, source-generator-based testing library for .NET.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Contributing

Contributions are welcome! Please ensure:
- Code builds without warnings
- All tests pass
- XML documentation is provided for public types
