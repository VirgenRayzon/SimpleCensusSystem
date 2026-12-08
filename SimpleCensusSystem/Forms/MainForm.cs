using System.Diagnostics;
using SimpleCensusSystem.Data;
using SimpleCensusSystem.Models;
using SimpleCensusSystem.Services;

namespace SimpleCensusSystem.Forms;

/// <summary>
/// Main application window for managing census records across SQL Server / LocalDB or Firebase Cloud Firestore, with Excel exports.
/// </summary>
public partial class MainForm : Form
{
    private ICensusRepository? _repository;
    private AppSettings _appSettings = new();
    private List<Resident> _allResidents = new();
    private List<Resident> _filteredResidents = new();
    private string? _selectedResidentId;
    private Resident? _selectedResident;
    private bool _isBusy;
    private bool _isConnected;

    public MainForm()
    {
        InitializeComponent();
        InitializeDropdowns();
        UpdateHousePreview();
        UpdateActionButtons();
    }

    private void InitializeDropdowns()
    {
        cmbOccupancyStatus.Items.Clear();
        cmbOccupancyStatus.Items.AddRange(ResidentValidator.AllowedOccupancyStatuses);
        cmbOccupancyStatus.SelectedIndex = -1;

        cmbFilterStatus.Items.Clear();
        cmbFilterStatus.Items.Add("All");
        cmbFilterStatus.Items.AddRange(ResidentValidator.AllowedOccupancyStatuses);
        cmbFilterStatus.SelectedIndex = 0;
    }

    private string ActiveProviderLabel =>
        _appSettings.DatabaseProvider == DatabaseProviders.Firebase ? "Firebase" : "SQL Server";

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        await InitializeDatabaseAndLoadAsync(promptConfigIfMissing: true);
    }

    private async Task InitializeDatabaseAndLoadAsync(bool promptConfigIfMissing)
    {
        _appSettings = AppSettingsStore.Load();
        string providerLabel = ActiveProviderLabel;

        SetBusyState(true, $"Connecting to {providerLabel}...");
        UpdateConnectionBadge($"{providerLabel}: Connecting...", Color.FromArgb(71, 85, 105));

        try
        {
            ICensusRepository repo;
            string connectedBadgeText;

            if (_appSettings.DatabaseProvider == DatabaseProviders.Firebase)
            {
                var db = await FirebaseHelper.CreateFirestoreDbAsync(_appSettings.Firebase);
                repo = new CensusRepository(db, _appSettings.Firebase.CollectionName);
                connectedBadgeText = $"Firebase: Connected ({_appSettings.Firebase.ProjectId})";
            }
            else
            {
                repo = new SqlCensusRepository(_appSettings.SqlServer);
                connectedBadgeText = $"SQL Server: Connected ({_appSettings.SqlServer.Server} / {_appSettings.SqlServer.Database})";
            }

            await repo.TestConnectionAsync();

            _repository = repo;
            _isConnected = true;
            UpdateConnectionBadge(connectedBadgeText, Color.FromArgb(22, 163, 74));

            await LoadResidentsInternalAsync();
        }
        catch (Exception configEx) when (configEx is FirebaseConfigurationException or SqlConfigurationException)
        {
            _repository = null;
            _isConnected = false;
            UpdateConnectionBadge($"{providerLabel}: Not Configured", Color.FromArgb(217, 119, 6));
            lblActionStatus.Text = $"Configure {providerLabel} settings to start saving records.";
            ErrorHandler.LogError(configEx, $"{providerLabel} Startup Configuration");

            if (promptConfigIfMissing)
            {
                DialogResult choice = MessageBox.Show(
                    this,
                    $"{configEx.Message}\n\nWould you like to open Database Configuration now?",
                    "Database Setup Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (choice == DialogResult.Yes)
                {
                    SetBusyState(false, lblActionStatus.Text);
                    await OpenDatabaseConfigAsync();
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            _repository = null;
            _isConnected = false;
            UpdateConnectionBadge($"{providerLabel}: Offline", Color.FromArgb(220, 38, 38));
            lblActionStatus.Text = $"Unable to connect to {providerLabel}. Click Refresh to retry.";
            ErrorHandler.HandleError(ex, $"{providerLabel} Initialization", this);
        }
        finally
        {
            SetBusyState(false, lblActionStatus.Text);
        }
    }

    private async Task LoadResidentsInternalAsync()
    {
        if (_repository is null)
        {
            return;
        }

        lblActionStatus.Text = $"Loading census records from {ActiveProviderLabel}...";
        _allResidents = await _repository.GetAllResidentsAsync();
        ApplyFilterAndBindGrid();
        UpdateSummaryCounts();
        lblActionStatus.Text = $"Loaded {_allResidents.Count} resident(s).";
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        if (_isBusy || !EnsureConnected())
        {
            return;
        }

        ValidationResult validation = ValidateFormInputs();
        if (!validation.IsValid || validation.SanitizedResident is null)
        {
            return;
        }

        SetBusyState(true, $"Adding resident to {ActiveProviderLabel}...");
        try
        {
            await _repository!.AddResidentAsync(validation.SanitizedResident);
            ClearForm();
            await LoadResidentsInternalAsync();
            lblActionStatus.Text = $"Added '{validation.SanitizedResident.FullName}' (House {validation.SanitizedResident.FormattedHouseNo}).";
        }
        catch (Exception ex)
        {
            ErrorHandler.HandleError(ex, "Add Resident", this);
            lblActionStatus.Text = "Failed to add resident.";
        }
        finally
        {
            SetBusyState(false, lblActionStatus.Text);
        }
    }

    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (_isBusy || !EnsureConnected())
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_selectedResidentId))
        {
            MessageBox.Show(this, "Please select a resident from the table to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ValidationResult validation = ValidateFormInputs(_selectedResidentId);
        if (!validation.IsValid || validation.SanitizedResident is null)
        {
            return;
        }

        SetBusyState(true, $"Updating resident in {ActiveProviderLabel}...");
        try
        {
            await _repository!.UpdateResidentAsync(validation.SanitizedResident);
            ClearForm();
            await LoadResidentsInternalAsync();
            lblActionStatus.Text = $"Updated '{validation.SanitizedResident.FullName}' (House {validation.SanitizedResident.FormattedHouseNo}).";
        }
        catch (Exception ex)
        {
            ErrorHandler.HandleError(ex, "Update Resident", this);
            lblActionStatus.Text = "Failed to update resident.";
        }
        finally
        {
            SetBusyState(false, lblActionStatus.Text);
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_isBusy || !EnsureConnected())
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_selectedResidentId) || _selectedResident is null)
        {
            MessageBox.Show(this, "Please select a resident from the table to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            this,
            $"Are you sure you want to permanently delete this census record?\n\nResident: {_selectedResident.FullName}\nHouse No.: {_selectedResident.FormattedHouseNo}\nStatus: {_selectedResident.OccupancyStatus}",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        string deletedSummary = $"{_selectedResident.FullName} ({_selectedResident.FormattedHouseNo})";
        SetBusyState(true, $"Deleting resident from {ActiveProviderLabel}...");
        try
        {
            await _repository!.DeleteResidentAsync(_selectedResidentId);
            ClearForm();
            await LoadResidentsInternalAsync();
            lblActionStatus.Text = $"Deleted '{deletedSummary}'.";
        }
        catch (Exception ex)
        {
            ErrorHandler.HandleError(ex, "Delete Resident", this);
            lblActionStatus.Text = "Failed to delete resident.";
        }
        finally
        {
            SetBusyState(false, lblActionStatus.Text);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearForm();
        lblActionStatus.Text = "Form cleared. Ready to add a new resident.";
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        if (_isBusy)
        {
            return;
        }

        if (!_isConnected || _repository is null)
        {
            await InitializeDatabaseAndLoadAsync(promptConfigIfMissing: true);
            return;
        }

        SetBusyState(true, "Refreshing census records...");
        try
        {
            await LoadResidentsInternalAsync();
        }
        catch (Exception ex)
        {
            _isConnected = false;
            UpdateConnectionBadge($"{ActiveProviderLabel}: Offline", Color.FromArgb(220, 38, 38));
            ErrorHandler.HandleError(ex, "Refresh Residents", this);
            lblActionStatus.Text = "Failed to refresh census records.";
        }
        finally
        {
            SetBusyState(false, lblActionStatus.Text);
        }
    }

    private async void btnExportExcel_Click(object? sender, EventArgs e)
    {
        if (_isBusy)
        {
            return;
        }

        if (_filteredResidents.Count == 0)
        {
            MessageBox.Show(
                this,
                "There are no census records to export.",
                "Export to Excel",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Title = "Export Census Records to Excel",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"Census_Records_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
            AddExtension = true,
            OverwritePrompt = true
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        List<Resident> snapshot = _filteredResidents.ToList();
        string filterLabel = BuildFilterDescription();
        string targetPath = saveDialog.FileName;

        SetBusyState(true, "Generating Excel workbook...");
        try
        {
            await Task.Run(() => ExcelExporter.ExportResidents(snapshot, targetPath, filterLabel));
            lblActionStatus.Text = $"Exported {snapshot.Count} record(s) to {Path.GetFileName(targetPath)}.";

            DialogResult openPrompt = MessageBox.Show(
                this,
                $"Successfully exported {snapshot.Count} record(s) to:\n{targetPath}\n\nWould you like to open the Excel file now?",
                "Export Successful",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (openPrompt == DialogResult.Yes)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(targetPath) { UseShellExecute = true });
                }
                catch (Exception openEx)
                {
                    ErrorHandler.HandleError(openEx, "Open Exported Excel File", this);
                }
            }
        }
        catch (Exception ex)
        {
            ErrorHandler.HandleError(ex, "Export to Excel", this);
            lblActionStatus.Text = "Excel export failed.";
        }
        finally
        {
            SetBusyState(false, lblActionStatus.Text);
        }
    }

    private async void btnDatabaseConfig_Click(object? sender, EventArgs e)
    {
        if (_isBusy)
        {
            return;
        }

        await OpenDatabaseConfigAsync();
    }

    private async Task OpenDatabaseConfigAsync()
    {
        AppSettings current = AppSettingsStore.Load();
        using var dialog = new DatabaseConfigDialog(current);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await InitializeDatabaseAndLoadAsync(promptConfigIfMissing: false);
        }
    }

    private void dgvCensus_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvCensus.Rows.Count)
        {
            return;
        }

        if (dgvCensus.Rows[e.RowIndex].DataBoundItem is not Resident selected)
        {
            return;
        }

        PopulateFormFromResident(selected);
    }

    private void FilterCriteria_Changed(object? sender, EventArgs e)
    {
        ApplyFilterAndBindGrid();
    }

    private void InputField_TextChanged(object? sender, EventArgs e)
    {
        if (sender is Control control)
        {
            errProvider.SetError(control, string.Empty);
            inputHintToolTip.Hide(control);
        }
    }

    private void HouseInput_TextChanged(object? sender, EventArgs e)
    {
        if (sender is Control control)
        {
            errProvider.SetError(control, string.Empty);
            inputHintToolTip.Hide(control);
        }

        UpdateHousePreview();
    }

    private void NameField_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !ResidentValidator.IsAllowedNameCharacter(e.KeyChar))
        {
            e.Handled = true;
            ShowFieldInputHint(sender, "This field only accepts letters (plus spaces, -, ', .).");
        }
    }

    private void txtHouseNumber_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
            ShowFieldInputHint(sender, "House No. only accepts numbers (0-9).");
        }
    }

    private void txtHouseLetter_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !(e.KeyChar is >= 'A' and <= 'Z' or >= 'a' and <= 'z'))
        {
            e.Handled = true;
            ShowFieldInputHint(sender, "House Letter only accepts letters (A-Z).");
        }
    }

    private void ShowFieldInputHint(object? sender, string message)
    {
        lblActionStatus.Text = message;

        if (sender is Control control)
        {
            errProvider.SetError(control, message);
            inputHintToolTip.Show(message, control, 0, control.Height + 4, 2500);
        }
    }

    private ValidationResult ValidateFormInputs(string? existingId = null)
    {
        ClearValidationErrors();

        var input = new ResidentInput
        {
            FirstName = txtFirstName.Text,
            MiddleName = txtMiddleName.Text,
            LastName = txtLastName.Text,
            HouseNumberText = txtHouseNumber.Text,
            HouseLetter = txtHouseLetter.Text,
            OccupancyStatus = cmbOccupancyStatus.SelectedItem?.ToString()
        };

        ValidationResult result = ResidentValidator.Validate(input, existingId);
        if (result.IsValid && result.SanitizedResident is not null)
        {
            Resident? duplicate = ResidentValidator.FindDuplicate(result.SanitizedResident, _allResidents);
            if (duplicate is not null)
            {
                string duplicateMessage = ResidentValidator.BuildDuplicateMessage(duplicate);
                result.Errors["Duplicate"] = duplicateMessage;
                result.SanitizedResident = null;
                errProvider.SetError(txtFirstName, duplicateMessage);
                errProvider.SetError(txtLastName, duplicateMessage);
                txtFirstName.Focus();
                lblActionStatus.Text = "Duplicate resident blocked.";

                MessageBox.Show(
                    this,
                    duplicateMessage,
                    "Duplicate Resident",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return result;
            }

            return result;
        }

        Control? firstInvalidControl = null;

        void AttachError(string key, Control control)
        {
            if (result.Errors.TryGetValue(key, out string? errorMessage))
            {
                errProvider.SetError(control, errorMessage);
                firstInvalidControl ??= control;
            }
        }

        AttachError("FirstName", txtFirstName);
        AttachError("MiddleName", txtMiddleName);
        AttachError("LastName", txtLastName);
        AttachError("HouseNumber", txtHouseNumber);
        AttachError("HouseLetter", txtHouseLetter);
        AttachError("OccupancyStatus", cmbOccupancyStatus);

        firstInvalidControl?.Focus();
        lblActionStatus.Text = "Please fix the highlighted validation errors.";

        string summary = string.Join(Environment.NewLine + "• ", result.Errors.Values);
        MessageBox.Show(
            this,
            "Please correct the following input errors:\n\n• " + summary,
            "Input Validation",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        return result;
    }

    private void PopulateFormFromResident(Resident resident)
    {
        ClearValidationErrors();

        _selectedResidentId = resident.Id;
        _selectedResident = resident;

        txtFirstName.Text = resident.FirstName;
        txtMiddleName.Text = resident.MiddleName;
        txtLastName.Text = resident.LastName;
        txtHouseNumber.Text = resident.HouseNumber > 0 ? resident.HouseNumber.ToString() : string.Empty;
        txtHouseLetter.Text = resident.HouseLetter;

        int statusIndex = cmbOccupancyStatus.FindStringExact(resident.OccupancyStatus);
        cmbOccupancyStatus.SelectedIndex = statusIndex;

        UpdateHousePreview();
        UpdateModeBadge(isEditing: true);
        UpdateActionButtons();
        lblActionStatus.Text = $"Selected '{resident.FullName}' (House {resident.FormattedHouseNo}) for editing.";
    }

    private void ClearForm()
    {
        _selectedResidentId = null;
        _selectedResident = null;

        txtFirstName.Clear();
        txtMiddleName.Clear();
        txtLastName.Clear();
        txtHouseNumber.Clear();
        txtHouseLetter.Clear();
        cmbOccupancyStatus.SelectedIndex = -1;

        ClearValidationErrors();
        dgvCensus.ClearSelection();
        UpdateHousePreview();
        UpdateModeBadge(isEditing: false);
        UpdateActionButtons();
        txtFirstName.Focus();
    }

    private void ClearValidationErrors()
    {
        errProvider.SetError(txtFirstName, string.Empty);
        errProvider.SetError(txtMiddleName, string.Empty);
        errProvider.SetError(txtLastName, string.Empty);
        errProvider.SetError(txtHouseNumber, string.Empty);
        errProvider.SetError(txtHouseLetter, string.Empty);
        errProvider.SetError(cmbOccupancyStatus, string.Empty);
    }

    private void ApplyFilterAndBindGrid()
    {
        string search = txtSearch.Text.Trim();
        string selectedStatus = cmbFilterStatus.SelectedItem?.ToString() ?? "All";

        IEnumerable<Resident> query = _allResidents;

        if (!selectedStatus.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(r => r.OccupancyStatus.Equals(selectedStatus, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r =>
                r.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.MiddleName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.LastName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.FormattedHouseNo.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        _filteredResidents = query.ToList();

        dgvCensus.DataSource = null;
        dgvCensus.DataSource = _filteredResidents;
        dgvCensus.ClearSelection();
    }

    private void UpdateSummaryCounts()
    {
        int total = _allResidents.Count;
        int owners = _allResidents.Count(r => r.OccupancyStatus.Equals("Owner", StringComparison.OrdinalIgnoreCase));
        int renters = _allResidents.Count(r => r.OccupancyStatus.Equals("Renter", StringComparison.OrdinalIgnoreCase));
        int sharers = _allResidents.Count(r => r.OccupancyStatus.Equals("Sharer", StringComparison.OrdinalIgnoreCase));

        lblSummaryStats.Text = $"Total: {total}   |   Owners: {owners}   |   Renters: {renters}   |   Sharers: {sharers}";
    }

    private void UpdateHousePreview()
    {
        string num = txtHouseNumber.Text.Trim();
        string letter = txtHouseLetter.Text.Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(num))
        {
            lblHousePreview.Text = "Preview: -";
        }
        else if (string.IsNullOrEmpty(letter))
        {
            lblHousePreview.Text = $"Preview: {num}";
        }
        else
        {
            lblHousePreview.Text = $"Preview: {num}-{letter}";
        }
    }

    private void UpdateModeBadge(bool isEditing)
    {
        if (isEditing)
        {
            lblModeBadge.Text = "Mode: Edit Selected Resident";
            lblModeBadge.BackColor = Color.FromArgb(254, 243, 199);
            lblModeBadge.ForeColor = Color.FromArgb(146, 64, 14);
        }
        else
        {
            lblModeBadge.Text = "Mode: Add Resident";
            lblModeBadge.BackColor = Color.FromArgb(219, 234, 254);
            lblModeBadge.ForeColor = Color.FromArgb(30, 64, 175);
        }
    }

    private void SetBusyState(bool isBusy, string? statusText)
    {
        _isBusy = isBusy;
        pbLoading.Visible = isBusy;
        lblActionStatus.Text = statusText ?? string.Empty;
        Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;
        UpdateActionButtons();
    }

    private void UpdateActionButtons()
    {
        bool canOperate = !_isBusy && _isConnected;
        bool hasSelection = !string.IsNullOrWhiteSpace(_selectedResidentId);

        btnAdd.Enabled = canOperate;
        btnUpdate.Enabled = canOperate && hasSelection;
        btnDelete.Enabled = canOperate && hasSelection;
        btnClear.Enabled = !_isBusy;
        btnRefresh.Enabled = !_isBusy;
        btnExportExcel.Enabled = !_isBusy;
        btnDatabaseConfig.Enabled = !_isBusy;
    }

    private void UpdateConnectionBadge(string text, Color color)
    {
        lblConnectionStatus.Text = text;
        lblConnectionStatus.ForeColor = color;
    }

    private bool EnsureConnected()
    {
        if (_isConnected && _repository is not null)
        {
            return true;
        }

        MessageBox.Show(
            this,
            $"{ActiveProviderLabel} is not connected yet.\nPlease check your settings via 'Database Config' or click 'Refresh' to reconnect.",
            "Not Connected",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        return false;
    }

    private string BuildFilterDescription()
    {
        string status = cmbFilterStatus.SelectedItem?.ToString() ?? "All";
        string search = txtSearch.Text.Trim();

        if (status == "All" && string.IsNullOrEmpty(search))
        {
            return "All Records";
        }

        if (string.IsNullOrEmpty(search))
        {
            return $"Status = {status}";
        }

        return $"Status = {status}, Search = \"{search}\"";
    }
}
