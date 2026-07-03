using Microsoft.EntityFrameworkCore;
using Puloks.EquipmentInventory.Core.Models;

namespace Puloks.EquipmentInventory.Data.Utilities;

/// <summary>
/// Generates equipment codes in the format EQ-000001
/// </summary>
public class EquipmentCodeGenerator
{
    private readonly InventoryDbContext _context;
    private const string Prefix = "EQ-";

    public EquipmentCodeGenerator(InventoryDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Generates a new unique equipment code
    /// </summary>
    public async Task<string> GenerateNextCodeAsync()
    {
        // Get the highest existing number
        var lastEquipment = await _context.Equipment
            .OrderByDescending(e => e.EquipmentCode)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (lastEquipment != null && !string.IsNullOrEmpty(lastEquipment.EquipmentCode))
        {
            // Extract the numeric part from the code (e.g., "000001" from "EQ-000001")
            if (lastEquipment.EquipmentCode.StartsWith(Prefix))
            {
                var numberPart = lastEquipment.EquipmentCode.Substring(Prefix.Length);
                if (int.TryParse(numberPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }
        }

        return $"{Prefix}{nextNumber:D6}";
    }
}
