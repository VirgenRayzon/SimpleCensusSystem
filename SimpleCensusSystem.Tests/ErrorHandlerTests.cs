using Grpc.Core;
using SimpleCensusSystem.Data;
using SimpleCensusSystem.Services;
using Xunit;

namespace SimpleCensusSystem.Tests;

public class ErrorHandlerTests
{
    [Fact]
    public void GetFriendlyMessage_MapsFirebaseAndFileExceptions()
    {
        var configEx = new FirebaseConfigurationException("Missing config.");
        var dupEx = new DuplicateResidentException("Resident already registered.");
        var unavailableEx = new RpcException(new Status(StatusCode.Unavailable, "offline"));
        var permissionEx = new RpcException(new Status(StatusCode.PermissionDenied, "denied"));
        var apiDisabledEx = new RpcException(new Status(StatusCode.PermissionDenied, "Cloud Firestore API has not been used in project census-f691f before or it is disabled."));
        var notFoundEx = new RpcException(new Status(StatusCode.NotFound, "missing"));
        var ioEx = new IOException("Locked by Excel");
        var accessEx = new UnauthorizedAccessException("Denied");

        Assert.Equal("Missing config.", ErrorHandler.GetFriendlyMessage(configEx));
        Assert.Equal("Resident already registered.", ErrorHandler.GetFriendlyMessage(dupEx));
        Assert.Contains("internet connection", ErrorHandler.GetFriendlyMessage(unavailableEx), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("denied", ErrorHandler.GetFriendlyMessage(permissionEx), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Cloud Firestore API is not enabled", ErrorHandler.GetFriendlyMessage(apiDisabledEx), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("not be found", ErrorHandler.GetFriendlyMessage(notFoundEx), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Excel", ErrorHandler.GetFriendlyMessage(ioEx), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Access was denied", ErrorHandler.GetFriendlyMessage(accessEx), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void LogError_WritesEntryToErrorLogFile()
    {
        var testEx = new InvalidOperationException("Test error log entry");
        ErrorHandler.LogError(testEx, "UnitTestContext");

        Assert.True(File.Exists(ErrorHandler.LogFilePath));
        string contents = File.ReadAllText(ErrorHandler.LogFilePath);
        Assert.Contains("UnitTestContext", contents);
        Assert.Contains("Test error log entry", contents);
    }
}
