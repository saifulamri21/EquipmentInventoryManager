using Microsoft.EntityFrameworkCore;
using Puloks.EquipmentInventory.Core.Models;
using Puloks.EquipmentInventory.Data;
using Puloks.EquipmentInventory.Data.Utilities;

namespace Puloks.EquipmentInventory.App.Services;

/// <summary>
/// Service for equipment management operations
/// </summary>
public class EquipmentService
{
    private readonly InventoryDbContext _context;

    public EquipmentService(InventoryDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all active (non-archived) equipment
    /// </summary>
    public async Task<List<Equipment>> GetAllActiveEquipmentAsync()
    {
        return await _context.Equipment
            .Where(e => !e.IsArchived)
            .Include(e => e.Category)
            .Include(e => e.Location)
            .OrderByDescending(e => e.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get equipment by ID with full details
    /// </summary>
    public async Task<Equipment?> GetEquipmentByIdAsync(int id)
    {
        return await _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Location)
            .Include(e => e.BorrowTransactions)
            .Include(e => e.MaintenanceRecords)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <summary>
    /// Add new equipment
    /// </summary>
    public async Task<Equipment> AddEquipmentAsync(Equipment equipment)
    {
        // Generate equipment code
        var codeGenerator = new EquipmentCodeGenerator(_context);
        equipment.EquipmentCode = await codeGenerator.GenerateNextCodeAsync();

        // Validate required fields
        ValidateEquipment(equipment);

        _context.Equipment.Add(equipment);
        
        // Audit log
        _context.AuditLogs.Add(new AuditLog
        {
            Action = AuditAction.EquipmentCreated,
            EntityType = "Equipment",
            EntityId = equipment.Id,
            Description = $"Equipment created: {equipment.Name} ({equipment.EquipmentCode})"
        });

        await _context.SaveChangesAsync();
        return equipment;
    }

    /// <summary>
    /// Update existing equipment
    /// </summary>
    public async Task UpdateEquipmentAsync(Equipment equipment)
    {
        ValidateEquipment(equipment);
        equipment.UpdatedDate = DateTime.UtcNow;

        _context.Equipment.Update(equipment);

        _context.AuditLogs.Add(new AuditLog
        {
            Action = AuditAction.EquipmentUpdated,
            EntityType = "Equipment",
            EntityId = equipment.Id,
            Description = $"Equipment updated: {equipment.Name}"
        });

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Archive equipment (soft delete)
    /// </summary>
    public async Task ArchiveEquipmentAsync(int equipmentId)
    {
        var equipment = await _context.Equipment.FindAsync(equipmentId);
        if (equipment == null)
            throw new InvalidOperationException("Equipment not found");

        equipment.IsArchived = true;
        equipment.UpdatedDate = DateTime.UtcNow;

        _context.AuditLogs.Add(new AuditLog
        {
            Action = AuditAction.EquipmentArchived,
            EntityType = "Equipment",
            EntityId = equipmentId,
            Description = $"Equipment archived: {equipment.Name}"
        });

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Restore archived equipment
    /// </summary>
    public async Task RestoreEquipmentAsync(int equipmentId)
    {
        var equipment = await _context.Equipment.FindAsync(equipmentId);
        if (equipment == null)
            throw new InvalidOperationException("Equipment not found");

        equipment.IsArchived = false;
        equipment.UpdatedDate = DateTime.UtcNow;

        _context.AuditLogs.Add(new AuditLog
        {
            Action = AuditAction.EquipmentRestored,
            EntityType = "Equipment",
            EntityId = equipmentId,
            Description = $"Equipment restored: {equipment.Name}"
        });

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Search equipment by multiple criteria
    /// </summary>
    public async Task<List<Equipment>> SearchEquipmentAsync(
        string searchTerm = "",
        int? categoryId = null,
        int? locationId = null,
        string? status = null,
        bool includeArchived = false)
    {
        var query = _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Location)
            .AsQueryable();

        if (!includeArchived)
            query = query.Where(e => !e.IsArchived);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var search = searchTerm.ToLower();
            query = query.Where(e =>
                e.Name.ToLower().Contains(search) ||
                e.EquipmentCode.ToLower().Contains(search) ||
                (e.AssetNumber != null && e.AssetNumber.ToLower().Contains(search)) ||
                (e.SerialNumber != null && e.SerialNumber.ToLower().Contains(search)) ||
                (e.Brand != null && e.Brand.ToLower().Contains(search)) ||
                (e.Model != null && e.Model.ToLower().Contains(search)) ||
                (e.AssignedPerson != null && e.AssignedPerson.ToLower().Contains(search)));
        }

        if (categoryId.HasValue)
            query = query.Where(e => e.CategoryId == categoryId.Value);

        if (locationId.HasValue)
            query = query.Where(e => e.LocationId == locationId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(e => e.Status.ToString() == status);

        return await query.OrderByDescending(e => e.CreatedDate).ToListAsync();
    }

    /// <summary>
    /// Get categories
    /// </summary>
    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    /// <summary>
    /// Get locations
    /// </summary>
    public async Task<List<Location>> GetLocationsAsync()
    {
        return await _context.Locations.OrderBy(l => l.Name).ToListAsync();
    }

    private void ValidateEquipment(Equipment equipment)
    {
        if (string.IsNullOrWhiteSpace(equipment.Name))
            throw new ValidationException("Equipment name is required");

        if (equipment.CategoryId <= 0)
            throw new ValidationException("Category is required");

        if (equipment.LocationId <= 0)
            throw new ValidationException("Location is required");

        if (equipment.PurchasePrice.HasValue && equipment.PurchasePrice < 0)
            throw new ValidationException("Purchase price cannot be negative");
    }
}

/// <summary>
/// Custom validation exception
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}
