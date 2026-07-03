namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Represents a physical location where equipment can be stored
/// </summary>
public class Location
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public string? Description { get; set; }
    
    public bool IsDefault { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
