using System.Net.Http;
using System.Text;
using System.Text.Json;
using Grpc.Core;
using Microsoft.Data.SqlClient;
using SimpleCensusSystem.Data;

namespace SimpleCensusSystem.Services;

/// <summary>
/// Translates runtime, SQL Server, Firebase, and file I/O exceptions into user-friendly messages and logs technical details.
/// </summary>
public static class ErrorHandler
{
    public static string LogFilePath => Path.Combine(AppContext.BaseDirectory, "logs", "error.log");

    public static void HandleError(Exception ex, string context, IWin32Window? owner = null)
    {
        LogError(ex, context);
        string message = GetFriendlyMessage(ex);

        if (owner is not null)
        {
            MessageBox.Show(owner, message, "Neighborhood Census System - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            MessageBox.Show(message, "Neighborhood Census System - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static string GetFriendlyMessage(Exception ex)
    {
        ArgumentNullException.ThrowIfNull(ex);

        return ex switch
        {
            SqlConfigurationException sqlConfigEx => sqlConfigEx.Message,
            FirebaseConfigurationException configEx => configEx.Message,
            DuplicateResidentException dupEx => dupEx.Message,
            KeyNotFoundException notFoundEx => notFoundEx.Message,
            SqlException sqlEx => GetFriendlySqlMessage(sqlEx.Number, sqlEx.Message),
            RpcException rpcEx => MapRpcException(rpcEx),
            OperationCanceledException => "The operation timed out while communicating with the database. Please check your connection and try again.",
            HttpRequestException => "A network error occurred while connecting to Firebase. Please verify your internet connection.",
            FileNotFoundException fileEx => $"A required file could not be found: {Path.GetFileName(fileEx.FileName)}",
            UnauthorizedAccessException => "Access was denied when reading or writing a file. Try choosing a different folder such as Documents or Desktop.",
            IOException => "Cannot save or access the file because it may currently be open in Excel or another program. Please close it and try again.",
            JsonException => "The configuration or credentials JSON file is invalid. Please verify its contents and try again.",
            ArgumentException argEx => argEx.Message,
            _ => "An unexpected error occurred. Technical details have been recorded in logs\\error.log."
        };
    }

    public static string GetFriendlySqlMessage(int errorNumber, string rawMessage)
    {
        return errorNumber switch
        {
            -1 or 2 or 53 or 258 or 10060 or 10061 or 11001 =>
                @"Cannot connect to the SQL Server instance. Verify that the SQL Server service (e.g., .\SQLEXPRESS) or LocalDB instance is running and check 'Database Config'.",
            18456 =>
                "SQL Server login failed. Please verify Windows Authentication or your SQL username and password in 'Database Config'.",
            4060 =>
                "Cannot open the configured SQL Server database. Verify the database name and permissions in 'Database Config'.",
            208 =>
                "The census table does not exist in the selected SQL Server database yet. Click 'Refresh' or 'Save & Connect' to initialize it.",
            2627 or 2601 =>
                "A resident with the same details already exists in SQL Server. Duplicate residents are not allowed.",
            _ =>
                $"A SQL Server error occurred while processing your request (Error {errorNumber}). Check logs\\error.log for details."
        };
    }

    public static void LogError(Exception ex, string context)
    {
        try
        {
            string? directory = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var sb = new StringBuilder();
            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Context: {context}");
            sb.AppendLine($"Exception: {ex.GetType().FullName}: {ex.Message}");

            if (ex.InnerException is not null)
            {
                sb.AppendLine($"InnerException: {ex.InnerException.GetType().FullName}: {ex.InnerException.Message}");
            }

            sb.AppendLine(ex.StackTrace ?? "(No stack trace)");
            sb.AppendLine(new string('-', 72));

            File.AppendAllText(LogFilePath, sb.ToString());
        }
        catch
        {
            // Never throw from the logger.
        }
    }

    private static string MapRpcException(RpcException rpcEx)
    {
        if (rpcEx.StatusCode == StatusCode.PermissionDenied &&
            (rpcEx.Status.Detail.Contains("has not been used in project", StringComparison.OrdinalIgnoreCase) ||
             rpcEx.Status.Detail.Contains("it is disabled", StringComparison.OrdinalIgnoreCase) ||
             rpcEx.Status.Detail.Contains("firestore.googleapis.com", StringComparison.OrdinalIgnoreCase)))
        {
            return "Cloud Firestore API is not enabled (or no Firestore database has been created yet) for this Firebase project.\n\n" +
                   "Open Firebase Console -> Build -> Firestore Database -> Create database (or enable Cloud Firestore API in Google Cloud Console), wait 1-2 minutes, and click Refresh.";
        }

        return rpcEx.StatusCode switch
        {
            StatusCode.Unavailable or StatusCode.DeadlineExceeded =>
                "Cannot connect to Firebase Cloud Firestore. Please check your internet connection and click Refresh to try again.",
            StatusCode.PermissionDenied or StatusCode.Unauthenticated =>
                "Access to Firebase Cloud Firestore was denied. Please check your service account credentials and IAM permissions.",
            StatusCode.NotFound =>
                "The selected resident record or Firestore database could not be found. It may have been deleted or the Project ID is incorrect.",
            StatusCode.ResourceExhausted =>
                "Firebase usage quota has been temporarily exceeded. Please wait a moment and try again.",
            StatusCode.FailedPrecondition =>
                "Cloud Firestore is not yet enabled or properly initialized for this Firebase project.",
            _ =>
                "A Firebase database error occurred while processing your request. Please try again."
        };
    }
}
