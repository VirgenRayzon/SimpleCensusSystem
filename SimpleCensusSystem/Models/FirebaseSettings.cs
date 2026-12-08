namespace SimpleCensusSystem.Models;

/// <summary>
/// Root application configuration loaded from appsettings.json.
/// </summary>
public sealed class AppSettings
{
    public string DatabaseProvider { get; set; } = DatabaseProviders.SqlServer;

    public SqlServerSettings SqlServer { get; set; } = new();

    public FirebaseSettings Firebase { get; set; } = new();
}

/// <summary>
/// Firebase Cloud Firestore connection settings.
/// </summary>
public sealed class FirebaseSettings
{
    public string ProjectId { get; set; } = "YOUR_FIREBASE_PROJECT_ID";

    public string DatabaseId { get; set; } = "(default)";

    public string CredentialsPath { get; set; } = "firebase-key.json";

    public string CollectionName { get; set; } = "residents";
}
