namespace SimpleCensusSystem.Models;

/// <summary>
/// Supported census database providers.
/// </summary>
public static class DatabaseProviders
{
    public const string SqlServer = "SqlServer";
    public const string Firebase = "Firebase";

    public static string Normalize(string? provider)
    {
        if (string.IsNullOrWhiteSpace(provider))
        {
            return SqlServer;
        }

        string trimmed = provider.Trim();
        if (trimmed.Equals(Firebase, StringComparison.OrdinalIgnoreCase))
        {
            return Firebase;
        }

        if (trimmed.Equals(SqlServer, StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals("LocalDB", StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals("SqlLocalDB", StringComparison.OrdinalIgnoreCase))
        {
            return SqlServer;
        }

        return SqlServer;
    }
}

/// <summary>
/// SQL Server / SQL Server Express / LocalDB connection settings.
/// </summary>
public sealed class SqlServerSettings
{
    public const string DefaultServer = @".\SQLEXPRESS";
    public const string DefaultLocalDbServer = @"(localdb)\MSSQLLocalDB";
    public const string DefaultDatabase = "SimpleCensusDb";
    public const string DefaultTableName = "Residents";

    public string Server { get; set; } = DefaultServer;

    public string Database { get; set; } = DefaultDatabase;

    public string TableName { get; set; } = DefaultTableName;

    public bool IntegratedSecurity { get; set; } = true;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public bool TrustServerCertificate { get; set; } = true;

    public int ConnectTimeoutSeconds { get; set; } = 10;
}

