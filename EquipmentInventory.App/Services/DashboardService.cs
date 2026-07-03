using Microsoft.EntityFrameworkCore;
using Puloks.EquipmentInventory.Core.Models;
using Puloks.EquipmentInventory.Data;

namespace Puloks.EquipmentInventory.App.Services;

/// <summary>
/// Service for dashboard statistics
/// </summary>
public class DashboardService
{
    private readonly InventoryDbContext _context;

    public DashboardService(InventoryDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get dashboard summary statistics
    /// </summary>
    public async Task<DashboardViewModel> GetDashboardSummaryAsync()
    {
        var now = DateTime.UtcNow;

        var totalEquipment = await _context.Equipment
            .Where(e => !e.IsArchived)
            .CountAsync();

        var availableEquipment = await _context.Equipment
            .Where(e => !e.IsArchived && e.Status == EquipmentStatus.Available)
            .CountAsync();

        var borrowedEquipment = await _context.Equipment
            .Where(e => !e.IsArchived && e.Status == EquipmentStatus.Borrowed)
            .CountAsync();

        var underMaintenanceEquipment = await _context.Equipment
            .Where(e => !e.IsArchived && e.Status == EquipmentStatus.UnderMaintenance)
            .CountAsync();

        var overdueReturns = await _context.BorrowTransactions
            .Where(b => b.ActualReturnDate == null && b.ExpectedReturnDate < now)
            .CountAsync();

        var overdueMaintenanceCount = await _context.Equipment
            .Where(e => !e.IsArchived && 
                   e.NextMaintenanceDate.HasValue && 
                   e.NextMaintenanceDate < now)
            .CountAsync();

        return new DashboardViewModel
        {
            TotalEquipment = totalEquipment,
            AvailableEquipment = availableEquipment,
            BorrowedEquipment = borrowedEquipment,
            UnderMaintenanceEquipment = underMaintenanceEquipment,
            OverdueReturns = overdueReturns,
            OverdueMaintenanceCount = overdueMaintenanceCount
        };
    }

    /// <summary>
    /// Get recent borrowing activity
    /// </summary>
    public async Task<List<BorrowTransaction>> GetRecentBorrowingActivityAsync(int count = 10)
    {
        return await _context.BorrowTransactions
            .Include(b => b.Equipment)
            .OrderByDescending(b => b.CreatedDate)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// Get upcoming maintenance
    /// </summary>
    public async Task<List<Equipment>> GetUpcomingMaintenanceAsync(int daysAhead = 30)
    {
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(daysAhead);

        return await _context.Equipment
            .Where(e => !e.IsArchived && 
                   e.NextMaintenanceDate.HasValue && 
                   e.NextMaintenanceDate >= startDate && 
                   e.NextMaintenanceDate <= endDate)
            .Include(e => e.Category)
            .Include(e => e.Location)
            .OrderBy(e => e.NextMaintenanceDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get overdue maintenance
    /// </summary>
    public async Task<List<Equipment>> GetOverdueMaintenanceAsync()
    {
        var now = DateTime.UtcNow;

        return await _context.Equipment
            .Where(e => !e.IsArchived && 
                   e.NextMaintenanceDate.HasValue && 
                   e.NextMaintenanceDate < now)
            .Include(e => e.Category)
            .Include(e => e.Location)
            .OrderBy(e => e.NextMaintenanceDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get warranty expiring soon
    /// </summary>
    public async Task<List<Equipment>> GetWarrantyExpiringAsync(int daysAhead = 30)
    {
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(daysAhead);

        return await _context.Equipment
            .Where(e => !e.IsArchived && 
                   e.WarrantyExpiryDate.HasValue && 
                   e.WarrantyExpiryDate >= startDate && 
                   e.WarrantyExpiryDate <= endDate)
            .Include(e => e.Category)
            .Include(e => e.Location)
            .OrderBy(e => e.WarrantyExpiryDate)
            .ToListAsync();
    }
}

public class DashboardViewModel
{
    public int TotalEquipment { get; set; }
    public int AvailableEquipment { get; set; }
    public int BorrowedEquipment { get; set; }
    public int UnderMaintenanceEquipment { get; set; }
    public int OverdueReturns { get; set; }
    public int OverdueMaintenanceCount { get; set; }
}
