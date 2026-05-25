# ZeroTrustPanic

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download)  
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

ZeroTrustPanic is a modern **C# library** and lightweight **CLI** that supplies essential zero‑trust security primitives for .NET applications. It provides:

- **Ed25519 key pair generation** (`NodeIdentity`).
- **Secure three‑pass file shredding** (`Shredder`).
- **Configurable panic settings** (`PanicConfig`).
- **Network discovery daemon** (future‑proof placeholder for UDP multicast peer discovery).
- **Native AOT**‑ready compilation.

The library can be consumed as a NuGet package or referenced directly in any .NET 8+ project, while the CLI enables quick operations such as identity initialization and secure data deletion.

---

## Table of Contents

- [Features](#features)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Build & Test](#build--test)
- [CLI Usage](#cli-usage)
- [Library API](#library-api)
- [Architecture Diagram](#architecture-diagram)
- [Contributing](#contributing)
- [License](#license)

---

## Features

- **Ed25519 key generation** with exportable private key for easy serialization.
- **Secure file deletion** implementing DoD‑5220.22‑M three‑pass algorithm.
- **JSON‑based configuration** (`panic_config.json`).
- **Network discovery daemon** (UDP multicast, secure P2P sockets – currently a placeholder).
- **Command‑line interface** with commands `init`, `shred`, and `help`.
- **Native AOT** support for minimal runtime footprints.

---

## Project Structure

```
ZeroTrustPanic/                 # CLI project (executable)
│   Program.cs                # CLI entry point
│   ZeroTrustPanic.Cli.csproj
│
ZeroTrustPanicLib/            # Core library
│   NodeIdentity.cs           # Ed25519 key handling
│   Shredder.cs               # Secure delete implementation
│   PanicConfig.cs            # JSON based config
│   ZeroTrustPanicEngine.cs   # Public API used by the CLI
│   ZeroTrustPanicLib.csproj
│
ZeroTrustPanic.Tests/         # Unit tests (xUnit)
│   NodeIdentityTests.cs
│   ShredderTests.cs
│   ZeroTrustPanic.Tests.csproj
│
ZeroTrustPanic.sln            # Solution file containing both projects
README.md                     # This document
.gitignore                    # Ignored artefacts (bin, obj, plans/)
```

---

## Prerequisites

- **.NET SDK 8.0** or later – download from https://dotnet.microsoft.com/download
- **PowerShell** (Windows) or any terminal capable of running `dotnet` commands.

---

## Installation

### As a NuGet package (recommended)
```bash
# Add the package to your project
 dotnet add package ZeroTrustPanicLib
```
> *The package is published under the name `ZeroTrustPanicLib` when you release it to NuGet.*

### From source
```bash
git clone <repository-url>
cd z3r0-trust
dotnet restore
```
The solution will build the library (`ZeroTrustPanicLib.dll`) and the CLI executable (`ZeroTrustPanic.Cli.dll`).

---

## Build & Test

```bash
# Restore, build, and run tests
 dotnet build
 dotnet test
```
All projects target **net8.0** and the test suite uses **xUnit**.

---

## CLI Usage

The CLI lives in `src/ZeroTrustPanic.Cli`. After a successful build you can invoke it directly:

```bash
# Initialise a new identity (creates Ed25519 keys under the specified folder)
ZeroTrustPanic.Cli init <keys-directory>

# Securely delete a file or a whole directory
ZeroTrustPanic.Cli shred <path>

# Show help information
ZeroTrustPanic.Cli help
```
All output messages from the CLI are concise and intended for automation scripts.

---

## Library API

Add a reference to `ZeroTrustPanicLib` in your project and use the static `ZeroTrustPanicEngine` class:

```csharp
using ZeroTrustPanic;

// Generate a new identity and store the keys
ZeroTrustPanicEngine.Init(@"C:\keys");

// Securely delete a file or directory
ZeroTrustPanicEngine.Shred(@"C:\temp\secret.txt");

// Start the (future) network discovery daemon
var daemon = ZeroTrustPanicEngine.StartNetwork(new NodeIdentity());
// When finished
daemon.Dispose();
```
The library is deliberately minimal – it focuses on cryptographic primitives and secure file handling, leaving higher‑level application logic to the consumer.

---

## Architecture Diagram

```mermaid
flowchart TD
    CLI[CLI (ZeroTrustPanic.Cli)] -->|calls| Engine[ZeroTrustPanicEngine]
    Engine --> Node[NodeIdentity]
    Engine --> Shred[Shredder]
    Engine --> Daemon[NetworkDaemon]
    Engine --> Config[PanicConfig]
    style CLI fill:#E0F7FA,stroke:#006064,stroke-width:2px
    style Engine fill:#FFF3E0,stroke:#E65100,stroke-width:2px
    style Node fill:#E8F5E9,stroke:#1B5E20,stroke-width:2px
    style Shred fill:#F3E5F5,stroke:#4A148C,stroke-width:2px
    style Daemon fill:#FFEBEE,stroke:#B71C1C,stroke-width:2px
    style Config fill:#E3F2FD,stroke:#0D47A1,stroke-width:2px
```

---

## Contributing

1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/your-feature`).
3. Ensure the solution builds and all tests pass (`dotnet test`).
4. Open a Pull Request with a clear description of changes.
5. Follow the existing coding style and keep documentation up‑to‑date.

---

## License

This project is licensed under the **MIT License** – see the `LICENSE` file for details.
