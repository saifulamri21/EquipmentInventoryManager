using Puloks.EquipmentInventory.Core.Models;
using Xunit;

namespace Puloks.EquipmentInventory.Tests;

/// <summary>
/// Phase 1 basic unit tests - no database required
/// </summary>
public class EquipmentModelTests
{
    [Fact]
    public void Equipment_DefaultStatus_IsAvailable()
    {
        // Arrange & Act
        var equipment = new Equipment
        {
            Name = "Laptop",
            EquipmentCode = "EQ-000001",
            CategoryId = 1,
            LocationId = 1
        };

        // Assert
        Assert.Equal(EquipmentStatus.Available, equipment.Status);
    }

    [Fact]
    public void Equipment_IsArchived_DefaultIsFalse()
    {
        // Arrange & Act
        var equipment = new Equipment
        {
            Name = "Monitor",
            EquipmentCode = "EQ-000002",
            CategoryId = 1,
            LocationId = 1
        };

        // Assert
        Assert.False(equipment.IsArchived);
    }

    [Fact]
    public void Equipment_CreatedDate_IsSet()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow;

        // Act
        var equipment = new Equipment
        {
            Name = "Printer",
            EquipmentCode = "EQ-000003",
            CategoryId = 1,
            LocationId = 1
        };

        var afterCreation = DateTime.UtcNow;

        // Assert
        Assert.True(equipment.CreatedDate >= beforeCreation);
        Assert.True(equipment.CreatedDate <= afterCreation);
    }

    [Fact]
    public void Category_DefaultIsDefault_IsFalse()
    {
        // Arrange & Act
        var category = new Category { Name = "Computer" };

        // Assert
        Assert.False(category.IsDefault);
    }

    [Fact]
    public void Location_DefaultIsDefault_IsFalse()
    {
        // Arrange & Act
        var location = new Location { Name = "Main Office" };

        // Assert
        Assert.False(location.IsDefault);
    }
}

public class BorrowTransactionTests
{
    [Fact]
    public void BorrowTransaction_ActualReturnDate_IsNullForNewTransaction()
    {
        // Arrange & Act
        var transaction = new BorrowTransaction
        {
            BorrowedBy = "John Doe",
            EquipmentId = 1,
            BorrowDate = DateTime.UtcNow,
            ExpectedReturnDate = DateTime.UtcNow.AddDays(7)
        };

        // Assert
        Assert.Null(transaction.ActualReturnDate);
    }

    [Fact]
    public void BorrowTransaction_CreatedDate_IsSet()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow;

        // Act
        var transaction = new BorrowTransaction
        {
            BorrowedBy = "Jane Smith",
            EquipmentId = 2,
            BorrowDate = DateTime.UtcNow,
            ExpectedReturnDate = DateTime.UtcNow.AddDays(5)
        };

        var afterCreation = DateTime.UtcNow;

        // Assert
        Assert.True(transaction.CreatedDate >= beforeCreation);
        Assert.True(transaction.CreatedDate <= afterCreation);
    }
}

public class MaintenanceRecordTests
{
    [Fact]
    public void MaintenanceRecord_CreatedDate_IsSet()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow;

        // Act
        var record = new MaintenanceRecord
        {
            EquipmentId = 1,
            MaintenanceDate = DateTime.UtcNow,
            Description = "Routine maintenance"
        };

        var afterCreation = DateTime.UtcNow;

        // Assert
        Assert.True(record.CreatedDate >= beforeCreation);
        Assert.True(record.CreatedDate <= afterCreation);
    }

    [Fact]
    public void MaintenanceRecord_NextMaintenanceDate_CanBeNull()
    {
        // Arrange & Act
        var record = new MaintenanceRecord
        {
            EquipmentId = 1,
            MaintenanceDate = DateTime.UtcNow,
            Description = "One-time repair"
        };

        // Assert
        Assert.Null(record.NextMaintenanceDate);
    }
}

public class EquipmentStatusTests
{
    [Fact]
    public void EquipmentStatus_HasRequiredStatuses()
    {
        // Assert
        Assert.True(Enum.IsDefined(typeof(EquipmentStatus), EquipmentStatus.Available));
        Assert.True(Enum.IsDefined(typeof(EquipmentStatus), EquipmentStatus.Borrowed));
        Assert.True(Enum.IsDefined(typeof(EquipmentStatus), EquipmentStatus.InUse));
        Assert.True(Enum.IsDefined(typeof(EquipmentStatus), EquipmentStatus.UnderMaintenance));
        Assert.True(Enum.IsDefined(typeof(EquipmentStatus), EquipmentStatus.Lost));
        Assert.True(Enum.IsDefined(typeof(EquipmentStatus), EquipmentStatus.Damaged));
        Assert.True(Enum.IsDefined(typeof(EquipmentStatus), EquipmentStatus.Retired));
    }
}

public class AuditActionTests
{
    [Fact]
    public void AuditAction_HasRequiredActions()
    {
        // Assert
        Assert.True(Enum.IsDefined(typeof(AuditAction), AuditAction.EquipmentCreated));
        Assert.True(Enum.IsDefined(typeof(AuditAction), AuditAction.EquipmentUpdated));
        Assert.True(Enum.IsDefined(typeof(AuditAction), AuditAction.EquipmentArchived));
        Assert.True(Enum.IsDefined(typeof(AuditAction), AuditAction.EquipmentBorrowed));
        Assert.True(Enum.IsDefined(typeof(AuditAction), AuditAction.EquipmentReturned));
    }
}
