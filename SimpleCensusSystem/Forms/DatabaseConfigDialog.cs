using SimpleCensusSystem.Data;
using SimpleCensusSystem.Models;
using SimpleCensusSystem.Services;

namespace SimpleCensusSystem.Forms;

/// <summary>
/// Modal dialog that lets the user choose and configure SQL Server (SQLEXPRESS / LocalDB) or Firebase Cloud Firestore.
/// </summary>
public partial class DatabaseConfigDialog : Form
{
    private const string SqlServerDisplayLabel = @"SQL Server (.\SQLEXPRESS / LocalDB)";
    private const string FirebaseDisplayLabel = "Firebase Cloud Firestore";

    public AppSettings UpdatedSettings { get; private set; }

    public DatabaseConfigDialog(AppSettings currentSettings)
    {
        InitializeComponent();

        UpdatedSettings = AppSettingsStore.Normalize(currentSettings);

        cmbProvider.Items.Clear();
        cmbProvider.Items.Add(SqlServerDisplayLabel);
        cmbProvider.Items.Add(FirebaseDisplayLabel);
        cmbProvider.SelectedIndex = UpdatedSettings.DatabaseProvider == DatabaseProviders.Firebase ? 1 : 0;

        cmbSqlServer.Text = UpdatedSettings.SqlServer.Server;
        txtSqlDatabase.Text = UpdatedSettings.SqlServer.Database;
        txtSqlTable.Text = UpdatedSettings.SqlServer.TableName;
        chkIntegratedSecurity.Checked = UpdatedSettings.SqlServer.IntegratedSecurity;
        txtSqlUser.Text = UpdatedSettings.SqlServer.Username;
        txtSqlPassword.Text = UpdatedSettings.SqlServer.Password;
        chkTrustServerCert.Checked = UpdatedSettings.SqlServer.TrustServerCertificate;

        txtProjectId.Text = UpdatedSettings.Firebase.ProjectId == "YOUR_FIREBASE_PROJECT_ID"
            ? string.Empty
            : UpdatedSettings.Firebase.ProjectId;
        txtCredentialsPath.Text = UpdatedSettings.Firebase.CredentialsPath;
        txtDatabaseId.Text = UpdatedSettings.Firebase.DatabaseId;
        txtCollectionName.Text = UpdatedSettings.Firebase.CollectionName;

        UpdateProviderPanels();
        UpdateSqlAuthInputs();
    }

    private string SelectedProvider =>
        cmbProvider.SelectedIndex == 1
            ? DatabaseProviders.Firebase
            : DatabaseProviders.SqlServer;

    private void cmbProvider_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateProviderPanels();
    }

    private void chkIntegratedSecurity_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateSqlAuthInputs();
    }

    private void UpdateProviderPanels()
    {
        bool isFirebase = SelectedProvider == DatabaseProviders.Firebase;
        pnlSqlConfig.Visible = !isFirebase;
        pnlFirebaseConfig.Visible = isFirebase;
    }

    private void UpdateSqlAuthInputs()
    {
        bool useSqlAuth = !chkIntegratedSecurity.Checked;
        txtSqlUser.Enabled = useSqlAuth;
        txtSqlPassword.Enabled = useSqlAuth;
    }

    private void btnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select Firebase Service Account JSON Key",
            Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        txtCredentialsPath.Text = dialog.FileName;

        string? detectedProjectId = FirebaseHelper.TryExtractProjectIdFromKeyFile(dialog.FileName);
        if (!string.IsNullOrWhiteSpace(detectedProjectId))
        {
            txtProjectId.Text = detectedProjectId;
        }
    }

    private async void btnTestConnection_Click(object? sender, EventArgs e)
    {
        if (!TryBuildSettingsFromInputs(out AppSettings? candidate) || candidate is null)
        {
            return;
        }

        SetTestingState(true);
        try
        {
            if (candidate.DatabaseProvider == DatabaseProviders.Firebase)
            {
                var db = await FirebaseHelper.CreateFirestoreDbAsync(candidate.Firebase);
                var repo = new CensusRepository(db, candidate.Firebase.CollectionName);
                await repo.TestConnectionAsync();

                MessageBox.Show(
                    this,
                    $"Successfully connected to Firebase Cloud Firestore project '{candidate.Firebase.ProjectId}'.",
                    "Connection Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                var repo = new SqlCensusRepository(candidate.SqlServer);
                await repo.TestConnectionAsync();

                MessageBox.Show(
                    this,
                    $"Successfully connected to SQL Server '{candidate.SqlServer.Server}' (database '{candidate.SqlServer.Database}', table '{candidate.SqlServer.TableName}').",
                    "Connection Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            ErrorHandler.HandleError(ex, "Test Database Connection", this);
        }
        finally
        {
            SetTestingState(false);
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (!TryBuildSettingsFromInputs(out AppSettings? candidate) || candidate is null)
        {
            return;
        }

        UpdatedSettings = candidate;
        AppSettingsStore.Save(UpdatedSettings);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void SetTestingState(bool isTesting)
    {
        btnTestConnection.Enabled = !isTesting;
        btnSave.Enabled = !isTesting;
        btnCancel.Enabled = !isTesting;
        cmbProvider.Enabled = !isTesting;
        Cursor = isTesting ? Cursors.WaitCursor : Cursors.Default;
    }

    private bool TryBuildSettingsFromInputs(out AppSettings? candidate)
    {
        candidate = null;

        string selectedProvider = SelectedProvider;
        var sqlSettings = new SqlServerSettings
        {
            Server = cmbSqlServer.Text.Trim(),
            Database = txtSqlDatabase.Text.Trim(),
            TableName = txtSqlTable.Text.Trim(),
            IntegratedSecurity = chkIntegratedSecurity.Checked,
            Username = txtSqlUser.Text.Trim(),
            Password = txtSqlPassword.Text,
            TrustServerCertificate = chkTrustServerCert.Checked,
            ConnectTimeoutSeconds = UpdatedSettings.SqlServer.ConnectTimeoutSeconds
        };

        var firebaseSettings = new FirebaseSettings
        {
            ProjectId = string.IsNullOrWhiteSpace(txtProjectId.Text)
                ? UpdatedSettings.Firebase.ProjectId
                : txtProjectId.Text.Trim(),
            DatabaseId = string.IsNullOrWhiteSpace(txtDatabaseId.Text) ? "(default)" : txtDatabaseId.Text.Trim(),
            CredentialsPath = txtCredentialsPath.Text.Trim(),
            CollectionName = string.IsNullOrWhiteSpace(txtCollectionName.Text) ? "residents" : txtCollectionName.Text.Trim()
        };

        if (selectedProvider == DatabaseProviders.SqlServer)
        {
            try
            {
                SqlServerHelper.ValidateSettings(sqlSettings);
            }
            catch (SqlConfigurationException ex)
            {
                MessageBox.Show(this, ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSqlServer.Focus();
                return false;
            }
        }
        else
        {
            string credentialsPath = txtCredentialsPath.Text.Trim();
            string projectId = txtProjectId.Text.Trim();

            if (string.IsNullOrWhiteSpace(credentialsPath))
            {
                MessageBox.Show(this, "Please select your Firebase Service Account JSON key file.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCredentialsPath.Focus();
                return false;
            }

            string resolvedPath = FirebaseHelper.ResolveCredentialsPath(credentialsPath);
            if (!File.Exists(resolvedPath))
            {
                MessageBox.Show(this, $"The selected JSON key file does not exist:\n{resolvedPath}", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCredentialsPath.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(projectId))
            {
                MessageBox.Show(this, "Please enter your Firebase Project ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProjectId.Focus();
                return false;
            }

            firebaseSettings.ProjectId = projectId;
        }

        candidate = new AppSettings
        {
            DatabaseProvider = selectedProvider,
            SqlServer = sqlSettings,
            Firebase = firebaseSettings
        };

        return true;
    }
}

