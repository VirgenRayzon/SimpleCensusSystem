using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Services;

/// <summary>
/// Supported sort fields for the census records view.
/// </summary>
public enum ResidentSortField
{
    HouseNumber,
    Name,
    OccupancyStatus,
    DateRecorded,
    LatestUpdate
}

/// <summary>
/// Sort direction for the census records view.
/// </summary>
public enum ResidentSortDirection
{
    Ascending,
    Descending
}

/// <summary>
/// Filter and sort options applied to the resident collection.
/// </summary>
public sealed class ResidentQueryOptions
{
    public string SearchText { get; init; } = string.Empty;
    public string OccupancyStatus { get; init; } = "All";
    public ResidentSortField SortField { get; init; } = ResidentSortField.HouseNumber;
    public ResidentSortDirection SortDirection { get; init; } = ResidentSortDirection.Ascending;
}

/// <summary>
/// Metadata entry for populating sort dropdowns cleanly.
/// </summary>
public sealed record ResidentSortOption(ResidentSortField Field, string DisplayText)
{
    public override string ToString() => DisplayText;
}

/// <summary>
/// Pure filtering and sorting operations over resident records.
/// </summary>
public static class ResidentQueryService
{
    public static readonly IReadOnlyList<ResidentSortOption> SortOptions =
    [
        new(ResidentSortField.HouseNumber, "House #"),
        new(ResidentSortField.Name, "Name"),
        new(ResidentSortField.OccupancyStatus, "Status"),
        new(ResidentSortField.DateRecorded, "Date Recorded"),
        new(ResidentSortField.LatestUpdate, "Latest Update")
    ];

    public static List<Resident> Apply(IEnumerable<Resident> residents, ResidentQueryOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(residents);
        options ??= new ResidentQueryOptions();

        string search = (options.SearchText ?? string.Empty).Trim();
        string status = string.IsNullOrWhiteSpace(options.OccupancyStatus) ? "All" : options.OccupancyStatus.Trim();

        IEnumerable<Resident> query = residents;

        if (!status.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(r => r.OccupancyStatus.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r =>
                r.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.MiddleName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.LastName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.FormattedHouseNo.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        List<Resident> result = query.ToList();
        result.Sort((left, right) => CompareResidents(left, right, options.SortField, options.SortDirection));
        return result;
    }

    public static string BuildFilterDescription(ResidentQueryOptions? options)
    {
        options ??= new ResidentQueryOptions();

        string status = string.IsNullOrWhiteSpace(options.OccupancyStatus) ? "All" : options.OccupancyStatus.Trim();
        string search = (options.SearchText ?? string.Empty).Trim();
        string sortLabel = SortOptions.FirstOrDefault(o => o.Field == options.SortField)?.DisplayText ?? "House #";
        string dirLabel = options.SortDirection == ResidentSortDirection.Descending ? "Desc" : "Asc";

        var parts = new List<string>();
        if (!status.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            parts.Add($"Status = {status}");
        }

        if (!string.IsNullOrEmpty(search))
        {
            parts.Add($"Search = \"{search}\"");
        }

        string filterPart = parts.Count == 0 ? "All Records" : string.Join(", ", parts);
        return $"{filterPart} | Sort = {sortLabel} ({dirLabel})";
    }

    private static int CompareResidents(
        Resident left,
        Resident right,
        ResidentSortField field,
        ResidentSortDirection direction)
    {
        int cmp = field switch
        {
            ResidentSortField.Name => CompareByNameThenHouse(left, right),
            ResidentSortField.OccupancyStatus => CompareByStatusThenHouse(left, right),
            ResidentSortField.DateRecorded => CompareByCreatedAtThenHouse(left, right),
            ResidentSortField.LatestUpdate => CompareByLatestUpdateThenHouse(left, right),
            _ => CompareByHouseThenName(left, right)
        };

        return direction == ResidentSortDirection.Descending ? -cmp : cmp;
    }

    private static int CompareByHouseThenName(Resident left, Resident right)
    {
        int cmp = CompareHouse(left, right);
        return cmp != 0 ? cmp : CompareName(left, right);
    }

    private static int CompareByNameThenHouse(Resident left, Resident right)
    {
        int cmp = CompareName(left, right);
        return cmp != 0 ? cmp : CompareHouse(left, right);
    }

    private static int CompareByStatusThenHouse(Resident left, Resident right)
    {
        int cmp = StringComparer.OrdinalIgnoreCase.Compare(left.OccupancyStatus, right.OccupancyStatus);
        if (cmp != 0)
        {
            return cmp;
        }

        return CompareByHouseThenName(left, right);
    }

    private static int CompareByCreatedAtThenHouse(Resident left, Resident right)
    {
        int cmp = left.CreatedAt.CompareTo(right.CreatedAt);
        return cmp != 0 ? cmp : CompareByHouseThenName(left, right);
    }

    private static int CompareByLatestUpdateThenHouse(Resident left, Resident right)
    {
        int cmp = left.LatestActivityAt.CompareTo(right.LatestActivityAt);
        if (cmp != 0)
        {
            return cmp;
        }

        bool leftHasUpdate = left.UpdatedAt is not null && left.UpdatedAt.Value != default;
        bool rightHasUpdate = right.UpdatedAt is not null && right.UpdatedAt.Value != default;
        cmp = leftHasUpdate.CompareTo(rightHasUpdate);
        return cmp != 0 ? cmp : CompareByHouseThenName(left, right);
    }

    private static int CompareHouse(Resident left, Resident right)
    {
        int cmp = left.HouseNumber.CompareTo(right.HouseNumber);
        if (cmp != 0)
        {
            return cmp;
        }

        return StringComparer.OrdinalIgnoreCase.Compare(
            left.HouseLetter ?? string.Empty,
            right.HouseLetter ?? string.Empty);
    }

    private static int CompareName(Resident left, Resident right)
    {
        int cmp = StringComparer.OrdinalIgnoreCase.Compare(left.LastName, right.LastName);
        if (cmp != 0)
        {
            return cmp;
        }

        cmp = StringComparer.OrdinalIgnoreCase.Compare(left.FirstName, right.FirstName);
        if (cmp != 0)
        {
            return cmp;
        }

        return StringComparer.OrdinalIgnoreCase.Compare(left.MiddleName ?? string.Empty, right.MiddleName ?? string.Empty);
    }
}
