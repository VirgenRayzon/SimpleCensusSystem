namespace SimpleCensusSystem.Data;

/// <summary>
/// Exception thrown when SQL Server / LocalDB settings are missing or invalid.
/// </summary>
public sealed class SqlConfigurationException : Exception
{
    public SqlConfigurationException(string message)
        : base(message)
    {
    }

    public SqlConfigurationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

