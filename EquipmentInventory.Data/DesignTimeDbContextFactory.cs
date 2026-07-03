using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Puloks.EquipmentInventory.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<InventoryDbContext>
    {
        public InventoryDbContext CreateDbContext(string[] args)
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dbDir = Path.Combine(localAppData, "Puloks", "EquipmentInventoryManager", "Database");
            Directory.CreateDirectory(dbDir);
            var dbPath = Path.Combine(dbDir, "InventoryManager.db");

            var builder = new DbContextOptionsBuilder<InventoryDbContext>();
            builder.UseSqlite($"Data Source={dbPath}", b => b.MigrationsAssembly(typeof(InventoryDbContext).Assembly.FullName));

            return new InventoryDbContext(builder.Options);
        }
    }
}
