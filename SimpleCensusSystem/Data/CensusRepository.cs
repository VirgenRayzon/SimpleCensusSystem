using Google.Cloud.Firestore;
using Grpc.Core;
using SimpleCensusSystem.Models;
using SimpleCensusSystem.Services;

namespace SimpleCensusSystem.Data;

/// <summary>
/// Performs async CRUD operations against the Cloud Firestore residents collection.
/// </summary>
public sealed class CensusRepository : ICensusRepository
{
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromSeconds(15);

    private readonly FirestoreDb _db;
    private readonly string _collectionName;

    public CensusRepository(FirestoreDb db, string collectionName = "residents")
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _collectionName = string.IsNullOrWhiteSpace(collectionName) ? "residents" : collectionName.Trim();
    }

    public async Task TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(OperationTimeout);

        await _db.Collection(_collectionName)
            .Limit(1)
            .GetSnapshotAsync(timeoutCts.Token)
            .ConfigureAwait(false);
    }

    public async Task<List<Resident>> GetAllResidentsAsync(CancellationToken cancellationToken = default)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(OperationTimeout);

        QuerySnapshot snapshot = await _db.Collection(_collectionName)
            .GetSnapshotAsync(timeoutCts.Token)
            .ConfigureAwait(false);

        var residents = new List<Resident>(snapshot.Count);
        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            if (document.Exists)
            {
                residents.Add(document.ConvertTo<Resident>());
            }
        }

        // Sort in memory so fresh Firestore projects do not require custom composite indexes.
        return residents
            .OrderBy(r => r.HouseNumber)
            .ThenBy(r => r.HouseLetter ?? string.Empty, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.LastName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.FirstName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<string> AddResidentAsync(Resident resident, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(resident);

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(OperationTimeout);

        await EnsureNotDuplicateAsync(resident, timeoutCts.Token).ConfigureAwait(false);

        resident.CreatedAt = Timestamp.GetCurrentTimestamp();
        resident.UpdatedAt = null;

        DocumentReference docRef = await _db.Collection(_collectionName)
            .AddAsync(resident, timeoutCts.Token)
            .ConfigureAwait(false);

        resident.Id = docRef.Id;
        return docRef.Id;
    }

    public async Task UpdateResidentAsync(Resident resident, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(resident);
        if (string.IsNullOrWhiteSpace(resident.Id))
        {
            throw new ArgumentException("Resident ID is required for updating a record.", nameof(resident));
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(OperationTimeout);

        await EnsureNotDuplicateAsync(resident, timeoutCts.Token).ConfigureAwait(false);

        var updates = new Dictionary<string, object>
        {
            ["firstName"] = resident.FirstName,
            ["middleName"] = resident.MiddleName,
            ["lastName"] = resident.LastName,
            ["houseNumber"] = resident.HouseNumber,
            ["houseLetter"] = resident.HouseLetter,
            ["occupancyStatus"] = resident.OccupancyStatus,
            ["updatedAt"] = Timestamp.GetCurrentTimestamp()
        };

        DocumentReference docRef = _db.Collection(_collectionName).Document(resident.Id);
        await docRef.UpdateAsync(updates, cancellationToken: timeoutCts.Token).ConfigureAwait(false);
    }

    private async Task EnsureNotDuplicateAsync(Resident resident, CancellationToken cancellationToken)
    {
        List<Resident> existing = await GetAllResidentsAsync(cancellationToken).ConfigureAwait(false);
        Resident? duplicate = ResidentValidator.FindDuplicate(resident, existing);
        if (duplicate is not null)
        {
            throw new DuplicateResidentException(ResidentValidator.BuildDuplicateMessage(duplicate));
        }
    }

    public async Task DeleteResidentAsync(string residentId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(residentId))
        {
            throw new ArgumentException("Resident ID is required for deleting a record.", nameof(residentId));
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(OperationTimeout);

        DocumentReference docRef = _db.Collection(_collectionName).Document(residentId);
        DocumentSnapshot snapshot = await docRef.GetSnapshotAsync(timeoutCts.Token).ConfigureAwait(false);
        if (!snapshot.Exists)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Resident record no longer exists."));
        }

        await docRef.DeleteAsync(cancellationToken: timeoutCts.Token).ConfigureAwait(false);
    }

    public async Task DeleteResidentsAsync(IReadOnlyCollection<string> residentIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(residentIds);

        List<string> uniqueIds = residentIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (uniqueIds.Count == 0)
        {
            throw new ArgumentException("At least one resident ID is required for bulk deletion.", nameof(residentIds));
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(OperationTimeout);

        // Firestore WriteBatch supports up to 500 operations per commit.
        foreach (string[] chunk in uniqueIds.Chunk(500))
        {
            WriteBatch batch = _db.StartBatch();
            foreach (string id in chunk)
            {
                batch.Delete(_db.Collection(_collectionName).Document(id));
            }

            await batch.CommitAsync(timeoutCts.Token).ConfigureAwait(false);
        }
    }
}
