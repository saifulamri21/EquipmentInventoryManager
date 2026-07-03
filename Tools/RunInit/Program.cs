using Microsoft.EntityFrameworkCore;
using Puloks.EquipmentInventory.Data;

Console.WriteLine("Starting DB initializer runner...");

var optionsBuilder = new DbContextOptionsBuilder<InventoryDbContext>();
var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Puloks", "EquipmentInventoryManager", "Database", "InventoryManager.db");
optionsBuilder.UseSqlite($"Data Source={dbPath}");

using var context = new InventoryDbContext(optionsBuilder.Options);
var initializer = new DatabaseInitializer(context);

try
{
    Console.WriteLine("Applied migrations before: " + string.Join(",", context.Database.GetAppliedMigrations()));
        Console.WriteLine("All known migrations: " + string.Join(",", context.Database.GetMigrations()));
        Console.WriteLine("Pending migrations before: " + string.Join(",", context.Database.GetPendingMigrations()));

    // Inspect data assembly for migration types
    var asm = typeof(InventoryDbContext).Assembly;
    Console.WriteLine("Data assembly: " + asm.FullName);
    var migrationTypes = asm.GetTypes().Where(t => t.Namespace != null && t.Namespace.Contains("Migrations")).ToList();
    Console.WriteLine("Migration-related types:");
    foreach (var t in migrationTypes)
    {
        Console.WriteLine(" - " + t.FullName);
    }

    await initializer.InitializeAsync();

    Console.WriteLine("Applied migrations after: " + string.Join(",", context.Database.GetAppliedMigrations()));
    Console.WriteLine("Pending migrations after: " + string.Join(",", context.Database.GetPendingMigrations()));
    Console.WriteLine("InitializeAsync completed successfully.");
}
catch (Exception ex)
{
    Console.WriteLine("InitializeAsync threw:");
    Console.WriteLine(ex.ToString());
}

return 0;