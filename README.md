# Equipment Inventory Manager

A Windows desktop application for managing equipment inventory locally without requiring an online account or server.

## Features

- Manage equipment with comprehensive tracking
- Borrow and return workflow
- Maintenance scheduling and reminders
- CSV import/export capabilities
- Local SQLite database
- Works completely offline
- No registration or cloud dependencies

## System Requirements

- Windows 10 or later
- .NET 8 Runtime

## Technology Stack

- **Language**: C#
- **Framework**: .NET 8
- **UI**: Windows Forms
- **Database**: SQLite with Entity Framework Core
- **CSV Processing**: CsvHelper

## Project Structure

```
EquipmentInventory.sln
├── EquipmentInventory.Core/       # Entity models and business logic
├── EquipmentInventory.Data/       # Entity Framework Core database layer
├── EquipmentInventory.App/        # Windows Forms UI
└── EquipmentInventory.Tests/      # Unit tests
```

## Getting Started

### Building from Source

1. Open `EquipmentInventory.sln` in Visual Studio 2022 or later
2. Restore NuGet packages
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

The application will automatically:
- Create required directories in `%LocalAppData%\Puloks\EquipmentInventoryManager\`
- Initialize the SQLite database
- Apply database migrations
- Seed default categories and locations

## Documentation

- [User Guide](docs/USER_GUIDE.md) - How to use the application
- [Changelog](CHANGELOG.md) - Version history and changes
- [Privacy Policy](PRIVACY.md) - Data handling and privacy
- [License](LICENSE.txt) - License information

## Support

[SUPPORT_CONTACT_TO_BE_ADDED_BEFORE_RELEASE]

## License

All Rights Reserved - Equipment Inventory Manager by Puloks

---

**Version**: 0.1.0  
**Developer**: Puloks  
**Copyright © 2026 Puloks**
