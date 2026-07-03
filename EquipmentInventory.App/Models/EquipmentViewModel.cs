namespace Puloks.EquipmentInventory.App.Models;

/// <summary>
/// View model for equipment data
/// </summary>
public class EquipmentViewModel
{
    public int Id { get; set; }
    public string? EquipmentCode { get; set; }
    public string? Name { get; set; }
    public string? Category { get; set; }
    public string? Location { get; set; }
    public string? Status { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? AssignedPerson { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public bool IsArchived { get; set; }
}

/// <summary>
/// View model for dashboard statistics
/// </summary>
public class DashboardViewModel
{
    public int TotalEquipment { get; set; }
    public int AvailableEquipment { get; set; }
    public int BorrowedEquipment { get; set; }
    public int UnderMaintenanceEquipment { get; set; }
    public int OverdueReturns { get; set; }
    public int OverdueMaintenanceCount { get; set; }
}
