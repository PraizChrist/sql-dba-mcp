# SQL DBA MCP Architecture

## Overview

SQL DBA MCP follows a layered Clean Architecture designed to separate responsibilities, reduce coupling, and improve maintainability.

Each project has a clearly defined purpose and communicates only through well-defined interfaces.

---

# Architecture Diagram

```
                +----------------------+
                |      AI Client       |
                | ChatGPT / Claude     |
                | VS Code / Copilot    |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |  SqlDbaMcp.Server    |
                |  Application Host    |
                +----------+-----------+
                           |
                           v
                +----------------------+
                | SqlDbaMcp.Application|
                | Business Services    |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |    SqlDbaMcp.Core    |
                | Interfaces & Rules   |
                +----------+-----------+
                           ^
                           |
                +----------+-----------+
                | SqlDbaMcp.Infrastructure |
                | SQL Server Access        |
                +----------+-----------+
                           |
                           v
                +----------------------+
                | Microsoft SQL Server |
                +----------------------+
```

---

# Project Responsibilities

## SqlDbaMcp.Server

Responsible for:

- Application startup
- Dependency Injection
- Configuration
- Hosting
- API/MCP endpoints
- Logging

The Server project contains no business logic.

---

## SqlDbaMcp.Application

Responsible for:

- Business services
- Feature orchestration
- Validation
- Application workflows

Application depends only on Core abstractions.

---

## SqlDbaMcp.Core

Responsible for:

- Interfaces
- Contracts
- Domain abstractions
- Business rules

Core has no dependency on Infrastructure.

---

## SqlDbaMcp.Infrastructure

Responsible for:

- SQL Server communication
- Dapper repositories
- Configuration
- External integrations

Infrastructure implements interfaces defined in Core.

---

## SqlDbaMcp.Shared

Responsible for:

- DTOs
- Shared models
- Result objects
- Common types

Shared contains objects used across multiple layers.

---

# Dependency Flow

Dependencies always flow in one direction.

```
Server
    ↓
Application
    ↓
Core

Infrastructure
      ↓
SQL Server

Infrastructure implements Core interfaces.
```

The Core project never references Infrastructure.

---

# Request Flow

The following sequence illustrates how a request moves through the application.

```
Program.cs

↓

Dependency Injection

↓

Application Service

↓

Repository Interface

↓

Repository Implementation

↓

SQL Server

↓

Repository

↓

Application Service

↓

Client
```

This separation keeps business logic independent of data access.

---

# Current Feature Implementation

The Server Information feature follows this pattern.

```
Program.cs

↓

IServerInformationService

↓

ServerInformationService

↓

IServerInformationRepository

↓

ServerInformationRepository

↓

SQL Server
```

Future features must follow the same structure.

---

# Feature Development Pattern

Every new feature should be implemented in the following order.

1. Shared Model
2. Core Interface
3. Infrastructure Repository
4. Application Service
5. Dependency Injection Registration
6. Testing
7. Documentation

Following this sequence ensures consistency across the codebase.

---

# Design Principles

SQL DBA MCP is built around the following principles.

- Separation of Concerns
- Dependency Inversion
- Single Responsibility
- Composition over Inheritance
- Interface-Based Design
- Asynchronous Programming
- Modular Development

---

# Technology Stack

- .NET 10
- ASP.NET Core
- Dapper
- Microsoft SQL Server
- Dependency Injection
- Clean Architecture
- Repository Pattern

---

# Future Architecture

As the project evolves, the following components will be added.

- MCP Tool Registry
- Authentication
- Authorization
- Telemetry
- Health Checks
- Unit Testing
- Integration Testing
- Docker Support
- CI/CD Pipeline

The layered architecture is intended to support these additions without requiring significant structural changes.