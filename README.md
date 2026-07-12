# SQL DBA MCP

> A modern, AI-ready SQL Server Database Administration server built on the **Model Context Protocol (MCP)**.

![.NET](https://img.shields.io/badge/.NET-10-blue)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019%2B-red)
![Architecture](https://img.shields.io/badge/Architecture-Clean-success)
![Status](https://img.shields.io/badge/Status-Active%20Development-orange)

---

## Overview

SQL DBA MCP is an open-source SQL Server administration server designed to expose database administration capabilities through the **Model Context Protocol (MCP)**.

The goal of the project is to provide database administrators, developers, DevOps engineers, and AI assistants with a secure, extensible, and modern interface for inspecting, monitoring, diagnosing, and managing Microsoft SQL Server environments.

Rather than being a collection of SQL scripts, SQL DBA MCP is engineered as a modular application built using **Clean Architecture**, **Dependency Injection**, and the **Repository Pattern**, making it easy to extend with new administrative capabilities.

---

## Vision

SQL DBA MCP aims to become the standard open-source SQL Server administration server for AI-powered development tools.

In the future, AI assistants such as ChatGPT, Claude Desktop, GitHub Copilot, and Visual Studio Code will be able to securely query SQL Server health information through MCP without requiring direct knowledge of SQL Server internals.

---

## Why this project?

Traditional SQL administration tools require administrators to:

- Memorize hundreds of DMV queries
- Write custom monitoring scripts
- Switch between multiple administration tools
- Manually interpret SQL Server diagnostic information

SQL DBA MCP provides a structured API that exposes these capabilities through reusable tools that can be consumed by both humans and AI systems.

---

# Current Features

| Feature | Status |
|----------|--------|
| SQL Server Connection | ✅ Complete |
| Clean Architecture | ✅ Complete |
| Dependency Injection | ✅ Complete |
| Repository Pattern | ✅ Complete |
| Application Service Layer | ✅ Complete |
| Server Information | ✅ Complete |
| Database Inventory | ✅ Complete |
| Active Sessions| ✅ Complete |
| Blocking Monitor | ✅ Complete |
| Wait Statistics | ✅ Complete |
| Backup Monitoring | ✅ Complete |
| SQL Agent Monitoring | 📅 Planned |
| Security Audit | 📅 Planned |
| MCP Tool Integration | 📅 Planned |

---

# Architecture

```
              AI Client
      (ChatGPT / Claude / VS Code)

                    │
                    ▼

             SQL DBA MCP Server

                    │

     ┌──────────────┼──────────────┐
     │              │              │
     ▼              ▼              ▼

 Application     Infrastructure    Core

                    │
                    ▼

              Microsoft SQL Server
```

The project follows a layered architecture that separates business logic from infrastructure, making the application easier to maintain, test, and extend.

---

# Solution Structure

```
SqlDbaMcp.slnx

src/
│
├── SqlDbaMcp.Server
│   Application Host
│
├── SqlDbaMcp.Application
│   Business Services
│
├── SqlDbaMcp.Core
│   Interfaces and Contracts
│
├── SqlDbaMcp.Infrastructure
│   SQL Server Access
│
├── SqlDbaMcp.Shared
│   Shared Models
│
└── SqlDbaMcp.Features
    Feature Modules
```

---

# Technology Stack

- .NET 10
- ASP.NET Core
- Microsoft SQL Server
- Dapper
- Dependency Injection
- Clean Architecture
- Repository Pattern
- Model Context Protocol (Planned)

---

# Getting Started

## Clone the repository

```bash
git clone https://github.com/PraizChrist/sql-dba-mcp.git

cd sql-dba-mcp
```

## Restore packages

```bash
dotnet restore
```

## Build

```bash
dotnet build
```

## Run

```bash
dotnet run --project src/SqlDbaMcp.Server
```

---

# Configuration

Update the SQL Server connection string inside:

```
src/SqlDbaMcp.Server/appsettings.json
```

Example:

```json
{
  "SqlServer": {
    "ConnectionString": "Server=YOURSERVER;Database=master;Trusted_Connection=True;TrustServerCertificate=True;",
    "CommandTimeoutSeconds": 30
  }
}
```

---

# Example Output

```
========== SQL Server Information ==========

Server Name      : RIS-DEX-033\MSSQLSERVER2022
Machine Name     : RIS-DEX-033
Instance Name    : MSSQLSERVER2022
Edition          : Developer Edition (64-bit)
Product Version  : 16.0.1180.1
Product Level    : RTM
Engine Edition   : 3
Clustered        : False

============================================
```

---

# Documentation

Additional documentation is available in the `/docs` folder.

- Architecture
- Architecture Decision Records (ADR)
- Developer Handbook
- Sprint Notes
- Release Notes

---

# Roadmap

The current development roadmap is available in:

```
ROADMAP.md
```

---

# Contributing

Contributions are welcome.

Please read:

```
CONTRIBUTING.md
```

before submitting issues or pull requests.

---

# License

This project is licensed under the MIT License.

See:

```
LICENSE
```

---

# Project Status

SQL DBA MCP is currently under active development.

The project is progressing through incremental feature releases with a focus on quality, maintainability, and comprehensive documentation.

Current Milestone:

**v0.2.0 – Application Layer & Server Information**


## MCP Tools

The server currently exposes the following AI tools:

- GetServerInformation
- GetDatabases

These tools can be consumed by any MCP-compatible client such as:

- MCP Inspector
- VS Code
- GitHub Copilot
- Claude Desktop
