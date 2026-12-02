using SimpleCensusSystem.Models;
using SimpleCensusSystem.Services;
using Xunit;

namespace SimpleCensusSystem.Tests;

public class ResidentValidatorTests
{
    [Fact]
    public void Validate_ValidFullInput_ReturnsSanitizedResident()
    {
        var input = new ResidentInput
        {
            FirstName = "  Juan   Carlo ",
            MiddleName = " Dela ",
            LastName = " Cruz-O'Connor ",
            HouseNumberText = "189",
            HouseLetter = "b",
            OccupancyStatus = "owner"
        };

        ValidationResult result = ResidentValidator.Validate(input, existingId: "doc-123");

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
        Assert.NotNull(result.SanitizedResident);
        Assert.Equal("doc-123", result.SanitizedResident!.Id);
        Assert.Equal("Juan Carlo", result.SanitizedResident.FirstName);
        Assert.Equal("Dela", result.SanitizedResident.MiddleName);
        Assert.Equal("Cruz-O'Connor", result.SanitizedResident.LastName);
        Assert.Equal(189, result.SanitizedResident.HouseNumber);
        Assert.Equal("B", result.SanitizedResident.HouseLetter);
        Assert.Equal("Owner", result.SanitizedResident.OccupancyStatus);
        Assert.Equal("189-B", result.SanitizedResident.FormattedHouseNo);
    }

    [Fact]
    public void Validate_OptionalFieldsBlank_Succeeds()
    {
        var input = new ResidentInput
        {
            FirstName = "Maria",
            MiddleName = "   ",
            LastName = "Santos",
            HouseNumberText = "204",
            HouseLetter = "",
            OccupancyStatus = "Renter"
        };

        ValidationResult result = ResidentValidator.Validate(input);

        Assert.True(result.IsValid);
        Assert.NotNull(result.SanitizedResident);
        Assert.Equal(string.Empty, result.SanitizedResident!.MiddleName);
        Assert.Equal(string.Empty, result.SanitizedResident.HouseLetter);
        Assert.Equal("204", result.SanitizedResident.FormattedHouseNo);
        Assert.Equal("Santos, Maria", result.SanitizedResident.FullName);
    }

    [Fact]
    public void Validate_MissingRequiredFields_ReturnsAllExpectedErrors()
    {
        var input = new ResidentInput
        {
            FirstName = "",
            MiddleName = "",
            LastName = "  ",
            HouseNumberText = "",
            HouseLetter = "",
            OccupancyStatus = null
        };

        ValidationResult result = ResidentValidator.Validate(input);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.ContainsKey("FirstName"));
        Assert.True(result.Errors.ContainsKey("LastName"));
        Assert.True(result.Errors.ContainsKey("HouseNumber"));
        Assert.True(result.Errors.ContainsKey("OccupancyStatus"));
        Assert.False(result.Errors.ContainsKey("MiddleName"));
        Assert.False(result.Errors.ContainsKey("HouseLetter"));
        Assert.Null(result.SanitizedResident);
    }

    [Theory]
    [InlineData("Juan123")]
    [InlineData("Ana@Home")]
    public void Validate_InvalidNameCharacters_Fails(string invalidFirstName)
    {
        var input = new ResidentInput
        {
            FirstName = invalidFirstName,
            LastName = "Reyes",
            HouseNumberText = "12",
            OccupancyStatus = "Sharer"
        };

        ValidationResult result = ResidentValidator.Validate(input);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.ContainsKey("FirstName"));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("0189")]
    [InlineData("189B")]
    [InlineData("abc")]
    public void Validate_InvalidHouseNumber_Fails(string invalidHouseNumber)
    {
        var input = new ResidentInput
        {
            FirstName = "Mark",
            LastName = "Lim",
            HouseNumberText = invalidHouseNumber,
            OccupancyStatus = "Owner"
        };

        ValidationResult result = ResidentValidator.Validate(input);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.ContainsKey("HouseNumber"));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("AB")]
    [InlineData("-")]
    public void Validate_InvalidHouseLetter_Fails(string invalidHouseLetter)
    {
        var input = new ResidentInput
        {
            FirstName = "Mark",
            LastName = "Lim",
            HouseNumberText = "189",
            HouseLetter = invalidHouseLetter,
            OccupancyStatus = "Owner"
        };

        ValidationResult result = ResidentValidator.Validate(input);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.ContainsKey("HouseLetter"));
    }

    [Fact]
    public void Validate_InvalidOccupancyStatus_Fails()
    {
        var input = new ResidentInput
        {
            FirstName = "Mark",
            LastName = "Lim",
            HouseNumberText = "189",
            OccupancyStatus = "Tenant"
        };

        ValidationResult result = ResidentValidator.Validate(input);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.ContainsKey("OccupancyStatus"));
    }

    [Fact]
    public void FindDuplicate_MatchesSameResidentCaseInsensitively_AndExcludesOwnIdOnEdit()
    {
        var existing = new List<Resident>
        {
            new()
            {
                Id = "doc-1",
                FirstName = "Rayzon",
                MiddleName = "Zenarosa",
                LastName = "Virgen",
                HouseNumber = 189,
                OccupancyStatus = "Owner"
            }
        };

        var newDuplicate = new Resident
        {
            Id = "",
            FirstName = "  rayzon ",
            MiddleName = "ZENAROSA",
            LastName = "virgen",
            HouseNumber = 200,
            OccupancyStatus = "Renter"
        };

        var editingSelf = new Resident
        {
            Id = "doc-1",
            FirstName = "Rayzon",
            MiddleName = "Zenarosa",
            LastName = "Virgen",
            HouseNumber = 189,
            HouseLetter = "B",
            OccupancyStatus = "Renter"
        };

        Resident? foundForNew = ResidentValidator.FindDuplicate(newDuplicate, existing);
        Resident? foundForSelfEdit = ResidentValidator.FindDuplicate(editingSelf, existing);

        Assert.NotNull(foundForNew);
        Assert.Equal("doc-1", foundForNew!.Id);
        Assert.Null(foundForSelfEdit);
    }

    [Theory]
    [InlineData('A', true)]
    [InlineData('z', true)]
    [InlineData('-', true)]
    [InlineData('\'', true)]
    [InlineData('.', true)]
    [InlineData(' ', true)]
    [InlineData('5', false)]
    [InlineData('@', false)]
    public void IsAllowedNameCharacter_ValidatesExpectedCharacters(char ch, bool expected)
    {
        Assert.Equal(expected, ResidentValidator.IsAllowedNameCharacter(ch));
    }
}
