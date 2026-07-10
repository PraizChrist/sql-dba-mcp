# Feature Design: Database Inventory

## Status

Planned

---

## Objective

Provide a complete inventory of all databases hosted on a SQL Server instance.

This feature serves as the foundation for future monitoring capabilities, including backup validation, database growth analysis, health checks, and security auditing.

---

## Requirements

The feature should retrieve:

- Database Name
- Owner
- State
- Recovery Model
- Compatibility Level
- Database Size (MB)

Future versions will include:

- File Count
- Data File Size
- Log File Size
- Auto Growth
- Max Size
- Read Only Status
- Last Full Backup
- Last Log Backup
- TDE Status
- Always On Status

---

## Architecture

Program.cs

↓

IDatabaseInformationService

↓

DatabaseInformationService

↓

IDatabaseInformationRepository

↓

DatabaseInformationRepository

↓

SQL Server

---

## SQL Source

Primary Catalog Views

- sys.databases
- sys.master_files

---

## Expected Output

| Database | State | Recovery | Size MB |
|-----------|-------|----------|---------|
| master | ONLINE | SIMPLE | 8 |
| tempdb | ONLINE | SIMPLE | 128 |
| msdb | ONLINE | SIMPLE | 64 |
| model | ONLINE | FULL | 16 |
| Sales | ONLINE | FULL | 20480 |

---

## Future Enhancements

- Backup History
- File Inventory
- Database Encryption
- Database Permissions
- Database Users
- Extended Properties
- Database Health Score