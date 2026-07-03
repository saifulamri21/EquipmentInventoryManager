namespace Puloks.EquipmentInventory.Data.Utilities;

/// <summary>
/// Manages application data directories
/// Stores data in %LocalAppData%\Puloks\EquipmentInventoryManager\
/// </summary>
public static class ApplicationPaths
{
    private const string CompanyName = "Puloks";
    private const string ApplicationName = "EquipmentInventoryManager";

    private static readonly string BaseAppDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        CompanyName,
        ApplicationName
    );

    public static string DatabaseFolder => Path.Combine(BaseAppDataPath, "Database");
    public static string LogsFolder => Path.Combine(BaseAppDataPath, "Logs");
    public static string SettingsFolder => Path.Combine(BaseAppDataPath, "Settings");
    public static string BackupsFolder => Path.Combine(BaseAppDataPath, "Backups");
    public static string TempFolder => Path.Combine(BaseAppDataPath, "Temp");

    public static string DatabasePath => Path.Combine(DatabaseFolder, "InventoryManager.db");

    /// <summary>
    /// Ensures all required application directories exist
    /// </summary>
    public static void EnsureDirectoriesExist()
    {
        Directory.CreateDirectory(DatabaseFolder);
        Directory.CreateDirectory(LogsFolder);
        Directory.CreateDirectory(SettingsFolder);
        Directory.CreateDirectory(BackupsFolder);
        Directory.CreateDirectory(TempFolder);
    }

    /// <summary>
    /// Gets the path for a log file with the current date
    /// </summary>
    public static string GetLogFilePath(string prefix = "Application")
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd");
        var filename = $"{prefix}_{timestamp}.log";
        return Path.Combine(LogsFolder, filename);
    }

    /// <summary>
    /// Gets the path for a backup file with current timestamp
    /// </summary>
    public static string GetBackupFilePath()
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HHmmss");
        var filename = $"EquipmentInventory_Backup_{timestamp}.db";
        return Path.Combine(BackupsFolder, filename);
    }
}
