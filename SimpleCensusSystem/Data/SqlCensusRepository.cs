using System.Data;
using System.Globalization;
using Google.Cloud.Firestore;
using Microsoft.Data.SqlClient;
using SimpleCensusSystem.Models;
using SimpleCensusSystem.Services;

namespace SimpleCensusSystem.Data;

/// <summary>
/// Performs async CRUD operations against a SQL Server / LocalDB residents table.
/// </summary>
public sealed class SqlCensusRepository : ICensusRepository
{
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromSeconds(15);

    private readonly SqlServerSettings _settings;
    private readonly string _connectionString;
    private readonly string _escapedTableName;

    public SqlCensusRepository(SqlServerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        SqlServerHelper.ValidateSettings(settings);
        _settings = settings;
        _connectionString = SqlServerHelper.BuildConnectionString(settings);
        _escapedTableName = SqlServerHelper.EscapeIdentifier(settings.TableName);
    }

    public async Task TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        using var timeoutCts = CreateTimeoutCts(cancellationToken);

        await SqlServerHelper.EnsureDatabaseAndTableAsync(_settings, timeoutCts.Token).ConfigureAwait(false);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(timeoutCts.Token).ConfigureAwait(false);

        string sql = $"SELECT TOP (1) 1 FROM [dbo].{_escapedTableName};";
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteScalarAsync(timeoutCts.Token).ConfigureAwait(false);
    }

    public async Task<List<Resident>> GetAllResidentsAsync(CancellationToken cancellationToken = default)
    {
        using var timeoutCts = CreateTimeoutCts(cancellationToken);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(timeoutCts.Token).ConfigureAwait(false);

        string sql = $@"
SELECT
    [Id],
    [FirstName],
    [MiddleName],
    [LastName],
    [HouseNumber],
    [HouseLetter],
    [OccupancyStatus],
    [CreatedAtUtc],
    [UpdatedAtUtc]
FROM [dbo].{_escapedTableName};";

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(timeoutCts.Token).ConfigureAwait(false);

        var residents = new List<Resident>();
        while (await reader.ReadAsync(timeoutCts.Token).ConfigureAwait(false))
        {
            DateTime createdUtc = DateTime.SpecifyKind(reader.GetDateTime(7), DateTimeKind.Utc);
            Timestamp? updatedAt = reader.IsDBNull(8)
                ? null
                : Timestamp.FromDateTime(DateTime.SpecifyKind(reader.GetDateTime(8), DateTimeKind.Utc));

            residents.Add(new Resident
            {
                Id = reader.GetInt32(0).ToString(CultureInfo.InvariantCulture),
                FirstName = reader.GetString(1),
                MiddleName = reader.GetString(2),
                LastName = reader.GetString(3),
                HouseNumber = reader.GetInt32(4),
                HouseLetter = reader.GetString(5),
                OccupancyStatus = reader.GetString(6),
                CreatedAt = Timestamp.FromDateTime(createdUtc),
                UpdatedAt = updatedAt
            });
        }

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

        using var timeoutCts = CreateTimeoutCts(cancellationToken);

        await EnsureNotDuplicateAsync(resident, timeoutCts.Token).ConfigureAwait(false);

        DateTime utcNow = DateTime.UtcNow;
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(timeoutCts.Token).ConfigureAwait(false);

        string sql = $@"
INSERT INTO [dbo].{_escapedTableName}
    ([FirstName], [MiddleName], [LastName], [HouseNumber], [HouseLetter], [OccupancyStatus], [CreatedAtUtc], [UpdatedAtUtc])
OUTPUT INSERTED.[Id]
VALUES
    (@firstName, @middleName, @lastName, @houseNumber, @houseLetter, @occupancyStatus, @createdAtUtc, NULL);";

        await using var command = new SqlCommand(sql, connection);
        AddResidentParameters(command, resident);
        command.Parameters.Add("@createdAtUtc", SqlDbType.DateTime2).Value = utcNow;

        object? scalar = await command.ExecuteScalarAsync(timeoutCts.Token).ConfigureAwait(false);
        int insertedId = Convert.ToInt32(scalar, CultureInfo.InvariantCulture);

        resident.Id = insertedId.ToString(CultureInfo.InvariantCulture);
        resident.CreatedAt = Timestamp.FromDateTime(utcNow);
        resident.UpdatedAt = null;
        return resident.Id;
    }

    public async Task UpdateResidentAsync(Resident resident, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(resident);

        int id = ParseResidentId(resident.Id, "updating");

        using var timeoutCts = CreateTimeoutCts(cancellationToken);

        await EnsureNotDuplicateAsync(resident, timeoutCts.Token).ConfigureAwait(false);

        DateTime utcNow = DateTime.UtcNow;
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(timeoutCts.Token).ConfigureAwait(false);

        string sql = $@"
UPDATE [dbo].{_escapedTableName}
SET
    [FirstName] = @firstName,
    [MiddleName] = @middleName,
    [LastName] = @lastName,
    [HouseNumber] = @houseNumber,
    [HouseLetter] = @houseLetter,
    [OccupancyStatus] = @occupancyStatus,
    [UpdatedAtUtc] = @updatedAtUtc
WHERE [Id] = @id;";

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        AddResidentParameters(command, resident);
        command.Parameters.Add("@updatedAtUtc", SqlDbType.DateTime2).Value = utcNow;

        int rowsAffected = await command.ExecuteNonQueryAsync(timeoutCts.Token).ConfigureAwait(false);
        if (rowsAffected == 0)
        {
            throw new KeyNotFoundException("Resident record no longer exists.");
        }

        resident.UpdatedAt = Timestamp.FromDateTime(utcNow);
    }

    public async Task DeleteResidentAsync(string residentId, CancellationToken cancellationToken = default)
    {
        int id = ParseResidentId(residentId, "deleting");

        using var timeoutCts = CreateTimeoutCts(cancellationToken);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(timeoutCts.Token).ConfigureAwait(false);

        string sql = $"DELETE FROM [dbo].{_escapedTableName} WHERE [Id] = @id;";
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        int rowsAffected = await command.ExecuteNonQueryAsync(timeoutCts.Token).ConfigureAwait(false);
        if (rowsAffected == 0)
        {
            throw new KeyNotFoundException("Resident record no longer exists.");
        }
    }

    public async Task DeleteResidentsAsync(IReadOnlyCollection<string> residentIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(residentIds);

        List<int> parsedIds = residentIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.Ordinal)
            .Select(id => ParseResidentId(id, "deleting"))
            .ToList();

        if (parsedIds.Count == 0)
        {
            throw new ArgumentException("At least one resident ID is required for bulk deletion.", nameof(residentIds));
        }

        using var timeoutCts = CreateTimeoutCts(cancellationToken);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(timeoutCts.Token).ConfigureAwait(false);

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(timeoutCts.Token).ConfigureAwait(false);
        int totalDeleted = 0;

        // Keep parameter count well below SQL Server's 2,100 parameter limit.
        foreach (int[] chunk in parsedIds.Chunk(500))
        {
            var paramNames = new string[chunk.Length];
            await using var command = new SqlCommand { Connection = connection, Transaction = transaction };

            for (int i = 0; i < chunk.Length; i++)
            {
                string paramName = $"@id{i}";
                paramNames[i] = paramName;
                command.Parameters.Add(paramName, SqlDbType.Int).Value = chunk[i];
            }

            command.CommandText = $"DELETE FROM [dbo].{_escapedTableName} WHERE [Id] IN ({string.Join(", ", paramNames)});";
            totalDeleted += await command.ExecuteNonQueryAsync(timeoutCts.Token).ConfigureAwait(false);
        }

        await transaction.CommitAsync(timeoutCts.Token).ConfigureAwait(false);

        if (totalDeleted == 0)
        {
            throw new KeyNotFoundException("The selected resident records no longer exist.");
        }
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

    private static void AddResidentParameters(SqlCommand command, Resident resident)
    {
        command.Parameters.Add("@firstName", SqlDbType.NVarChar, 100).Value = resident.FirstName;
        command.Parameters.Add("@middleName", SqlDbType.NVarChar, 100).Value = resident.MiddleName ?? string.Empty;
        command.Parameters.Add("@lastName", SqlDbType.NVarChar, 100).Value = resident.LastName;
        command.Parameters.Add("@houseNumber", SqlDbType.Int).Value = resident.HouseNumber;
        command.Parameters.Add("@houseLetter", SqlDbType.NVarChar, 1).Value = resident.HouseLetter ?? string.Empty;
        command.Parameters.Add("@occupancyStatus", SqlDbType.NVarChar, 20).Value = resident.OccupancyStatus;
    }

    private static int ParseResidentId(string? residentId, string action)
    {
        if (string.IsNullOrWhiteSpace(residentId))
        {
            throw new ArgumentException($"Resident ID is required for {action} a record.", nameof(residentId));
        }

        if (!int.TryParse(residentId, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
        {
            throw new ArgumentException($"Resident ID '{residentId}' is invalid for SQL Server.", nameof(residentId));
        }

        return id;
    }

    private static CancellationTokenSource CreateTimeoutCts(CancellationToken cancellationToken)
    {
        var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(OperationTimeout);
        return timeoutCts;
    }
}

