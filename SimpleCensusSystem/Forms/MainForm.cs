using System.Diagnostics;
using System.Drawing.Drawing2D;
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
    private readonly HashSet<string> _checkedResidentIds = new(StringComparer.Ordinal);
    private readonly Dictionary<DataGridViewColumn, ResidentSortField> _columnSortMap = new();

    private string? _selectedResidentId;
    private Resident? _selectedResident;
    private ResidentSortField _sortField = ResidentSortField.HouseNumber;
    private ResidentSortDirection _sortDirection = ResidentSortDirection.Ascending;

    private bool _isBusy;
    private bool _isConnected;
    private bool _isPopulatingForm;
    private bool _suppressQueryRefresh;

    public MainForm()
    {
        InitializeComponent();
        InitializeColumnSortMap();
        InitializeDropdowns();
        InitializeToolTips();
        UpdateHousePreview();
        UpdateModeState();
        UpdateSortDirectionButton();
        UpdateRecordsCountLabel();
    }

    private void InitializeColumnSortMap()
    {
        _columnSortMap[colFullName] = ResidentSortField.Name;
        _columnSortMap[colHouseNo] = ResidentSortField.HouseNumber;
        _columnSortMap[colOccupancyStatus] = ResidentSortField.OccupancyStatus;
        _columnSortMap[colCreatedAt] = ResidentSortField.DateRecorded;
        _columnSortMap[colUpdatedAt] = ResidentSortField.LatestUpdate;
    }

    private void InitializeDropdowns()
    {
        _suppressQueryRefresh = true;
        try
        {
            cmbOccupancyStatus.Items.Clear();
            cmbOccupancyStatus.Items.AddRange(ResidentValidator.AllowedOccupancyStatuses);
            cmbOccupancyStatus.SelectedIndex = -1;

            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.Add("All");
            cmbFilterStatus.Items.AddRange(ResidentValidator.AllowedOccupancyStatuses);
            cmbFilterStatus.SelectedIndex = 0;

            cmbSortBy.Items.Clear();
            foreach (ResidentSortOption option in ResidentQueryService.SortOptions)
            {
                cmbSortBy.Items.Add(option);
            }
            cmbSortBy.SelectedIndex = 0;
        }
        finally
        {
            _suppressQueryRefresh = false;
        }
    }

    private void InitializeToolTips()
    {
        uiToolTip.SetToolTip(btnDelete, "Delete selected resident(s)");
        uiToolTip.SetToolTip(btnSortDirection, "Toggle sort direction (Ascending / Descending)");
    }

    private string ActiveProviderLabel =>
        _appSettings.DatabaseProvider == DatabaseProviders.Firebase ? "Firebase" : "SQL Server";

    private bool IsEditingMode => !string.IsNullOrWhiteSpace(_selectedResidentId);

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

        var existingIds = _allResidents.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
        _checkedResidentIds.RemoveWhere(id => !existingIds.Contains(id));

        if (!string.IsNullOrWhiteSpace(_selectedResidentId) && !existingIds.Contains(_selectedResidentId))
        {
            ClearForm();
        }

        ApplyFilterAndBindGrid();
        UpdateSummaryCounts();
        lblActionStatus.Text = $"Loaded {_allResidents.Count} resident(s).";
    }

    private async void btnPrimaryAction_Click(object? sender, EventArgs e)
    {
        if (_isBusy || !EnsureConnected())
        {
            return;
        }

        if (IsEditingMode)
        {
            await UpdateSelectedResidentAsync();
        }
        else
        {
            await AddNewResidentAsync();
        }
    }

    private async Task AddNewResidentAsync()
    {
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

    private async Task UpdateSelectedResidentAsync()
    {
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

        List<Resident> targets = GetDeleteTargets();
        if (targets.Count == 0)
        {
            MessageBox.Show(
                this,
                "Please check one or more residents (or select a resident row) to delete.",
                "No Selection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        string confirmMessage = BuildDeleteConfirmationMessage(targets);
        DialogResult confirm = MessageBox.Show(
            this,
            confirmMessage,
            targets.Count == 1 ? "Confirm Delete" : $"Confirm Bulk Delete ({targets.Count})",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        List<string> idsToDelete = targets.Select(r => r.Id).ToList();
        string statusMessage = targets.Count == 1
            ? $"Deleted '{targets[0].FullName} ({targets[0].FormattedHouseNo})'."
            : $"Deleted {targets.Count} resident record(s).";

        SetBusyState(true, $"Deleting {targets.Count} resident(s) from {ActiveProviderLabel}...");
        try
        {
            if (idsToDelete.Count == 1)
            {
                await _repository!.DeleteResidentAsync(idsToDelete[0]);
            }
            else
            {
                await _repository!.DeleteResidentsAsync(idsToDelete);
            }

            foreach (string id in idsToDelete)
            {
                _checkedResidentIds.Remove(id);
            }

            if (_selectedResidentId is not null && idsToDelete.Contains(_selectedResidentId, StringComparer.Ordinal))
            {
                ClearForm();
            }

            await LoadResidentsInternalAsync();
            lblActionStatus.Text = statusMessage;
        }
        catch (Exception ex)
        {
            ErrorHandler.HandleError(ex, "Delete Resident", this);
            lblActionStatus.Text = "Failed to delete resident(s).";
        }
        finally
        {
            SetBusyState(false, lblActionStatus.Text);
        }
    }

    private List<Resident> GetDeleteTargets()
    {
        if (_checkedResidentIds.Count > 0)
        {
            return _allResidents
                .Where(r => _checkedResidentIds.Contains(r.Id))
                .ToList();
        }

        if (_selectedResident is not null && !string.IsNullOrWhiteSpace(_selectedResidentId))
        {
            return new List<Resident> { _selectedResident };
        }

        return new List<Resident>();
    }

    private static string BuildDeleteConfirmationMessage(IReadOnlyList<Resident> targets)
    {
        if (targets.Count == 1)
        {
            Resident single = targets[0];
            return $"Are you sure you want to permanently delete this census record?\n\nResident: {single.FullName}\nHouse No.: {single.FormattedHouseNo}\nStatus: {single.OccupancyStatus}";
        }

        const int maxPreview = 5;
        IEnumerable<string> previewLines = targets
            .Take(maxPreview)
            .Select(r => $"• {r.FullName} (House {r.FormattedHouseNo})");

        string preview = string.Join(Environment.NewLine, previewLines);
        if (targets.Count > maxPreview)
        {
            preview += $"{Environment.NewLine}• ...and {targets.Count - maxPreview} more";
        }

        return $"Are you sure you want to permanently delete {targets.Count} selected census records?\n\n{preview}";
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
        string filterLabel = ResidentQueryService.BuildFilterDescription(BuildCurrentQueryOptions());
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

        if (dgvCensus.Rows[e.RowIndex].DataBoundItem is not Resident clicked)
        {
            return;
        }

        if (e.ColumnIndex == colSelect.Index)
        {
            bool isNowChecked = !_checkedResidentIds.Contains(clicked.Id);
            if (isNowChecked)
            {
                _checkedResidentIds.Add(clicked.Id);
            }
            else
            {
                _checkedResidentIds.Remove(clicked.Id);
            }

            dgvCensus.Rows[e.RowIndex].Cells[colSelect.Index].Value = isNowChecked;
            dgvCensus.InvalidateCell(colSelect.Index, -1);
            UpdateRecordsCountLabel();
            UpdateActionButtons();
            return;
        }

        PopulateFormFromResident(clicked);
    }

    private void dgvCensus_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvCensus.Columns.Count)
        {
            return;
        }

        if (e.ColumnIndex == colSelect.Index)
        {
            ToggleSelectAllVisible();
            return;
        }

        DataGridViewColumn clickedColumn = dgvCensus.Columns[e.ColumnIndex];
        if (!_columnSortMap.TryGetValue(clickedColumn, out ResidentSortField clickedField))
        {
            return;
        }

        if (_sortField == clickedField)
        {
            _sortDirection = _sortDirection == ResidentSortDirection.Ascending
                ? ResidentSortDirection.Descending
                : ResidentSortDirection.Ascending;
        }
        else
        {
            _sortField = clickedField;
            _sortDirection = ResidentSortDirection.Ascending;
        }

        SyncSortControlsFromState();
        ApplyFilterAndBindGrid();
    }

    private void dgvCensus_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex != -1 || e.ColumnIndex != colSelect.Index)
        {
            return;
        }

        e.PaintBackground(e.CellBounds, false);

        const int boxSize = 14;
        int x = e.CellBounds.Left + (e.CellBounds.Width - boxSize) / 2;
        int y = e.CellBounds.Top + (e.CellBounds.Height - boxSize) / 2;
        var boxRect = new Rectangle(x, y, boxSize, boxSize);

        int visibleCount = _filteredResidents.Count;
        int visibleCheckedCount = visibleCount == 0
            ? 0
            : _filteredResidents.Count(r => _checkedResidentIds.Contains(r.Id));

        using (var bgBrush = new SolidBrush(visibleCheckedCount > 0 ? Color.White : Color.FromArgb(37, 99, 235)))
        using (var borderPen = new Pen(Color.White, 1.5f))
        {
            e.Graphics!.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(bgBrush, boxRect);
            e.Graphics.DrawRectangle(borderPen, boxRect);

            if (visibleCount > 0 && visibleCheckedCount == visibleCount)
            {
                using var checkPen = new Pen(Color.FromArgb(37, 99, 235), 2f);
                e.Graphics.DrawLines(checkPen, new[]
                {
                    new Point(boxRect.Left + 3, boxRect.Top + 7),
                    new Point(boxRect.Left + 6, boxRect.Top + 10),
                    new Point(boxRect.Left + 11, boxRect.Top + 4)
                });
            }
            else if (visibleCheckedCount > 0)
            {
                using var dashPen = new Pen(Color.FromArgb(37, 99, 235), 2f);
                e.Graphics.DrawLine(dashPen, boxRect.Left + 3, boxRect.Top + 7, boxRect.Right - 3, boxRect.Top + 7);
            }
        }

        e.Handled = true;
    }

    private void ToggleSelectAllVisible()
    {
        if (_filteredResidents.Count == 0)
        {
            return;
        }

        bool allVisibleChecked = _filteredResidents.All(r => _checkedResidentIds.Contains(r.Id));
        if (allVisibleChecked)
        {
            foreach (Resident resident in _filteredResidents)
            {
                _checkedResidentIds.Remove(resident.Id);
            }
        }
        else
        {
            foreach (Resident resident in _filteredResidents)
            {
                _checkedResidentIds.Add(resident.Id);
            }
        }

        SyncGridCheckboxesFromSelection();
        dgvCensus.InvalidateCell(colSelect.Index, -1);
        UpdateRecordsCountLabel();
        UpdateActionButtons();
    }

    private void btnDelete_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color iconColor = btnDelete.Enabled ? Color.White : Color.FromArgb(148, 163, 184);
        using var pen = new Pen(iconColor, 1.6f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        int cx = btnDelete.Width / 2;
        int cy = btnDelete.Height / 2;

        // Lid handle & top bar
        g.DrawLine(pen, cx - 2, cy - 7, cx + 2, cy - 7);
        g.DrawLine(pen, cx - 6, cy - 5, cx + 6, cy - 5);

        // Bin body
        g.DrawPolygon(pen, new[]
        {
            new Point(cx - 5, cy - 5),
            new Point(cx + 5, cy - 5),
            new Point(cx + 4, cy + 7),
            new Point(cx - 4, cy + 7)
        });

        // Inner vertical ribs
        g.DrawLine(pen, cx - 2, cy - 2, cx - 2, cy + 4);
        g.DrawLine(pen, cx + 2, cy - 2, cx + 2, cy + 4);
    }

    private void FilterOrSortCriteria_Changed(object? sender, EventArgs e)
    {
        if (_suppressQueryRefresh)
        {
            return;
        }

        ApplyFilterAndBindGrid();
    }

    private void cmbSortBy_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressQueryRefresh)
        {
            return;
        }

        if (cmbSortBy.SelectedItem is ResidentSortOption option)
        {
            _sortField = option.Field;
            ApplyFilterAndBindGrid();
        }
    }

    private void btnSortDirection_Click(object? sender, EventArgs e)
    {
        _sortDirection = _sortDirection == ResidentSortDirection.Ascending
            ? ResidentSortDirection.Descending
            : ResidentSortDirection.Ascending;

        UpdateSortDirectionButton();
        ApplyFilterAndBindGrid();
    }

    private void InputField_TextChanged(object? sender, EventArgs e)
    {
        if (sender is Control control)
        {
            errProvider.SetError(control, string.Empty);
            inputHintToolTip.Hide(control);
        }

        HandlePossibleEmptyFormRevert();
    }

    private void HouseInput_TextChanged(object? sender, EventArgs e)
    {
        if (sender is Control control)
        {
            errProvider.SetError(control, string.Empty);
            inputHintToolTip.Hide(control);
        }

        UpdateHousePreview();
        HandlePossibleEmptyFormRevert();
    }

    private void HandlePossibleEmptyFormRevert()
    {
        if (_isPopulatingForm || !IsEditingMode || !IsFormEmpty())
        {
            return;
        }

        _selectedResidentId = null;
        _selectedResident = null;
        dgvCensus.ClearSelection();
        UpdateModeState();
        lblActionStatus.Text = "Form cleared. Ready to add a new resident.";
    }

    private bool IsFormEmpty()
    {
        return string.IsNullOrWhiteSpace(txtFirstName.Text) &&
               string.IsNullOrWhiteSpace(txtMiddleName.Text) &&
               string.IsNullOrWhiteSpace(txtLastName.Text) &&
               string.IsNullOrWhiteSpace(txtHouseNumber.Text) &&
               string.IsNullOrWhiteSpace(txtHouseLetter.Text) &&
               cmbOccupancyStatus.SelectedIndex < 0;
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

        _isPopulatingForm = true;
        try
        {
            _selectedResidentId = resident.Id;
            _selectedResident = resident;

            txtFirstName.Text = resident.FirstName;
            txtMiddleName.Text = resident.MiddleName;
            txtLastName.Text = resident.LastName;
            txtHouseNumber.Text = resident.HouseNumber > 0 ? resident.HouseNumber.ToString() : string.Empty;
            txtHouseLetter.Text = resident.HouseLetter;

            int statusIndex = cmbOccupancyStatus.FindStringExact(resident.OccupancyStatus);
            cmbOccupancyStatus.SelectedIndex = statusIndex;
        }
        finally
        {
            _isPopulatingForm = false;
        }

        UpdateHousePreview();
        UpdateModeState();
        lblActionStatus.Text = $"Selected '{resident.FullName}' (House {resident.FormattedHouseNo}) for editing.";
    }

    private void ClearForm()
    {
        _isPopulatingForm = true;
        try
        {
            _selectedResidentId = null;
            _selectedResident = null;

            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtHouseNumber.Clear();
            txtHouseLetter.Clear();
            cmbOccupancyStatus.SelectedIndex = -1;
        }
        finally
        {
            _isPopulatingForm = false;
        }

        ClearValidationErrors();
        dgvCensus.ClearSelection();
        UpdateHousePreview();
        UpdateModeState();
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

    private ResidentQueryOptions BuildCurrentQueryOptions()
    {
        return new ResidentQueryOptions
        {
            SearchText = txtSearch.Text,
            OccupancyStatus = cmbFilterStatus.SelectedItem?.ToString() ?? "All",
            SortField = _sortField,
            SortDirection = _sortDirection
        };
    }

    private void ApplyFilterAndBindGrid()
    {
        _filteredResidents = ResidentQueryService.Apply(_allResidents, BuildCurrentQueryOptions());

        dgvCensus.DataSource = null;
        dgvCensus.DataSource = _filteredResidents;

        SyncGridCheckboxesFromSelection();
        RestoreActiveEditRowSelection();
        UpdateColumnSortGlyphs();
        UpdateRecordsCountLabel();
        UpdateActionButtons();
        dgvCensus.InvalidateCell(colSelect.Index, -1);
    }

    private void SyncGridCheckboxesFromSelection()
    {
        foreach (DataGridViewRow row in dgvCensus.Rows)
        {
            if (row.DataBoundItem is Resident resident)
            {
                row.Cells[colSelect.Index].Value = _checkedResidentIds.Contains(resident.Id);
            }
        }
    }

    private void RestoreActiveEditRowSelection()
    {
        dgvCensus.ClearSelection();
        if (string.IsNullOrWhiteSpace(_selectedResidentId))
        {
            return;
        }

        foreach (DataGridViewRow row in dgvCensus.Rows)
        {
            if (row.DataBoundItem is Resident resident &&
                string.Equals(resident.Id, _selectedResidentId, StringComparison.Ordinal))
            {
                row.Selected = true;
                break;
            }
        }
    }

    private void SyncSortControlsFromState()
    {
        _suppressQueryRefresh = true;
        try
        {
            for (int i = 0; i < cmbSortBy.Items.Count; i++)
            {
                if (cmbSortBy.Items[i] is ResidentSortOption option && option.Field == _sortField)
                {
                    cmbSortBy.SelectedIndex = i;
                    break;
                }
            }

            UpdateSortDirectionButton();
        }
        finally
        {
            _suppressQueryRefresh = false;
        }
    }

    private void UpdateSortDirectionButton()
    {
        btnSortDirection.Text = _sortDirection == ResidentSortDirection.Ascending ? "Asc" : "Desc";
    }

    private void UpdateColumnSortGlyphs()
    {
        SortOrder activeGlyph = _sortDirection == ResidentSortDirection.Ascending
            ? SortOrder.Ascending
            : SortOrder.Descending;

        foreach (var pair in _columnSortMap)
        {
            pair.Key.HeaderCell.SortGlyphDirection = pair.Value == _sortField
                ? activeGlyph
                : SortOrder.None;
        }
    }

    private void UpdateRecordsCountLabel()
    {
        string countText = _filteredResidents.Count == _allResidents.Count
            ? $"{_allResidents.Count} record(s)"
            : $"Showing {_filteredResidents.Count} of {_allResidents.Count}";

        if (_checkedResidentIds.Count > 0)
        {
            countText += $"  ·  {_checkedResidentIds.Count} selected";
        }

        lblRecordsCount.Text = countText;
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

    private void UpdateModeState()
    {
        bool isEditing = IsEditingMode;

        if (isEditing)
        {
            lblModeBadge.Text = "Mode: Edit Selected Resident";
            lblModeBadge.BackColor = Color.FromArgb(254, 243, 199);
            lblModeBadge.ForeColor = Color.FromArgb(146, 64, 14);

            btnPrimaryAction.Text = "Update";
            btnPrimaryAction.BackColor = Color.FromArgb(217, 119, 6);
        }
        else
        {
            lblModeBadge.Text = "Mode: Add Resident";
            lblModeBadge.BackColor = Color.FromArgb(219, 234, 254);
            lblModeBadge.ForeColor = Color.FromArgb(30, 64, 175);

            btnPrimaryAction.Text = "+ Add Resident";
            btnPrimaryAction.BackColor = Color.FromArgb(37, 99, 235);
        }

        UpdateActionButtons();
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
        bool canDelete = canOperate && (_checkedResidentIds.Count > 0 || IsEditingMode);

        btnPrimaryAction.Enabled = canOperate;
        btnDelete.Enabled = canDelete;
        btnDelete.BackColor = canDelete
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(226, 232, 240);
        btnDelete.Invalidate();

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
}
