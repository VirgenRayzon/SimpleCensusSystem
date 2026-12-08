using Microsoft.Data.SqlClient;
using SimpleCensusSystem.Data;
using SimpleCensusSystem.Models;
using Xunit;

namespace SimpleCensusSystem.Tests;

public class SqlServerHelperTests
{
    [Theory]
    [InlineData(@".\SQLEXPRESS")]
    [InlineData(@"(localdb)\MSSQLLocalDB")]
    public void BuildConnectionString_SupportsSqlExpressAndLocalDbWithIntegratedSecurity(string server)
    {
        var settings = new SqlServerSettings
        {
            Server = server,
            Database = "SimpleCensusDb",
            TableName = "Residents",
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            ConnectTimeoutSeconds = 12
        };

        string connStr = SqlServerHelper.BuildConnectionString(settings);
        var builder = new SqlConnectionStringBuilder(connStr);

        Assert.Equal(server, builder.DataSource);
        Assert.Equal("SimpleCensusDb", builder.InitialCatalog);
        Assert.True(builder.IntegratedSecurity);
        Assert.True(builder.TrustServerCertificate);
        Assert.Equal(SqlConnectionEncryptOption.Optional, builder.Encrypt);
        Assert.Equal(12, builder.ConnectTimeout);
    }

    [Fact]
    public void BuildConnectionString_UsesSqlCredentialsAndDatabaseOverride_WhenConfigured()
    {
        var settings = new SqlServerSettings
        {
            Server = @".\SQLEXPRESS",
            Database = "SimpleCensusDb",
            TableName = "Residents",
            IntegratedSecurity = false,
            Username = "census_user",
            Password = "secret",
            TrustServerCertificate = false
        };

        string connStr = SqlServerHelper.BuildConnectionString(settings, "master");
        var builder = new SqlConnectionStringBuilder(connStr);

        Assert.Equal("master", builder.InitialCatalog);
        Assert.False(builder.IntegratedSecurity);
        Assert.Equal("census_user", builder.UserID);
        Assert.Equal("secret", builder.Password);
        Assert.False(builder.TrustServerCertificate);
    }

    [Theory]
    [InlineData("", "SimpleCensusDb", "Residents", true, "")]
    [InlineData(@".\SQLEXPRESS", "", "Residents", true, "")]
    [InlineData(@".\SQLEXPRESS", "SimpleCensusDb;DROP TABLE Residents", "Residents", true, "")]
    [InlineData(@".\SQLEXPRESS", "SimpleCensusDb", "123Invalid", true, "")]
    [InlineData(@".\SQLEXPRESS", "SimpleCensusDb", "Residents", false, "")]
    public void ValidateSettings_InvalidInputs_ThrowsSqlConfigurationException(
        string server,
        string database,
        string tableName,
        bool integratedSecurity,
        string username)
    {
        var settings = new SqlServerSettings
        {
            Server = server,
            Database = database,
            TableName = tableName,
            IntegratedSecurity = integratedSecurity,
            Username = username
        };

        Assert.Throws<SqlConfigurationException>(() => SqlServerHelper.ValidateSettings(settings));
    }
}

