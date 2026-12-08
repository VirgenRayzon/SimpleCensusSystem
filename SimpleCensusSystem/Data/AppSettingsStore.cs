using System.Text.Json;
using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Data;

/// <summary>
/// Loads and persists application database settings in appsettings.json.
/// </summary>
public static class AppSettingsStore
{
    private const string SettingsFileName = "appsettings.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static string BaseSettingsPath => Path.Combine(AppContext.BaseDirectory, SettingsFileName);

    public static AppSettings Load(string? filePath = null)
    {
        string targetPath = string.IsNullOrWhiteSpace(filePath) ? BaseSettingsPath : filePath;
        if (!File.Exists(targetPath))
        {
            return Normalize(new AppSettings());
        }

        string json = File.ReadAllText(targetPath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return Normalize(new AppSettings());
        }

        AppSettings? parsed = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
        return Normalize(parsed ?? new AppSettings());
    }

    public static void Save(AppSettings settings, string? filePath = null)
    {
        ArgumentNullException.ThrowIfNull(settings);

        AppSettings normalized = Normalize(settings);
        string json = JsonSerializer.Serialize(normalized, JsonOptions);

        string targetPath = string.IsNullOrWhiteSpace(filePath) ? BaseSettingsPath : filePath;
        string? directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(targetPath, json);

        if (string.IsNullOrWhiteSpace(filePath))
        {
            // Also update the source project's appsettings.json when launched from Visual Studio (bin\Debug\net8.0-windows).
            string? projectSettingsPath = TryFindProjectSettingsPath();
            if (!string.IsNullOrWhiteSpace(projectSettingsPath) &&
                !string.Equals(projectSettingsPath, targetPath, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    File.WriteAllText(projectSettingsPath, json);
                }
                catch
                {
                    // Ignore if source directory is read-only.
                }
            }
        }
    }

    public static AppSettings Normalize(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        SqlServerSettings sql = settings.SqlServer ?? new SqlServerSettings();
        FirebaseSettings firebase = settings.Firebase ?? new FirebaseSettings();

        return new AppSettings
        {
            DatabaseProvider = DatabaseProviders.Normalize(settings.DatabaseProvider),
            SqlServer = new SqlServerSettings
            {
                Server = string.IsNullOrWhiteSpace(sql.Server)
                    ? SqlServerSettings.DefaultServer
                    : sql.Server.Trim(),
                Database = string.IsNullOrWhiteSpace(sql.Database)
                    ? SqlServerSettings.DefaultDatabase
                    : sql.Database.Trim(),
                TableName = string.IsNullOrWhiteSpace(sql.TableName)
                    ? SqlServerSettings.DefaultTableName
                    : sql.TableName.Trim(),
                IntegratedSecurity = sql.IntegratedSecurity,
                Username = sql.Username?.Trim() ?? string.Empty,
                Password = sql.Password ?? string.Empty,
                TrustServerCertificate = sql.TrustServerCertificate,
                ConnectTimeoutSeconds = sql.ConnectTimeoutSeconds is >= 3 and <= 60
                    ? sql.ConnectTimeoutSeconds
                    : 10
            },
            Firebase = new FirebaseSettings
            {
                ProjectId = string.IsNullOrWhiteSpace(firebase.ProjectId)
                    ? "YOUR_FIREBASE_PROJECT_ID"
                    : firebase.ProjectId.Trim(),
                DatabaseId = string.IsNullOrWhiteSpace(firebase.DatabaseId)
                    ? "(default)"
                    : firebase.DatabaseId.Trim(),
                CredentialsPath = firebase.CredentialsPath?.Trim() ?? "firebase-key.json",
                CollectionName = string.IsNullOrWhiteSpace(firebase.CollectionName)
                    ? "residents"
                    : firebase.CollectionName.Trim()
            }
        };
    }

    private static string? TryFindProjectSettingsPath()
    {
        try
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null)
            {
                if (dir.GetFiles("*.csproj").Length > 0)
                {
                    string candidate = Path.Combine(dir.FullName, SettingsFileName);
                    return File.Exists(candidate) ? candidate : null;
                }

                dir = dir.Parent;
            }
        }
        catch
        {
            // Ignore traversal errors.
        }

        return null;
    }
}

