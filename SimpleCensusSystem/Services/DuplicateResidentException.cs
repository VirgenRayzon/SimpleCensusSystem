namespace SimpleCensusSystem.Services;

/// <summary>
/// Exception thrown when attempting to add or update a resident that already exists in the census records.
/// </summary>
public sealed class DuplicateResidentException : Exception
{
    public DuplicateResidentException(string message)
        : base(message)
    {
    }
}
