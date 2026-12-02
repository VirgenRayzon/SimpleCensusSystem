using System.Text.RegularExpressions;
using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Services;

/// <summary>
/// Input fields collected from the census form before validation.
/// </summary>
public sealed class ResidentInput
{
    public string? FirstName { get; init; }
    public string? MiddleName { get; init; }
    public string? LastName { get; init; }
    public string? HouseNumberText { get; init; }
    public string? HouseLetter { get; init; }
    public string? OccupancyStatus { get; init; }
}

/// <summary>
/// Outcome of resident input validation, containing field errors and a sanitized Resident if valid.
/// </summary>
public sealed class ValidationResult
{
    public Dictionary<string, string> Errors { get; } = new(StringComparer.Ordinal);
    public bool IsValid => Errors.Count == 0;
    public Resident? SanitizedResident { get; internal set; }
}

/// <summary>
/// Centralized input validation and normalization rules for resident records.
/// </summary>
public static class ResidentValidator
{
    public const int MaxNameLength = 100;

    public static readonly string[] AllowedOccupancyStatuses = { "Owner", "Renter", "Sharer" };

    private static readonly Regex NameRegex = new(@"^[A-Za-z\u00C0-\u024F\s\-'.]+$", RegexOptions.Compiled);
    private static readonly Regex HouseNumberRegex = new(@"^[1-9][0-9]{0,5}$", RegexOptions.Compiled);
    private static readonly Regex HouseLetterRegex = new(@"^[A-Za-z]$", RegexOptions.Compiled);
    private static readonly Regex MultiSpaceRegex = new(@"\s{2,}", RegexOptions.Compiled);

    public static ValidationResult Validate(ResidentInput input, string? existingId = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        var result = new ValidationResult();

        string firstName = NormalizeSpaces(input.FirstName);
        string middleName = NormalizeSpaces(input.MiddleName);
        string lastName = NormalizeSpaces(input.LastName);
        string houseNumberText = (input.HouseNumberText ?? string.Empty).Trim();
        string houseLetter = (input.HouseLetter ?? string.Empty).Trim().ToUpperInvariant();
        string rawStatus = (input.OccupancyStatus ?? string.Empty).Trim();

        ValidateName(firstName, "FirstName", "First name", isRequired: true, result.Errors);
        ValidateName(middleName, "MiddleName", "Middle name", isRequired: false, result.Errors);
        ValidateName(lastName, "LastName", "Last name", isRequired: true, result.Errors);

        int houseNumber = 0;
        if (string.IsNullOrEmpty(houseNumberText))
        {
            result.Errors["HouseNumber"] = "House number is required (e.g., 189).";
        }
        else if (!HouseNumberRegex.IsMatch(houseNumberText) || !int.TryParse(houseNumberText, out houseNumber) || houseNumber <= 0)
        {
            result.Errors["HouseNumber"] = "House number must be a positive whole number without leading zeros (1 - 999999).";
        }

        if (!string.IsNullOrEmpty(houseLetter) && !HouseLetterRegex.IsMatch(houseLetter))
        {
            result.Errors["HouseLetter"] = "House letter must be a single letter from A to Z (e.g., B).";
        }

        string? matchedStatus = AllowedOccupancyStatuses.FirstOrDefault(
            status => status.Equals(rawStatus, StringComparison.OrdinalIgnoreCase));

        if (matchedStatus is null)
        {
            result.Errors["OccupancyStatus"] = "Please select a valid occupancy status (Owner, Renter, or Sharer).";
        }

        if (result.IsValid)
        {
            result.SanitizedResident = new Resident
            {
                Id = existingId ?? string.Empty,
                FirstName = firstName,
                MiddleName = middleName,
                LastName = lastName,
                HouseNumber = houseNumber,
                HouseLetter = houseLetter,
                OccupancyStatus = matchedStatus!
            };
        }

        return result;
    }

    public static string NormalizeSpaces(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return MultiSpaceRegex.Replace(value.Trim(), " ");
    }

    public static bool IsAllowedNameCharacter(char c)
    {
        return char.IsLetter(c) || c is ' ' or '-' or '\'' or '.';
    }

    /// <summary>
    /// Finds an existing resident with the same normalized full name (First + Middle + Last, case-insensitive),
    /// excluding the candidate's own ID when editing.
    /// </summary>
    public static Resident? FindDuplicate(Resident candidate, IEnumerable<Resident> existingResidents)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(existingResidents);

        string candidateFirst = NormalizeSpaces(candidate.FirstName);
        string candidateMiddle = NormalizeSpaces(candidate.MiddleName);
        string candidateLast = NormalizeSpaces(candidate.LastName);

        return existingResidents.FirstOrDefault(existing =>
            (string.IsNullOrWhiteSpace(candidate.Id) ||
             !string.Equals(existing.Id, candidate.Id, StringComparison.Ordinal)) &&
            string.Equals(NormalizeSpaces(existing.FirstName), candidateFirst, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(NormalizeSpaces(existing.MiddleName), candidateMiddle, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(NormalizeSpaces(existing.LastName), candidateLast, StringComparison.OrdinalIgnoreCase));
    }

    public static string BuildDuplicateMessage(Resident existing)
    {
        ArgumentNullException.ThrowIfNull(existing);
        return $"Resident '{existing.FullName}' is already registered (House {existing.FormattedHouseNo}, {existing.OccupancyStatus}). Duplicate residents are not allowed.";
    }

    private static void ValidateName(
        string value,
        string fieldKey,
        string displayName,
        bool isRequired,
        IDictionary<string, string> errors)
    {
        if (string.IsNullOrEmpty(value))
        {
            if (isRequired)
            {
                errors[fieldKey] = $"{displayName} is required.";
            }

            return;
        }

        if (value.Length > MaxNameLength)
        {
            errors[fieldKey] = $"{displayName} must not exceed {MaxNameLength} characters.";
            return;
        }

        if (!NameRegex.IsMatch(value))
        {
            errors[fieldKey] = $"{displayName} can only contain letters, spaces, hyphens (-), apostrophes ('), and periods (.).";
        }
    }
}
