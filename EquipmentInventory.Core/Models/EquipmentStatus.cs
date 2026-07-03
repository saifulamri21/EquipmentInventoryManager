namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Enum representing possible equipment statuses
/// </summary>
public enum EquipmentStatus
{
    Available,
    Borrowed,
    InUse,
    UnderMaintenance,
    Lost,
    Damaged,
    Retired
}
