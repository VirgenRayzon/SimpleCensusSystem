using Google.Cloud.Firestore;
using SimpleCensusSystem.Models;
using Xunit;

namespace SimpleCensusSystem.Tests;

public class ResidentModelTests
{
    [Fact]
    public void FormattedHouseNo_IncludesHyphenAndUppercaseLetter_WhenPresent()
    {
        var resident = new Resident
        {
            HouseNumber = 189,
            HouseLetter = "b"
        };

        Assert.Equal("189-B", resident.FormattedHouseNo);
    }

    [Fact]
    public void FormattedHouseNo_OmitsHyphen_WhenLetterIsEmpty()
    {
        var resident = new Resident
        {
            HouseNumber = 204,
            HouseLetter = ""
        };

        Assert.Equal("204", resident.FormattedHouseNo);
    }

    [Fact]
    public void FullName_HandlesMiddleNamePresence()
    {
        var withMiddle = new Resident
        {
            FirstName = "Juan",
            MiddleName = "Dela",
            LastName = "Cruz"
        };

        var withoutMiddle = new Resident
        {
            FirstName = "Ana",
            MiddleName = "",
            LastName = "Reyes"
        };

        Assert.Equal("Cruz, Juan Dela", withMiddle.FullName);
        Assert.Equal("Reyes, Ana", withoutMiddle.FullName);
    }

    [Fact]
    public void FormattedCreatedAt_ReturnsDashWhenUnsetAndFormattedDateWhenSet()
    {
        var unset = new Resident();
        var set = new Resident
        {
            CreatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc))
        };

        Assert.Equal("-", unset.FormattedCreatedAt);
        Assert.NotEqual("-", set.FormattedCreatedAt);
    }

    [Fact]
    public void FormattedUpdatedAt_AndLatestActivityAt_RespectUpdatedAtFallback()
    {
        Timestamp created = Timestamp.FromDateTime(new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));
        Timestamp updated = Timestamp.FromDateTime(new DateTime(2026, 12, 5, 14, 30, 0, DateTimeKind.Utc));

        var unedited = new Resident { CreatedAt = created, UpdatedAt = null };
        var edited = new Resident { CreatedAt = created, UpdatedAt = updated };

        Assert.Equal("-", unedited.FormattedUpdatedAt);
        Assert.Equal(created, unedited.LatestActivityAt);

        Assert.NotEqual("-", edited.FormattedUpdatedAt);
        Assert.Equal(updated, edited.LatestActivityAt);
    }
}
