namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Enum for audit log actions
/// </summary>
public enum AuditAction
{
    EquipmentCreated,
    EquipmentUpdated,
    EquipmentArchived,
    EquipmentRestored,
    EquipmentBorrowed,
    EquipmentReturned,
    MaintenanceRecorded,
    ImportCompleted,
    BackupCreated,
    DatabaseRestored
}
