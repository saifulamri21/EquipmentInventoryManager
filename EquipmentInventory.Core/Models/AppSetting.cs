namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Represents application settings
/// </summary>
public class AppSetting
{
    public int Id { get; set; }
    
    public required string Key { get; set; }
    
    public required string Value { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
}
