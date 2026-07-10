# ADR-001: Adopt a Layered Clean Architecture

- **Status:** Accepted
- **Date:** 2026-07-10
- **Decision Makers:** Project Maintainers

---

# Context

SQL DBA MCP is intended to become a production-quality SQL Server administration platform built on the Model Context Protocol (MCP).

As the project grows, it will include numerous administrative capabilities such as:

- Server Information
- Database Inventory
- Performance Monitoring
- Backup Monitoring
- Security Auditing
- SQL Agent Management
- High Availability
- MCP Tool Integration

Without a clear architecture, the codebase would quickly become difficult to maintain, test, and extend.

---

# Decision

The project adopts a layered Clean Architecture consisting of the following projects:

```
SqlDbaMcp.Server
        │
        ▼
SqlDbaMcp.Application
        │
        ▼
SqlDbaMcp.Core
        ▲
        │
SqlDbaMcp.Infrastructure
        │
        ▼
Microsoft SQL Server
```

Each layer has a clearly defined responsibility.

---

# Layer Responsibilities

## Server

Responsible for:

- Application startup
- Dependency Injection
- Configuration
- Hosting
- MCP endpoint registration
- API endpoints

The Server project should contain **no business logic**.

---

## Application

Responsible for:

- Business services
- Use cases
- Workflow orchestration
- Validation
- Coordination between repositories

Application services communicate with Core interfaces.

---

## Core

Responsible for:

- Interfaces
- Contracts
- Domain abstractions
- Business rules

Core should not depend on any other project.

---

## Infrastructure

Responsible for:

- SQL Server access
- Dapper repositories
- Configuration
- External integrations

Infrastructure implements interfaces defined in Core.

---

## Shared

Responsible for:

- Shared models
- DTOs
- Result objects
- Common utilities

Shared contains data structures used across multiple layers.

---

# Benefits

This architecture provides:

- Separation of concerns
- Testability
- Maintainability
- Dependency inversion
- Easier feature development
- Easier refactoring
- Improved readability

---

# Consequences

### Positive

- Easier to add new features
- Better unit testing
- Clear project boundaries
- Reduced coupling
- Better code organization

### Negative

- More projects to manage
- Slightly more boilerplate
- Additional Dependency Injection configuration

The maintainability benefits outweigh these costs.

---

# Alternatives Considered

## Single Project

Rejected because it would become difficult to maintain as additional DBA features are introduced.

---

## Traditional N-Tier Architecture

Rejected because business logic and infrastructure tend to become tightly coupled over time.

---

## Entity Framework Core

Deferred.

The project currently uses Dapper due to its lightweight nature and excellent performance for SQL Server administrative queries.

---

# Decision Outcome

Accepted.

The project will continue to follow this layered architecture for all future development.

Every new feature should follow the dependency flow established by this decision.