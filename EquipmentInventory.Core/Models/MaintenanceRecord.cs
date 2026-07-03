namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Represents a maintenance record for equipment
/// </summary>
public class MaintenanceRecord
{
    public int Id { get; set; }
    
    public int EquipmentId { get; set; }
    
    /// <summary>
    /// Organization or person performing maintenance
    /// </summary>
    public string? MaintenanceProvider { get; set; }
    
    public decimal? MaintenanceCost { get; set; }
    
    public DateTime MaintenanceDate { get; set; }
    
    /// <summary>
    /// Description of work performed
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Result or outcome of maintenance
    /// </summary>
    public string? Result { get; set; }
    
    /// <summary>
    /// Next scheduled maintenance date
    /// </summary>
    public DateTime? NextMaintenanceDate { get; set; }
    
    public string? Notes { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public virtual Equipment? Equipment { get; set; }
}
