namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Represents an audit log entry for tracking important actions
/// </summary>
public class AuditLog
{
    public int Id { get; set; }
    
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    public AuditAction Action { get; set; }
    
    /// <summary>
    /// Type of entity affected (e.g., "Equipment", "BorrowTransaction")
    /// </summary>
    public required string EntityType { get; set; }
    
    /// <summary>
    /// ID of the affected entity
    /// </summary>
    public int? EntityId { get; set; }
    
    /// <summary>
    /// Human-readable description of the action
    /// </summary>
    public string? Description { get; set; }
}
