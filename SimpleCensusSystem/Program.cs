using SimpleCensusSystem.Forms;
using SimpleCensusSystem.Services;

namespace SimpleCensusSystem;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        Application.ThreadException += (_, e) =>
            ErrorHandler.HandleError(e.Exception, "UI Thread Unhandled Exception");

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                ErrorHandler.LogError(ex, "AppDomain Unhandled Exception");
                MessageBox.Show(
                    ErrorHandler.GetFriendlyMessage(ex),
                    "Neighborhood Census System - Unexpected Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        };

        Application.Run(new MainForm());
    }
}
