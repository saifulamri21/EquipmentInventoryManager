namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Represents a piece of equipment being managed
/// </summary>
public class Equipment
{
    public int Id { get; set; }
    
    /// <summary>
    /// Auto-generated equipment code (e.g., EQ-000001)
    /// </summary>
    public required string EquipmentCode { get; set; }
    
    public required string Name { get; set; }
    
    public int CategoryId { get; set; }
    
    /// <summary>
    /// Asset number - optional but must be unique when supplied
    /// </summary>
    public string? AssetNumber { get; set; }
    
    /// <summary>
    /// Serial number - optional but must be unique when supplied
    /// </summary>
    public string? SerialNumber { get; set; }
    
    public string? Brand { get; set; }
    
    public string? Model { get; set; }
    
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;
    
    public int LocationId { get; set; }
    
    /// <summary>
    /// Person or department assigned to this equipment
    /// </summary>
    public string? AssignedPerson { get; set; }
    
    public DateTime? PurchaseDate { get; set; }
    
    public decimal? PurchasePrice { get; set; }
    
    public string? Supplier { get; set; }
    
    public DateTime? WarrantyExpiryDate { get; set; }
    
    /// <summary>
    /// Indicates if maintenance is required
    /// </summary>
    public bool MaintenanceRequired { get; set; }
    
    /// <summary>
    /// Maintenance interval in months
    /// </summary>
    public int? MaintenanceIntervalMonths { get; set; }
    
    /// <summary>
    /// Last date maintenance was performed
    /// </summary>
    public DateTime? LastMaintenanceDate { get; set; }
    
    /// <summary>
    /// Auto-calculated next maintenance date
    /// </summary>
    public DateTime? NextMaintenanceDate { get; set; }
    
    public string? Notes { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Soft delete flag - equipment with history should not be permanently deleted
    /// </summary>
    public bool IsArchived { get; set; }
    
    // Navigation
    public virtual Category? Category { get; set; }
    
    public virtual Location? Location { get; set; }
    
    public virtual ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
    
    public virtual ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}
