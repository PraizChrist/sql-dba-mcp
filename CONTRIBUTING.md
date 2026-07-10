# Contributing to SQL DBA MCP

First off, thank you for considering contributing to SQL DBA MCP!

This project aims to provide a modern, AI-ready SQL Server administration platform built on the Model Context Protocol (MCP). Contributions of all sizes are welcome, whether it's fixing a bug, improving documentation, or implementing a new feature.

---

# Development Philosophy

SQL DBA MCP prioritizes:

- Clean Architecture
- Maintainability
- Readability
- Performance
- Security
- Comprehensive Documentation

Every contribution should improve the project without compromising these principles.

---

# Getting Started

1. Fork the repository.
2. Clone your fork.
3. Create a feature branch.
4. Make your changes.
5. Build the solution.
6. Update documentation.
7. Commit your changes.
8. Submit a Pull Request.

---

# Branch Naming

Use descriptive branch names.

Examples:

feature/database-inventory

feature/active-sessions

feature/sql-agent

bugfix/connection-timeout

bugfix/service-registration

docs/readme-update

---

# Commit Messages

Use clear commit messages.

Examples:

feat: add database inventory service

feat: implement backup history repository

fix: resolve dependency injection issue

docs: update README

refactor: simplify connection factory

---

# Coding Standards

- Follow Clean Architecture principles.
- Keep business logic out of Infrastructure.
- Prefer Dependency Injection.
- Use asynchronous programming where appropriate.
- Write readable code before clever code.
- Keep methods focused on a single responsibility.

---

# Project Structure

```

Server
↓
Application
↓
Core
↓
Infrastructure
↓
SQL Server

```

Dependencies should always flow downward.

---

# Documentation

Every feature should include documentation updates.

This may include:

- README
- Roadmap
- Changelog
- Sprint Notes
- Developer Handbook
- Architecture Decision Records (when applicable)

---

# Pull Request Checklist

Before opening a Pull Request, ensure that:

- Solution builds successfully.
- New functionality has been tested.
- Documentation has been updated.
- No unnecessary files are committed.
- Code follows project conventions.

---

# Reporting Issues

When reporting a bug, include:

- SQL Server version
- .NET version
- Operating system
- Steps to reproduce
- Expected behavior
- Actual behavior
- Error messages

---

# Questions

If you're unsure how to implement something, open a discussion or issue before beginning significant work.

---

Thank you for helping improve SQL DBA MCP!