using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Data;

/// <summary>
/// Contract for census persistence operations.
/// </summary>
public interface ICensusRepository
{
    Task TestConnectionAsync(CancellationToken cancellationToken = default);
    Task<List<Resident>> GetAllResidentsAsync(CancellationToken cancellationToken = default);
    Task<string> AddResidentAsync(Resident resident, CancellationToken cancellationToken = default);
    Task UpdateResidentAsync(Resident resident, CancellationToken cancellationToken = default);
    Task DeleteResidentAsync(string residentId, CancellationToken cancellationToken = default);
    Task DeleteResidentsAsync(IReadOnlyCollection<string> residentIds, CancellationToken cancellationToken = default);
}
