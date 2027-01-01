namespace CloudAudit.Lab13;

sealed class ScannerConfigManager
{
    private static readonly Lazy<ScannerConfigManager> Singleton = new(() => new());

    private ScannerConfigManager() { }

    public static ScannerConfigManager Instance => Singleton.Value;
    public static bool IsInitialized => Singleton.IsValueCreated;
    public string Ruleset { get; } = "CloudAudit baseline";
}

sealed class DatabaseConnection
{
    private static readonly Lazy<DatabaseConnection> Singleton = new(() => new());

    private DatabaseConnection() { }

    public static DatabaseConnection Instance => Singleton.Value;
    public static bool IsInitialized => Singleton.IsValueCreated;
    public string DataSource { get; } = "In-memory demo database";
}
