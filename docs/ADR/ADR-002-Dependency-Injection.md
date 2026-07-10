# ADR-002: Adopt Dependency Injection for Service Composition

- **Status:** Accepted
- **Date:** 2026-07-10
- **Decision Makers:** Project Maintainers

---

# Context

SQL DBA MCP is designed as a modular application with multiple layers, including Server, Application, Core, Infrastructure, and Shared.

As the project grows, services and repositories will increase significantly. Directly instantiating dependencies with the `new` keyword would tightly couple components, making the application difficult to test, maintain, and extend.

A mechanism was needed to manage object creation and dependency resolution consistently across the application.

---

# Decision

The project adopts Microsoft's built-in Dependency Injection (DI) container.

All application services, repositories, and infrastructure components will be registered through extension methods and resolved by the DI container at runtime.

Constructor Injection is the standard approach for all dependencies.

---

# Design Principles

The following principles guide Dependency Injection throughout the project.

## Depend on Abstractions

Application services depend on interfaces rather than concrete implementations.

Example:

```
IServerInformationRepository
        ▲
        │
ServerInformationRepository
```

This allows implementations to change without affecting consuming code.

---

## Constructor Injection

Dependencies are supplied through constructors.

Example:

```csharp
public class ServerInformationService
{
    private readonly IServerInformationRepository _repository;

    public ServerInformationService(
        IServerInformationRepository repository)
    {
        _repository = repository;
    }
}
```

Constructor injection makes dependencies explicit and simplifies unit testing.

---

## Composition Root

The application composition root is located in the Server project.

`Program.cs` is responsible for:

- Building the application
- Loading configuration
- Registering services
- Starting the application

No other project should manually construct application services.

---

## Registration by Layer

Each project is responsible for registering its own services.

Example:

```
Server
    │
    ├── AddApplication()
    └── AddInfrastructure()
```

This keeps `Program.cs` clean and allows each layer to evolve independently.

---

# Current Registrations

The project currently registers:

## Infrastructure

- SqlConnectionFactory
- IDbConnectionFactory
- IServerInformationRepository

## Application

- IServerInformationService

Future features will follow the same registration pattern.

---

# Benefits

Dependency Injection provides:

- Loose coupling
- Better testability
- Easier maintenance
- Improved readability
- Centralized service configuration
- Easier feature expansion

---

# Consequences

## Positive

- Services are easy to replace.
- Mock implementations can be injected during testing.
- New repositories require minimal changes.
- The architecture remains modular.

## Negative

- Initial setup requires additional configuration.
- Developers must understand service lifetimes.
- Misconfigured registrations can cause runtime errors.

These trade-offs are acceptable given the long-term maintainability benefits.

---

# Alternatives Considered

## Manual Object Creation

Rejected.

Creating dependencies directly with the `new` keyword tightly couples classes and makes testing more difficult.

---

## Third-Party DI Containers

Examples include:

- Autofac
- Ninject
- StructureMap

Rejected.

Microsoft's built-in Dependency Injection container provides all required functionality while reducing external dependencies.

---

# Decision Outcome

Accepted.

Dependency Injection will remain the standard mechanism for object creation throughout SQL DBA MCP.

All future services, repositories, and infrastructure components must be registered through their respective Dependency Injection extension methods.