using Microsoft.EntityFrameworkCore;
using Puloks.EquipmentInventory.Core.Models;

namespace Puloks.EquipmentInventory.Data;

/// <summary>
/// Entity Framework Core DbContext for Equipment Inventory Manager
/// </summary>
public class InventoryDbContext : DbContext
{
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<BorrowTransaction> BorrowTransactions { get; set; }
    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }
    public DbSet<AppSetting> AppSettings { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Equipment configuration
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.EquipmentCode)
                .IsRequired()
                .HasMaxLength(20);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            
            entity.Property(e => e.AssetNumber)
                .HasMaxLength(100);
            
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100);
            
            entity.Property(e => e.Brand)
                .HasMaxLength(100);
            
            entity.Property(e => e.Model)
                .HasMaxLength(100);
            
            entity.Property(e => e.AssignedPerson)
                .HasMaxLength(255);
            
            entity.Property(e => e.Supplier)
                .HasMaxLength(255);
            
            entity.Property(e => e.PurchasePrice)
                .HasPrecision(18, 2);
            
            entity.Property(e => e.Status)
                .HasConversion<string>();
            
            entity.Property(e => e.Notes)
                .HasMaxLength(2000);
            
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Equipment)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.Location)
                .WithMany(l => l.Equipment)
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Indexes for search and filtering
            entity.HasIndex(e => e.EquipmentCode).IsUnique();
            entity.HasIndex(e => e.AssetNumber).IsUnique();
            entity.HasIndex(e => e.SerialNumber).IsUnique();
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.LocationId);
            entity.HasIndex(e => e.NextMaintenanceDate);
            entity.HasIndex(e => e.WarrantyExpiryDate);
            entity.HasIndex(e => e.IsArchived);
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            
            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(c => c.Description)
                .HasMaxLength(500);
            
            entity.HasIndex(c => c.Name).IsUnique();
        });

        // Location configuration
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(l => l.Id);
            
            entity.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(l => l.Description)
                .HasMaxLength(500);
            
            entity.HasIndex(l => l.Name).IsUnique();
        });

        // BorrowTransaction configuration
        modelBuilder.Entity<BorrowTransaction>(entity =>
        {
            entity.HasKey(b => b.Id);
            
            entity.Property(b => b.BorrowedBy)
                .IsRequired()
                .HasMaxLength(255);
            
            entity.Property(b => b.Department)
                .HasMaxLength(255);
            
            entity.Property(b => b.Purpose)
                .HasMaxLength(500);
            
            entity.Property(b => b.BorrowRemarks)
                .HasMaxLength(500);
            
            entity.Property(b => b.ReturnCondition)
                .HasMaxLength(255);
            
            entity.Property(b => b.ReturnRemarks)
                .HasMaxLength(500);
            
            entity.HasOne(b => b.Equipment)
                .WithMany(e => e.BorrowTransactions)
                .HasForeignKey(b => b.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(b => b.EquipmentId);
            entity.HasIndex(b => b.BorrowDate);
            entity.HasIndex(b => b.ExpectedReturnDate);
            entity.HasIndex(b => b.ActualReturnDate);
        });

        // MaintenanceRecord configuration
        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.HasKey(m => m.Id);
            
            entity.Property(m => m.MaintenanceProvider)
                .HasMaxLength(255);
            
            entity.Property(m => m.MaintenanceCost)
                .HasPrecision(18, 2);
            
            entity.Property(m => m.Description)
                .HasMaxLength(1000);
            
            entity.Property(m => m.Result)
                .HasMaxLength(1000);
            
            entity.Property(m => m.Notes)
                .HasMaxLength(500);
            
            entity.HasOne(m => m.Equipment)
                .WithMany(e => e.MaintenanceRecords)
                .HasForeignKey(m => m.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(m => m.EquipmentId);
            entity.HasIndex(m => m.MaintenanceDate);
            entity.HasIndex(m => m.NextMaintenanceDate);
        });

        // AppSetting configuration
        modelBuilder.Entity<AppSetting>(entity =>
        {
            entity.HasKey(s => s.Id);
            
            entity.Property(s => s.Key)
                .IsRequired()
                .HasMaxLength(255);
            
            entity.Property(s => s.Value)
                .IsRequired()
                .HasMaxLength(4000);
            
            entity.HasIndex(s => s.Key).IsUnique();
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.Id);
            
            entity.Property(a => a.EntityType)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(a => a.Action)
                .HasConversion<string>();
            
            entity.Property(a => a.Description)
                .HasMaxLength(1000);
            
            entity.HasIndex(a => a.Timestamp);
            entity.HasIndex(a => a.EntityType);
            entity.HasIndex(a => a.Action);
        });
    }
}
