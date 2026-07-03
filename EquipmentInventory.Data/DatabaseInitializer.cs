using Microsoft.EntityFrameworkCore;
using Puloks.EquipmentInventory.Core.Models;

namespace Puloks.EquipmentInventory.Data;

/// <summary>
/// Initializes and seeds the database with default data
/// </summary>
public class DatabaseInitializer
{
    private readonly InventoryDbContext _context;

    public DatabaseInitializer(InventoryDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Initialize the database, apply migrations, and seed default data
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            // Try to apply migrations; if they don't exist (e.g., in-memory test DB),
            // fall back to creating the database directly
            try
            {
                Console.WriteLine("DatabaseInitializer: Attempting MigrateAsync...");
                await _context.Database.MigrateAsync();
                Console.WriteLine("DatabaseInitializer: MigrateAsync completed.");
            }
            catch
            {
                Console.WriteLine("DatabaseInitializer: MigrateAsync failed, attempting EnsureCreatedAsync...");
                // If migrations fail (e.g., for test in-memory databases),
                // ensure the database is created using the model
                await _context.Database.EnsureCreatedAsync();
                Console.WriteLine("DatabaseInitializer: EnsureCreatedAsync completed.");
            }

            // Extra safety: if migrations ran but the expected tables are missing
            // (for example a partially applied migration), attempt to recover by
            // recreating the database and reapplying migrations.
            try
            {
                // Try a simple query to verify the Categories table exists
                Console.WriteLine("DatabaseInitializer: Verifying Categories table exists...");
                await _context.Categories.AnyAsync();
                Console.WriteLine("DatabaseInitializer: Categories table verified.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("DatabaseInitializer: Categories check failed: " + ex.Message);
                // If the table is missing or any DB error occurs, recreate database
                Console.WriteLine("DatabaseInitializer: Attempting EnsureDeletedAsync and reapply migrations...");
                await _context.Database.EnsureDeletedAsync();
                await _context.Database.MigrateAsync();
                Console.WriteLine("DatabaseInitializer: Re-migration completed.");
            }

            // Seed default data if not already present
            if (!await _context.Categories.AnyAsync())
            {
                await SeedDefaultCategories();
            }

            if (!await _context.Locations.AnyAsync())
            {
                await SeedDefaultLocations();
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Log initialization errors
            throw new InvalidOperationException("Database initialization failed.", ex);
        }
    }

    private async Task SeedDefaultCategories()
    {
        var categories = new[]
        {
            new Category { Name = "Computer", IsDefault = true },
            new Category { Name = "Monitor", IsDefault = true },
            new Category { Name = "Printer", IsDefault = true },
            new Category { Name = "Tool", IsDefault = true },
            new Category { Name = "Measuring Device", IsDefault = true },
            new Category { Name = "Laboratory Equipment", IsDefault = true },
            new Category { Name = "Furniture", IsDefault = true },
            new Category { Name = "Other", IsDefault = true }
        };

        await _context.Categories.AddRangeAsync(categories);
    }

    private async Task SeedDefaultLocations()
    {
        var locations = new[]
        {
            new Location { Name = "Main Office", IsDefault = true },
            new Location { Name = "Store", IsDefault = true },
            new Location { Name = "Workshop", IsDefault = true },
            new Location { Name = "Laboratory", IsDefault = true },
            new Location { Name = "Other", IsDefault = true }
        };

        await _context.Locations.AddRangeAsync(locations);
    }
}
