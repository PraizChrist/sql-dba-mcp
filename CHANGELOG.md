# Changelog

All notable changes to this project will be documented in this file.

The format is based on **Keep a Changelog** and follows **Semantic Versioning**.

---

## [Unreleased]

### Planned

- Database Inventory
- Database Size Reporting
- Active Sessions
- Blocking Monitor
- Wait Statistics
- Backup Monitoring
- SQL Agent Monitoring

---

## [0.2.0] - 2026-07

### Added

- Application layer
- Dependency Injection configuration
- Repository Pattern
- SQL Connection Factory
- Server Information feature
- Shared models
- Layered architecture

### Changed

- Program.cs now communicates through the Application layer.
- Improved dependency registration.
- Refactored solution structure.

### Fixed

- Dependency Injection issues
- Project reference issues
- SQL connection registration
- Repository return type consistency

---

## [0.1.0] - 2026-07

### Added

- Initial solution structure
- Multi-project architecture
- Core interfaces
- Infrastructure project
- Shared project
- SQL Server connectivity



## v0.3.0

### Added

- Integrated official Model Context Protocol (MCP) SDK.
- Exposed `GetServerInformation` as an MCP Tool.
- Exposed `GetDatabases` as an MCP Tool.
- Verified interoperability using the official MCP Inspector.