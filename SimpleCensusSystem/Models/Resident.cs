using Google.Cloud.Firestore;

namespace SimpleCensusSystem.Models;

/// <summary>
/// Represents a resident record stored in Firebase Cloud Firestore.
/// </summary>
[FirestoreData]
public class Resident
{
    [FirestoreDocumentId]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [FirestoreProperty("middleName")]
    public string MiddleName { get; set; } = string.Empty;

    [FirestoreProperty("lastName")]
    public string LastName { get; set; } = string.Empty;

    [FirestoreProperty("houseNumber")]
    public int HouseNumber { get; set; }

    [FirestoreProperty("houseLetter")]
    public string HouseLetter { get; set; } = string.Empty;

    [FirestoreProperty("occupancyStatus")]
    public string OccupancyStatus { get; set; } = string.Empty;

    [FirestoreProperty("createdAt")]
    public Timestamp CreatedAt { get; set; }

    [FirestoreProperty("updatedAt")]
    public Timestamp? UpdatedAt { get; set; }

    /// <summary>
    /// Formatted display name: "LastName, FirstName MiddleName" (or without MiddleName if empty).
    /// </summary>
    public string FullName =>
        string.IsNullOrWhiteSpace(MiddleName)
            ? $"{LastName}, {FirstName}"
            : $"{LastName}, {FirstName} {MiddleName}";

    /// <summary>
    /// Formatted house number, e.g. "189-B" when a letter is present or "189" otherwise.
    /// </summary>
    public string FormattedHouseNo =>
        string.IsNullOrWhiteSpace(HouseLetter)
            ? HouseNumber.ToString()
            : $"{HouseNumber}-{HouseLetter.Trim().ToUpperInvariant()}";

    /// <summary>
    /// Human-readable local creation date and time.
    /// </summary>
    public string FormattedCreatedAt =>
        CreatedAt == default
            ? "-"
            : CreatedAt.ToDateTime().ToLocalTime().ToString("yyyy-MM-dd hh:mm tt");

    /// <summary>
    /// Human-readable local last-updated date and time, or "-" when never updated.
    /// </summary>
    public string FormattedUpdatedAt =>
        UpdatedAt is null || UpdatedAt.Value == default
            ? "-"
            : UpdatedAt.Value.ToDateTime().ToLocalTime().ToString("yyyy-MM-dd hh:mm tt");

    /// <summary>
    /// Effective timestamp used when sorting by latest update (UpdatedAt when present, otherwise CreatedAt).
    /// </summary>
    public Timestamp LatestActivityAt =>
        UpdatedAt is not null && UpdatedAt.Value != default
            ? UpdatedAt.Value
            : CreatedAt;
}
