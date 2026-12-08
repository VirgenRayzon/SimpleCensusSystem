using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Data;

/// <summary>
/// Validates SQL Server / LocalDB settings, builds connection strings, and ensures schema initialization.
/// </summary>
public static class SqlServerHelper
{
    private static readonly Regex SafeIdentifierRegex = new(@"^[A-Za-z_][A-Za-z0-9_]{0,127}$", RegexOptions.Compiled);

    public static void ValidateSettings(SqlServerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (string.IsNullOrWhiteSpace(settings.Server))
        {
            throw new SqlConfigurationException(
                @"SQL Server instance is required (e.g., .\SQLEXPRESS or (localdb)\MSSQLLocalDB).");
        }

        ValidateIdentifier(settings.Database, "Database name");
        ValidateIdentifier(settings.TableName, "Table name");

        if (!settings.IntegratedSecurity && string.IsNullOrWhiteSpace(settings.Username))
        {
            throw new SqlConfigurationException(
                "SQL Server username is required when Windows Authentication is disabled.");
        }
    }

    public static string ValidateIdentifier(string? identifier, string fieldDisplayName)
    {
        string trimmed = (identifier ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new SqlConfigurationException($"{fieldDisplayName} is required.");
        }

        if (!SafeIdentifierRegex.IsMatch(trimmed))
        {
            throw new SqlConfigurationException(
                $"{fieldDisplayName} must start with a letter or underscore and contain only letters, digits, and underscores.");
        }

        return trimmed;
    }

    public static string EscapeIdentifier(string identifier)
    {
        string validated = ValidateIdentifier(identifier, "SQL identifier");
        return $"[{validated.Replace("]", "]]", StringComparison.Ordinal)}]";
    }

    public static string BuildConnectionString(SqlServerSettings settings, string? databaseOverride = null)
    {
        ValidateSettings(settings);

        string targetDatabase = string.IsNullOrWhiteSpace(databaseOverride)
            ? settings.Database.Trim()
            : databaseOverride.Trim();

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = settings.Server.Trim(),
            InitialCatalog = targetDatabase,
            IntegratedSecurity = settings.IntegratedSecurity,
            TrustServerCertificate = settings.TrustServerCertificate,
            Encrypt = SqlConnectionEncryptOption.Optional,
            ConnectTimeout = Math.Clamp(settings.ConnectTimeoutSeconds, 3, 60),
            Pooling = true
        };

        if (!settings.IntegratedSecurity)
        {
            builder.UserID = settings.Username.Trim();
            builder.Password = settings.Password ?? string.Empty;
        }

        return builder.ConnectionString;
    }

    public static async Task EnsureDatabaseAndTableAsync(
        SqlServerSettings settings,
        CancellationToken cancellationToken = default)
    {
        ValidateSettings(settings);

        string databaseName = settings.Database.Trim();
        string tableName = settings.TableName.Trim();
        string escapedDatabase = EscapeIdentifier(databaseName);
        string escapedTable = EscapeIdentifier(tableName);

        string masterConnectionString = BuildConnectionString(settings, "master");
        await using (var masterConnection = new SqlConnection(masterConnectionString))
        {
            await masterConnection.OpenAsync(cancellationToken).ConfigureAwait(false);

            string createDbSql = $@"
IF DB_ID(@dbName) IS NULL
BEGIN
    CREATE DATABASE {escapedDatabase};
END";

            await using var createDbCmd = new SqlCommand(createDbSql, masterConnection);
            createDbCmd.Parameters.AddWithValue("@dbName", databaseName);
            await createDbCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        string appConnectionString = BuildConnectionString(settings);
        await using (var appConnection = new SqlConnection(appConnectionString))
        {
            await appConnection.OpenAsync(cancellationToken).ConfigureAwait(false);

            string createTableSql = $@"
IF OBJECT_ID(@fullTableName, N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].{escapedTable} (
        [Id] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_{tableName}] PRIMARY KEY,
        [FirstName] NVARCHAR(100) NOT NULL,
        [MiddleName] NVARCHAR(100) NOT NULL CONSTRAINT [DF_{tableName}_MiddleName] DEFAULT (N''),
        [LastName] NVARCHAR(100) NOT NULL,
        [HouseNumber] INT NOT NULL,
        [HouseLetter] NVARCHAR(1) NOT NULL CONSTRAINT [DF_{tableName}_HouseLetter] DEFAULT (N''),
        [OccupancyStatus] NVARCHAR(20) NOT NULL,
        [CreatedAtUtc] DATETIME2(3) NOT NULL CONSTRAINT [DF_{tableName}_CreatedAtUtc] DEFAULT (SYSUTCDATETIME()),
        [UpdatedAtUtc] DATETIME2(3) NULL
    );

    CREATE INDEX [IX_{tableName}_House_Name]
        ON [dbo].{escapedTable} ([HouseNumber], [HouseLetter], [LastName], [FirstName]);
END";

            await using var createTableCmd = new SqlCommand(createTableSql, appConnection);
            createTableCmd.Parameters.AddWithValue("@fullTableName", $"dbo.{tableName}");
            await createTableCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}

