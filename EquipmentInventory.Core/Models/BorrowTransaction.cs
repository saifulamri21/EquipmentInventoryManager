namespace Puloks.EquipmentInventory.Core.Models;

/// <summary>
/// Represents a borrowing transaction
/// </summary>
public class BorrowTransaction
{
    public int Id { get; set; }
    
    public int EquipmentId { get; set; }
    
    /// <summary>
    /// Who borrowed the equipment
    /// </summary>
    public required string BorrowedBy { get; set; }
    
    /// <summary>
    /// Department or company
    /// </summary>
    public string? Department { get; set; }
    
    /// <summary>
    /// Purpose of borrowing
    /// </summary>
    public string? Purpose { get; set; }
    
    public DateTime BorrowDate { get; set; }
    
    public DateTime ExpectedReturnDate { get; set; }
    
    public string? BorrowRemarks { get; set; }
    
    /// <summary>
    /// Null if equipment is still borrowed
    /// </summary>
    public DateTime? ActualReturnDate { get; set; }
    
    /// <summary>
    /// Condition of equipment when returned
    /// </summary>
    public string? ReturnCondition { get; set; }
    
    public string? ReturnRemarks { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public virtual Equipment? Equipment { get; set; }
}
