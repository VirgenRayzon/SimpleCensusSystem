using Google.Cloud.Firestore;
using SimpleCensusSystem.Models;
using SimpleCensusSystem.Services;
using Xunit;

namespace SimpleCensusSystem.Tests;

public class ResidentQueryServiceTests
{
    private static List<Resident> BuildSampleResidents()
    {
        return new List<Resident>
        {
            new()
            {
                Id = "1",
                FirstName = "Juan",
                MiddleName = "Dela",
                LastName = "Cruz",
                HouseNumber = 100,
                HouseLetter = "",
                OccupancyStatus = "Owner",
                CreatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc)),
                UpdatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc))
            },
            new()
            {
                Id = "2",
                FirstName = "Ana",
                MiddleName = "",
                LastName = "Reyes",
                HouseNumber = 20,
                HouseLetter = "B",
                OccupancyStatus = "Renter",
                CreatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 3, 9, 0, 0, DateTimeKind.Utc)),
                UpdatedAt = null
            },
            new()
            {
                Id = "3",
                FirstName = "Mark",
                MiddleName = "",
                LastName = "Alvarez",
                HouseNumber = 20,
                HouseLetter = "A",
                OccupancyStatus = "Sharer",
                CreatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc)),
                UpdatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 4, 15, 0, 0, DateTimeKind.Utc))
            },
            new()
            {
                Id = "4",
                FirstName = "Bea",
                MiddleName = "",
                LastName = "Santos",
                HouseNumber = 9,
                HouseLetter = "",
                OccupancyStatus = "Owner",
                CreatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 5, 11, 0, 0, DateTimeKind.Utc)),
                UpdatedAt = null
            }
        };
    }

    [Fact]
    public void Apply_FiltersByStatusAndSearchText()
    {
        List<Resident> residents = BuildSampleResidents();

        List<Resident> ownersNamedCruz = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            OccupancyStatus = "Owner",
            SearchText = "cruz"
        });

        Assert.Single(ownersNamedCruz);
        Assert.Equal("1", ownersNamedCruz[0].Id);

        List<Resident> house20 = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            OccupancyStatus = "All",
            SearchText = "20-"
        });

        Assert.Equal(2, house20.Count);
        Assert.Equal(new[] { "3", "2" }, house20.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void Apply_SortsByHouseNumberNaturally_AscendingAndDescending()
    {
        List<Resident> residents = BuildSampleResidents();

        List<Resident> asc = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            SortField = ResidentSortField.HouseNumber,
            SortDirection = ResidentSortDirection.Ascending
        });

        Assert.Equal(new[] { "4", "3", "2", "1" }, asc.Select(r => r.Id).ToArray());

        List<Resident> desc = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            SortField = ResidentSortField.HouseNumber,
            SortDirection = ResidentSortDirection.Descending
        });

        Assert.Equal(new[] { "1", "2", "3", "4" }, desc.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void Apply_SortsByName_AscendingAndDescending()
    {
        List<Resident> residents = BuildSampleResidents();

        List<Resident> asc = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            SortField = ResidentSortField.Name,
            SortDirection = ResidentSortDirection.Ascending
        });

        Assert.Equal(new[] { "3", "1", "2", "4" }, asc.Select(r => r.Id).ToArray());

        List<Resident> desc = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            SortField = ResidentSortField.Name,
            SortDirection = ResidentSortDirection.Descending
        });

        Assert.Equal(new[] { "4", "2", "1", "3" }, desc.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void Apply_SortsByStatus_DateRecorded_AndLatestUpdate()
    {
        List<Resident> residents = BuildSampleResidents();

        List<Resident> byStatus = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            SortField = ResidentSortField.OccupancyStatus,
            SortDirection = ResidentSortDirection.Ascending
        });
        Assert.Equal(new[] { "4", "1", "2", "3" }, byStatus.Select(r => r.Id).ToArray());

        List<Resident> byCreatedDesc = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            SortField = ResidentSortField.DateRecorded,
            SortDirection = ResidentSortDirection.Descending
        });
        Assert.Equal(new[] { "4", "2", "3", "1" }, byCreatedDesc.Select(r => r.Id).ToArray());

        // Latest activity timestamps:
        // Id 1: Updated Dec 6, Id 4: Created Dec 5, Id 3: Updated Dec 4, Id 2: Created Dec 3
        List<Resident> byLatestUpdateDesc = ResidentQueryService.Apply(residents, new ResidentQueryOptions
        {
            SortField = ResidentSortField.LatestUpdate,
            SortDirection = ResidentSortDirection.Descending
        });
        Assert.Equal(new[] { "1", "4", "3", "2" }, byLatestUpdateDesc.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void BuildFilterDescription_IncludesStatusSearchAndSort()
    {
        string defaultDesc = ResidentQueryService.BuildFilterDescription(new ResidentQueryOptions());
        Assert.Equal("All Records | Sort = House # (Asc)", defaultDesc);

        string customDesc = ResidentQueryService.BuildFilterDescription(new ResidentQueryOptions
        {
            OccupancyStatus = "Renter",
            SearchText = "Ana",
            SortField = ResidentSortField.LatestUpdate,
            SortDirection = ResidentSortDirection.Descending
        });
        Assert.Equal("Status = Renter, Search = \"Ana\" | Sort = Latest Update (Desc)", customDesc);
    }
}
