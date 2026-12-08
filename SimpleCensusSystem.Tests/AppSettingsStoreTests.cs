using SimpleCensusSystem.Data;
using SimpleCensusSystem.Models;
using Xunit;

namespace SimpleCensusSystem.Tests;

public class AppSettingsStoreTests
{
    [Theory]
    [InlineData(null, DatabaseProviders.SqlServer)]
    [InlineData("", DatabaseProviders.SqlServer)]
    [InlineData("SqlServer", DatabaseProviders.SqlServer)]
    [InlineData("LocalDB", DatabaseProviders.SqlServer)]
    [InlineData("SqlLocalDB", DatabaseProviders.SqlServer)]
    [InlineData("Firebase", DatabaseProviders.Firebase)]
    [InlineData("firebase", DatabaseProviders.Firebase)]
    public void DatabaseProviders_Normalize_MapsExpectedProvider(string? input, string expected)
    {
        Assert.Equal(expected, DatabaseProviders.Normalize(input));
    }

    [Fact]
    public void SaveAndLoad_PreservesBothSqlServerAndFirebaseSettings()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"census_settings_{Guid.NewGuid():N}.json");
        try
        {
            var settings = new AppSettings
            {
                DatabaseProvider = DatabaseProviders.SqlServer,
                SqlServer = new SqlServerSettings
                {
                    Server = @"(localdb)\MSSQLLocalDB",
                    Database = "TestCensusDb",
                    TableName = "TestResidents",
                    IntegratedSecurity = true,
                    TrustServerCertificate = true,
                    ConnectTimeoutSeconds = 15
                },
                Firebase = new FirebaseSettings
                {
                    ProjectId = "test-project",
                    DatabaseId = "(default)",
                    CredentialsPath = "firebase-key.json",
                    CollectionName = "residents"
                }
            };

            AppSettingsStore.Save(settings, tempFile);
            AppSettings loaded = AppSettingsStore.Load(tempFile);

            Assert.Equal(DatabaseProviders.SqlServer, loaded.DatabaseProvider);
            Assert.Equal(@"(localdb)\MSSQLLocalDB", loaded.SqlServer.Server);
            Assert.Equal("TestCensusDb", loaded.SqlServer.Database);
            Assert.Equal("TestResidents", loaded.SqlServer.TableName);
            Assert.Equal(15, loaded.SqlServer.ConnectTimeoutSeconds);
            Assert.Equal("test-project", loaded.Firebase.ProjectId);
            Assert.Equal("residents", loaded.Firebase.CollectionName);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }
}

