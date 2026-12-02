namespace SimpleCensusSystem.Data;

/// <summary>
/// Exception thrown when Firebase settings or service account credentials are missing or invalid.
/// </summary>
public sealed class FirebaseConfigurationException : Exception
{
    public FirebaseConfigurationException(string message)
        : base(message)
    {
    }

    public FirebaseConfigurationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
