using Microsoft.Data.Sqlite;

var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Puloks", "EquipmentInventoryManager", "Database", "InventoryManager.db");
if (!File.Exists(dbPath))
{
    Console.WriteLine("Database file not found: " + dbPath);
    return 1;
}

Console.WriteLine("Database: " + dbPath);
using var conn = new SqliteConnection($"Data Source={dbPath}");
conn.Open();

using var cmd = conn.CreateCommand();
cmd.CommandText = "SELECT name, type, sql FROM sqlite_master WHERE type IN ('table','index') ORDER BY type, name;";
using var reader = cmd.ExecuteReader();
while (reader.Read())
{
    Console.WriteLine($"{reader.GetString(1)}: {reader.GetString(0)}");
}

reader.Close();

// Show migrations applied

cmd.CommandText = "PRAGMA table_info('__EFMigrationsHistory');";
using var infoReader = cmd.ExecuteReader();
Console.WriteLine("\n__EFMigrationsHistory schema:");
while (infoReader.Read())
{
    Console.WriteLine($" - {infoReader.GetString(1)} ({infoReader.GetString(2)})");
}
infoReader.Close();

// Show migration rows
cmd.CommandText = "SELECT * FROM __EFMigrationsHistory;";
using var migReader = cmd.ExecuteReader();
Console.WriteLine("\n__EFMigrationsHistory rows:");
while (migReader.Read())
{
    for (int i = 0; i < migReader.FieldCount; i++)
    {
        Console.Write($"{migReader.GetName(i)}={migReader.GetValue(i)} ");
    }
    Console.WriteLine();
}
migReader.Close();

// Check categories table
cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='Categories';";
var exists = cmd.ExecuteScalar();
if (exists != null)
{
    cmd.CommandText = "SELECT count(*) FROM Categories;";
    var cnt = cmd.ExecuteScalar();
    Console.WriteLine($"\nCategories count: {cnt}");
}
else
{
    Console.WriteLine("\nCategories table does not exist.");
}

return 0;