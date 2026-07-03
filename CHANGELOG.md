# Changelog

All notable changes to Equipment Inventory Manager will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-07-03

### Added
- Initial application structure
- Entity models for equipment, categories, locations, borrow transactions, and maintenance records
- SQLite database with Entity Framework Core
- Database initialization and migrations
- Default categories and locations
- Equipment code generation (EQ-000001 format)
- Application data storage in LocalAppData folder
- Audit logging infrastructure
- Settings and configuration system
- Basic Windows Forms main application window

### Infrastructure
- Solution with 4 projects: Core, Data, App, Tests
- .NET 8 target framework
- Nullable reference types enabled
- Database schema with proper indexes
- Soft deletion support for archived equipment

---

**Note**: This is version 0.1.0 and represents early development. Features are being added in phases.
