using System.Text.Json;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Data;

/// <summary>
/// Loads/saves Firebase settings and initializes the Cloud Firestore client.
/// </summary>
public static class FirebaseHelper
{
    private const string SettingsFileName = "appsettings.json";
    private const string PlaceholderProjectId = "YOUR_FIREBASE_PROJECT_ID";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static string BaseSettingsPath => Path.Combine(AppContext.BaseDirectory, SettingsFileName);

    /// <summary>
    /// Reads Firebase settings from appsettings.json in the application base directory.
    /// </summary>
    public static FirebaseSettings LoadSettings()
    {
        if (!File.Exists(BaseSettingsPath))
        {
            return new FirebaseSettings();
        }

        string json = File.ReadAllText(BaseSettingsPath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new FirebaseSettings();
        }

        var appSettings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
        var firebase = appSettings?.Firebase ?? new FirebaseSettings();

        if (string.IsNullOrWhiteSpace(firebase.DatabaseId))
        {
            firebase.DatabaseId = "(default)";
        }

        if (string.IsNullOrWhiteSpace(firebase.CollectionName))
        {
            firebase.CollectionName = "residents";
        }

        return firebase;
    }

    /// <summary>
    /// Saves Firebase settings to the runtime appsettings.json (and project root when running from bin/).
    /// </summary>
    public static void SaveSettings(FirebaseSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var payload = new AppSettings
        {
            Firebase = new FirebaseSettings
            {
                ProjectId = settings.ProjectId.Trim(),
                DatabaseId = string.IsNullOrWhiteSpace(settings.DatabaseId) ? "(default)" : settings.DatabaseId.Trim(),
                CredentialsPath = settings.CredentialsPath.Trim(),
                CollectionName = string.IsNullOrWhiteSpace(settings.CollectionName) ? "residents" : settings.CollectionName.Trim()
            }
        };

        string json = JsonSerializer.Serialize(payload, JsonOptions);
        File.WriteAllText(BaseSettingsPath, json);

        // Also update the source project's appsettings.json when launched from Visual Studio (bin\Debug\net8.0-windows).
        string? projectSettingsPath = TryFindProjectSettingsPath();
        if (!string.IsNullOrWhiteSpace(projectSettingsPath) &&
            !string.Equals(projectSettingsPath, BaseSettingsPath, StringComparison.OrdinalIgnoreCase))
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

    /// <summary>
    /// Extracts the "project_id" field from a downloaded Firebase service account JSON file.
    /// </summary>
    public static string? TryExtractProjectIdFromKeyFile(string jsonPath)
    {
        if (string.IsNullOrWhiteSpace(jsonPath) || !File.Exists(jsonPath))
        {
            return null;
        }

        try
        {
            using var stream = File.OpenRead(jsonPath);
            using var doc = JsonDocument.Parse(stream);
            if (doc.RootElement.TryGetProperty("project_id", out var projectIdElement))
            {
                string? projectId = projectIdElement.GetString();
                return string.IsNullOrWhiteSpace(projectId) ? null : projectId.Trim();
            }
        }
        catch
        {
            // Return null when file is not a valid service account JSON.
        }

        return null;
    }

    /// <summary>
    /// Resolves a credentials file path relative to the application directory when not rooted.
    /// </summary>
    public static string ResolveCredentialsPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        string trimmed = path.Trim();
        return Path.IsPathRooted(trimmed)
            ? trimmed
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, trimmed));
    }

    /// <summary>
    /// Validates Firebase settings and builds a Cloud Firestore database instance.
    /// </summary>
    public static async Task<FirestoreDb> CreateFirestoreDbAsync(FirebaseSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (string.IsNullOrWhiteSpace(settings.ProjectId) ||
            settings.ProjectId.Trim().Equals(PlaceholderProjectId, StringComparison.OrdinalIgnoreCase))
        {
            throw new FirebaseConfigurationException(
                "Firebase Project ID is not configured. Click 'Firebase Config' to set your Project ID and service account JSON key.");
        }

        if (string.IsNullOrWhiteSpace(settings.CredentialsPath))
        {
            throw new FirebaseConfigurationException(
                "Firebase credentials file path is empty. Click 'Firebase Config' and select your downloaded service account JSON key.");
        }

        string resolvedPath = ResolveCredentialsPath(settings.CredentialsPath);
        if (!File.Exists(resolvedPath))
        {
            throw new FirebaseConfigurationException(
                $"Firebase service account key file was not found at:\n{resolvedPath}\n\nClick 'Firebase Config' to browse for your JSON key.");
        }

        var credential = CredentialFactory.FromFile<ServiceAccountCredential>(resolvedPath).ToGoogleCredential();

        var builder = new FirestoreDbBuilder
        {
            ProjectId = settings.ProjectId.Trim(),
            GoogleCredential = credential
        };

        if (!string.IsNullOrWhiteSpace(settings.DatabaseId) &&
            !settings.DatabaseId.Trim().Equals("(default)", StringComparison.OrdinalIgnoreCase))
        {
            builder.DatabaseId = settings.DatabaseId.Trim();
        }

        return await builder.BuildAsync().ConfigureAwait(false);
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
