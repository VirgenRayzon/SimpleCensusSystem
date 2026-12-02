using SimpleCensusSystem.Data;
using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Forms;

/// <summary>
/// Modal dialog that lets the user configure Firebase Cloud Firestore credentials and project ID.
/// </summary>
public partial class FirebaseConfigDialog : Form
{
    public FirebaseSettings UpdatedSettings { get; private set; }

    public FirebaseConfigDialog(FirebaseSettings currentSettings)
    {
        InitializeComponent();

        UpdatedSettings = new FirebaseSettings
        {
            ProjectId = currentSettings.ProjectId,
            DatabaseId = currentSettings.DatabaseId,
            CredentialsPath = currentSettings.CredentialsPath,
            CollectionName = currentSettings.CollectionName
        };

        txtProjectId.Text = UpdatedSettings.ProjectId == "YOUR_FIREBASE_PROJECT_ID"
            ? string.Empty
            : UpdatedSettings.ProjectId;
        txtCredentialsPath.Text = UpdatedSettings.CredentialsPath;
        txtDatabaseId.Text = string.IsNullOrWhiteSpace(UpdatedSettings.DatabaseId) ? "(default)" : UpdatedSettings.DatabaseId;
        txtCollectionName.Text = string.IsNullOrWhiteSpace(UpdatedSettings.CollectionName) ? "residents" : UpdatedSettings.CollectionName;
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

    private void btnSave_Click(object? sender, EventArgs e)
    {
        string credentialsPath = txtCredentialsPath.Text.Trim();
        string projectId = txtProjectId.Text.Trim();
        string databaseId = string.IsNullOrWhiteSpace(txtDatabaseId.Text) ? "(default)" : txtDatabaseId.Text.Trim();
        string collectionName = string.IsNullOrWhiteSpace(txtCollectionName.Text) ? "residents" : txtCollectionName.Text.Trim();

        if (string.IsNullOrWhiteSpace(credentialsPath))
        {
            MessageBox.Show(this, "Please select your Firebase Service Account JSON key file.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCredentialsPath.Focus();
            return;
        }

        string resolvedPath = FirebaseHelper.ResolveCredentialsPath(credentialsPath);
        if (!File.Exists(resolvedPath))
        {
            MessageBox.Show(this, $"The selected JSON key file does not exist:\n{resolvedPath}", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCredentialsPath.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(projectId))
        {
            MessageBox.Show(this, "Please enter your Firebase Project ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtProjectId.Focus();
            return;
        }

        UpdatedSettings = new FirebaseSettings
        {
            ProjectId = projectId,
            DatabaseId = databaseId,
            CredentialsPath = credentialsPath,
            CollectionName = collectionName
        };

        FirebaseHelper.SaveSettings(UpdatedSettings);
        DialogResult = DialogResult.OK;
        Close();
    }
}
