# Equipment Inventory Manager - User Guide

## Overview

Equipment Inventory Manager is a desktop application designed for small businesses, workshops, schools, laboratories, and offices to manage equipment locally without requiring an online account or server.

## Table of Contents

1. [Getting Started](#getting-started)
2. [Managing Equipment](#managing-equipment)
3. [Borrowing and Returning Equipment](#borrowing-and-returning-equipment)
4. [Maintenance Management](#maintenance-management)
5. [Import and Export](#import-and-export)
6. [Settings](#settings)
7. [Dashboard](#dashboard)

## Getting Started

### Installation

1. Download the Equipment Inventory Manager installer
2. Run the installer and follow the on-screen instructions
3. Launch the application from the Start menu

### First Launch

On first launch, the application will:
- Create a local database
- Initialize default categories and locations
- Prepare the interface

No internet connection is required - everything works offline.

## Managing Equipment

### Adding Equipment

1. Click **Add Equipment** (or press Ctrl+N)
2. Fill in the equipment details:
   - **Name** (required) - Equipment name
   - **Category** (required) - Equipment category
   - **Status** (required) - Current status
   - **Location** (required) - Where equipment is stored
   - **Asset Number** - Optional unique identifier
   - **Serial Number** - Optional unique identifier
   - **Brand** - Equipment manufacturer
   - **Model** - Equipment model number
   - **Assigned Person** - Current user
   - **Purchase Date** - When purchased
   - **Purchase Price** - Cost
   - **Supplier** - Who it was purchased from
   - **Warranty Expiry** - When warranty expires
   - **Maintenance Required** - If regular maintenance needed
   - **Maintenance Interval** - Months between maintenance
   - **Notes** - Additional information

3. Click **Save**

The system automatically generates an Equipment ID (e.g., EQ-000001).

### Editing Equipment

1. Click on equipment in the list
2. Click **Edit** to modify
3. Make changes
4. Click **Save**

### Equipment Status

Available statuses:
- **Available** - Ready to use
- **Borrowed** - Checked out by someone
- **In Use** - Being used on-site
- **Under Maintenance** - Being serviced
- **Lost** - Cannot be found
- **Damaged** - Not operational
- **Retired** - No longer in use

### Searching Equipment

Use the search box to find equipment by:
- Equipment name
- Equipment ID
- Asset number
- Serial number
- Brand
- Model
- Location
- Assigned person

Search is case-insensitive and matches partial text.

### Filtering Equipment

Filter equipment by:
- Status
- Category
- Location
- Archived status
- Maintenance status
- Warranty status

Filters work together with search for precise results.

### Archiving Equipment

Equipment with history cannot be permanently deleted. Instead:
1. Click the equipment
2. Click **Archive**
3. Confirm the action

Archived equipment is hidden from normal view but can be restored.

### Viewing Equipment Details

Click on any equipment to see:
- Complete equipment information
- Borrowing history
- Maintenance records
- Warranty information
- Notes and history

## Borrowing and Returning Equipment

### Borrowing Equipment

1. Select equipment from the list
2. Click **Borrow** button
3. Fill in borrowing details:
   - **Borrowed By** - Name of person borrowing
   - **Department** - Their department or company
   - **Purpose** - Why they need it
   - **Expected Return Date** - When it should come back
   - **Remarks** - Any additional notes
4. Click **Confirm**

The equipment status automatically changes to **Borrowed**.

### Returning Equipment

1. Click on borrowed equipment
2. Click **Return** button
3. Fill in return details:
   - **Actual Return Date** - When returned
   - **Return Condition** - How it was returned
   - **Return Remarks** - Any issues or notes
4. Click **Confirm**

The equipment status changes to **Available** (unless marked damaged or needing maintenance).

### Borrowing History

View complete borrowing history for any equipment:
1. Click on equipment
2. Go to **Borrowing History** tab
3. See all past transactions

## Maintenance Management

### Recording Maintenance

1. Go to **Maintenance** section
2. Click **Add Maintenance Record**
3. Select equipment
4. Fill in:
   - **Provider** - Who performed maintenance
   - **Date** - When maintenance occurred
   - **Cost** - Amount spent
   - **Description** - Work performed
   - **Result** - Outcome
   - **Next Maintenance Date** - When next service due
   - **Notes** - Additional information
5. Click **Save**

### Maintenance Reminders

The dashboard shows:
- **Overdue Maintenance** - Past due for service
- **Upcoming Maintenance** - Due within 30 days
- **Warranty Expiring** - Within 30 days

### Automatic Calculation

Next maintenance date is automatically calculated as:
```
Next Date = Last Maintenance Date + Maintenance Interval (months)
```

## Import and Export

### Exporting Equipment

1. Go to **Import/Export**
2. Click **Export to CSV**
3. Choose save location
4. File saves in CSV format

Equipment data includes all fields for analysis or backup.

### Importing Equipment

1. Go to **Import/Export**
2. Click **Import from CSV**
3. Select CSV file
4. Review preview and validate rows
5. Address any errors
6. Confirm import

Import validates:
- Required fields
- Duplicate asset numbers
- Duplicate serial numbers
- Data format

### CSV Format

CSV files should include columns for:
- EquipmentCode
- Name
- Category
- AssetNumber
- SerialNumber
- Brand
- Model
- Status
- Location
- AssignedPerson
- PurchaseDate
- PurchasePrice
- And more...

## Settings

### Application Settings

Access **Settings** to configure:

- **Company Name** - Your organization name
- **Database Location** - Where data is stored
- **Currency** - MYR, USD, SGD, EUR, GBP
- **Date Format** - How dates display
- **Theme** - Light, Dark, or System default
- **Maintenance Reminder Days** - When to alert about maintenance
- **Automatic Backup** - Enable/disable auto backups
- **Backup Folder** - Where backups are stored
- **Backup Frequency** - How often to backup (daily, weekly, monthly)

### Backup and Restore

**Create Backup:**
1. Go to Settings
2. Click **Create Backup Now**
3. Choose backup location
4. Backup is saved as: `EquipmentInventory_Backup_YYYY-MM-DD_HHMMSS.db`

**Restore from Backup:**
1. Go to Settings
2. Click **Restore from Backup**
3. Select backup file
4. Confirm restoration
5. Application restarts

## Dashboard

The dashboard provides at-a-glance information:

### Summary Cards
- **Total Equipment** - All items in system
- **Available** - Ready to use
- **Borrowed** - Currently checked out
- **Under Maintenance** - Being serviced
- **Overdue Returns** - Not returned on time
- **Overdue Maintenance** - Past due for service

### Alerts
- Equipment warranty expiring soon
- Maintenance overdue
- Equipment overdue for return

### Recent Activity
- Recent borrowing activity
- Upcoming maintenance

## Keyboard Shortcuts

- **Ctrl+N** - Add new equipment
- **Ctrl+F** - Focus search box
- **Ctrl+E** - Export
- **Ctrl+B** - Backup
- **F5** - Refresh view
- **Esc** - Close dialog or modal

## Tips and Best Practices

1. **Regular Backups** - Use automatic backup or create manual backups regularly
2. **Complete Information** - Fill in all available fields for better tracking
3. **Asset Numbers** - Use unique asset numbers for inventory tracking
4. **Categories** - Organize equipment into meaningful categories
5. **Notes** - Record important details in notes field
6. **Locations** - Keep location information current
7. **Export Regularly** - Export data for external analysis or record-keeping

## Troubleshooting

### Database Issues

If you encounter database errors:
1. Go to **About**
2. Click **Check Database**
3. Follow any recommendations

### File Permissions

Ensure the application has write access to:
- `%LocalAppData%\Puloks\EquipmentInventoryManager\`

### Data Recovery

If data is lost:
1. Close the application
2. Restore from backup (see Settings)
3. Restart application

---

**Version**: 0.1.0  
**Last Updated**: 2026-07-03  
**Developer**: Puloks  
**Copyright © 2026 Puloks**
