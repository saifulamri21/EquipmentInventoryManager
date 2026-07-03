using Microsoft.EntityFrameworkCore;
using Puloks.EquipmentInventory.App;
using Puloks.EquipmentInventory.Data;
using Puloks.EquipmentInventory.Data.Utilities;

namespace EquipmentInventoryManager;

static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        try
        {
            // Initialize application directories
            ApplicationPaths.EnsureDirectoriesExist();

            // Create and configure the database context
            var optionsBuilder = new DbContextOptionsBuilder<InventoryDbContext>();
            optionsBuilder.UseSqlite($"Data Source={ApplicationPaths.DatabasePath}");

            using (var context = new InventoryDbContext(optionsBuilder.Options))
            {
                // Initialize the database and apply migrations
                var initializer = new DatabaseInitializer(context);
                initializer.InitializeAsync().Wait();
            }

            // Enable visual styles and run the application
            ApplicationConfiguration.Initialize();
            
            // Create the main form with context
            var optionsBuilder2 = new DbContextOptionsBuilder<InventoryDbContext>();
            optionsBuilder2.UseSqlite($"Data Source={ApplicationPaths.DatabasePath}");
            var appContext = new InventoryDbContext(optionsBuilder2.Options);
            
            Application.Run(new MainForm(appContext));
        }
        catch (Exception ex)
        {
            // Write full exception to console for debugging in headless environments
            try
            {
                Console.Error.WriteLine("Application initialization failed:");
                Console.Error.WriteLine(ex.ToString());

                // Also write to log file
                try
                {
                    var logPath = Puloks.EquipmentInventory.Data.Utilities.ApplicationPaths.GetLogFilePath("init");
                    Directory.CreateDirectory(Path.GetDirectoryName(logPath) ?? string.Empty);
                    File.AppendAllText(logPath, DateTime.Now.ToString("o") + " - Initialization error:\n" + ex.ToString() + "\n\n");
                }
                catch { /* best-effort logging */ }
            }
            catch { }

            MessageBox.Show(
                $"Application initialization failed:\n\n{ex.Message}",
                "Equipment Inventory Manager - Startup Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Environment.Exit(1);
        }
    }
}
