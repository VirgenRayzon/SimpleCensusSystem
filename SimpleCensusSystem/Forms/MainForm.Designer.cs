#nullable enable

namespace SimpleCensusSystem.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle gridAlternatingStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle gridHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle gridCellStyle = new DataGridViewCellStyle();

        pnlHeader = new Panel();
        lblAppTitle = new Label();
        lblSummaryStats = new Label();
        btnDatabaseConfig = new Button();

        pnlMain = new TableLayoutPanel();
        pnlInputCard = new Panel();
        lblInputSectionTitle = new Label();
        lblModeBadge = new Label();
        lblFirstName = new Label();
        txtFirstName = new TextBox();
        lblMiddleName = new Label();
        txtMiddleName = new TextBox();
        lblLastName = new Label();
        txtLastName = new TextBox();
        lblHouseNo = new Label();
        txtHouseNumber = new TextBox();
        lblHouseDash = new Label();
        txtHouseLetter = new TextBox();
        lblHousePreview = new Label();
        lblHouseHint = new Label();
        lblOccupancyStatus = new Label();
        cmbOccupancyStatus = new ComboBox();
        btnPrimaryAction = new Button();
        btnClear = new Button();

        pnlRecordsCard = new Panel();
        pnlToolbar = new Panel();
        lblRecordsTitle = new Label();
        lblRecordsCount = new Label();
        btnRefresh = new Button();
        btnExportExcel = new Button();
        btnDelete = new Button();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblFilterStatus = new Label();
        cmbFilterStatus = new ComboBox();
        lblSortBy = new Label();
        cmbSortBy = new ComboBox();
        btnSortDirection = new Button();
        dgvCensus = new DataGridView();
        colSelect = new DataGridViewCheckBoxColumn();
        colFullName = new DataGridViewTextBoxColumn();
        colHouseNo = new DataGridViewTextBoxColumn();
        colOccupancyStatus = new DataGridViewTextBoxColumn();
        colCreatedAt = new DataGridViewTextBoxColumn();
        colUpdatedAt = new DataGridViewTextBoxColumn();

        statusStrip = new StatusStrip();
        lblConnectionStatus = new ToolStripStatusLabel();
        lblActionStatus = new ToolStripStatusLabel();
        pbLoading = new ToolStripProgressBar();
        errProvider = new ErrorProvider(components);
        inputHintToolTip = new ToolTip(components);
        uiToolTip = new ToolTip(components);

        pnlHeader.SuspendLayout();
        pnlMain.SuspendLayout();
        pnlInputCard.SuspendLayout();
        pnlRecordsCard.SuspendLayout();
        pnlToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCensus).BeginInit();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(30, 58, 95);
        pnlHeader.Controls.Add(btnDatabaseConfig);
        pnlHeader.Controls.Add(lblSummaryStats);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(16, 10, 16, 10);
        pnlHeader.Size = new Size(1120, 68);
        pnlHeader.TabIndex = 0;

        // lblAppTitle
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(18, 20);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(211, 26);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "Neighborhood Census System";

        // lblSummaryStats
        lblSummaryStats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSummaryStats.AutoSize = false;
        lblSummaryStats.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSummaryStats.ForeColor = Color.FromArgb(226, 232, 240);
        lblSummaryStats.Location = new Point(530, 22);
        lblSummaryStats.Name = "lblSummaryStats";
        lblSummaryStats.Size = new Size(430, 24);
        lblSummaryStats.TabIndex = 2;
        lblSummaryStats.Text = "Total: 0   |   Owners: 0   |   Renters: 0   |   Sharers: 0";
        lblSummaryStats.TextAlign = ContentAlignment.MiddleRight;

        // btnDatabaseConfig
        btnDatabaseConfig.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDatabaseConfig.BackColor = Color.FromArgb(51, 65, 85);
        btnDatabaseConfig.Cursor = Cursors.Hand;
        btnDatabaseConfig.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
        btnDatabaseConfig.FlatStyle = FlatStyle.Flat;
        btnDatabaseConfig.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDatabaseConfig.ForeColor = Color.White;
        btnDatabaseConfig.Location = new Point(974, 17);
        btnDatabaseConfig.Name = "btnDatabaseConfig";
        btnDatabaseConfig.Size = new Size(128, 34);
        btnDatabaseConfig.TabIndex = 3;
        btnDatabaseConfig.Text = "Database Config";
        btnDatabaseConfig.UseVisualStyleBackColor = false;
        btnDatabaseConfig.Click += btnDatabaseConfig_Click;

        // pnlMain
        pnlMain.BackColor = Color.FromArgb(241, 245, 249);
        pnlMain.ColumnCount = 2;
        pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 356F));
        pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlMain.Controls.Add(pnlInputCard, 0, 0);
        pnlMain.Controls.Add(pnlRecordsCard, 1, 0);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(0, 68);
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(12);
        pnlMain.RowCount = 1;
        pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlMain.Size = new Size(1120, 560);
        pnlMain.TabIndex = 1;

        // pnlInputCard
        pnlInputCard.BackColor = Color.White;
        pnlInputCard.BorderStyle = BorderStyle.FixedSingle;
        pnlInputCard.Controls.Add(btnClear);
        pnlInputCard.Controls.Add(btnPrimaryAction);
        pnlInputCard.Controls.Add(cmbOccupancyStatus);
        pnlInputCard.Controls.Add(lblOccupancyStatus);
        pnlInputCard.Controls.Add(lblHouseHint);
        pnlInputCard.Controls.Add(lblHousePreview);
        pnlInputCard.Controls.Add(txtHouseLetter);
        pnlInputCard.Controls.Add(lblHouseDash);
        pnlInputCard.Controls.Add(txtHouseNumber);
        pnlInputCard.Controls.Add(lblHouseNo);
        pnlInputCard.Controls.Add(txtLastName);
        pnlInputCard.Controls.Add(lblLastName);
        pnlInputCard.Controls.Add(txtMiddleName);
        pnlInputCard.Controls.Add(lblMiddleName);
        pnlInputCard.Controls.Add(txtFirstName);
        pnlInputCard.Controls.Add(lblFirstName);
        pnlInputCard.Controls.Add(lblModeBadge);
        pnlInputCard.Controls.Add(lblInputSectionTitle);
        pnlInputCard.Dock = DockStyle.Fill;
        pnlInputCard.Location = new Point(15, 15);
        pnlInputCard.Margin = new Padding(3, 3, 10, 3);
        pnlInputCard.Name = "pnlInputCard";
        pnlInputCard.Size = new Size(343, 530);
        pnlInputCard.TabIndex = 0;

        // lblInputSectionTitle
        lblInputSectionTitle.AutoSize = true;
        lblInputSectionTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblInputSectionTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblInputSectionTitle.Location = new Point(18, 16);
        lblInputSectionTitle.Name = "lblInputSectionTitle";
        lblInputSectionTitle.Size = new Size(165, 21);
        lblInputSectionTitle.TabIndex = 0;
        lblInputSectionTitle.Text = "Resident Information";

        // lblModeBadge
        lblModeBadge.AutoSize = true;
        lblModeBadge.BackColor = Color.FromArgb(219, 234, 254);
        lblModeBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblModeBadge.ForeColor = Color.FromArgb(30, 64, 175);
        lblModeBadge.Location = new Point(18, 44);
        lblModeBadge.Name = "lblModeBadge";
        lblModeBadge.Padding = new Padding(6, 3, 6, 3);
        lblModeBadge.Size = new Size(125, 21);
        lblModeBadge.TabIndex = 1;
        lblModeBadge.Text = "Mode: Add Resident";

        // lblFirstName
        lblFirstName.AutoSize = true;
        lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFirstName.ForeColor = Color.FromArgb(51, 65, 85);
        lblFirstName.Location = new Point(18, 82);
        lblFirstName.Name = "lblFirstName";
        lblFirstName.Size = new Size(76, 15);
        lblFirstName.TabIndex = 2;
        lblFirstName.Text = "First Name *";

        // txtFirstName
        txtFirstName.Font = new Font("Segoe UI", 10F);
        txtFirstName.Location = new Point(18, 101);
        txtFirstName.MaxLength = 100;
        txtFirstName.Name = "txtFirstName";
        txtFirstName.PlaceholderText = "e.g., Juan";
        txtFirstName.Size = new Size(288, 25);
        txtFirstName.TabIndex = 3;
        txtFirstName.KeyPress += NameField_KeyPress;
        txtFirstName.TextChanged += InputField_TextChanged;

        // lblMiddleName
        lblMiddleName.AutoSize = true;
        lblMiddleName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMiddleName.ForeColor = Color.FromArgb(51, 65, 85);
        lblMiddleName.Location = new Point(18, 140);
        lblMiddleName.Name = "lblMiddleName";
        lblMiddleName.Size = new Size(139, 15);
        lblMiddleName.TabIndex = 4;
        lblMiddleName.Text = "Middle Name (Optional)";

        // txtMiddleName
        txtMiddleName.Font = new Font("Segoe UI", 10F);
        txtMiddleName.Location = new Point(18, 159);
        txtMiddleName.MaxLength = 100;
        txtMiddleName.Name = "txtMiddleName";
        txtMiddleName.PlaceholderText = "e.g., Dela (optional)";
        txtMiddleName.Size = new Size(288, 25);
        txtMiddleName.TabIndex = 5;
        txtMiddleName.KeyPress += NameField_KeyPress;
        txtMiddleName.TextChanged += InputField_TextChanged;

        // lblLastName
        lblLastName.AutoSize = true;
        lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblLastName.ForeColor = Color.FromArgb(51, 65, 85);
        lblLastName.Location = new Point(18, 198);
        lblLastName.Name = "lblLastName";
        lblLastName.Size = new Size(75, 15);
        lblLastName.TabIndex = 6;
        lblLastName.Text = "Last Name *";

        // txtLastName
        txtLastName.Font = new Font("Segoe UI", 10F);
        txtLastName.Location = new Point(18, 217);
        txtLastName.MaxLength = 100;
        txtLastName.Name = "txtLastName";
        txtLastName.PlaceholderText = "e.g., Cruz";
        txtLastName.Size = new Size(288, 25);
        txtLastName.TabIndex = 7;
        txtLastName.KeyPress += NameField_KeyPress;
        txtLastName.TextChanged += InputField_TextChanged;

        // lblHouseNo
        lblHouseNo.AutoSize = true;
        lblHouseNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHouseNo.ForeColor = Color.FromArgb(51, 65, 85);
        lblHouseNo.Location = new Point(18, 256);
        lblHouseNo.Name = "lblHouseNo";
        lblHouseNo.Size = new Size(146, 15);
        lblHouseNo.TabIndex = 8;
        lblHouseNo.Text = "House No. *  &  Letter";

        // txtHouseNumber
        txtHouseNumber.Font = new Font("Segoe UI", 10F);
        txtHouseNumber.Location = new Point(18, 276);
        txtHouseNumber.MaxLength = 6;
        txtHouseNumber.Name = "txtHouseNumber";
        txtHouseNumber.PlaceholderText = "189";
        txtHouseNumber.Size = new Size(100, 25);
        txtHouseNumber.TabIndex = 9;
        txtHouseNumber.TextAlign = HorizontalAlignment.Center;
        txtHouseNumber.KeyPress += txtHouseNumber_KeyPress;
        txtHouseNumber.TextChanged += HouseInput_TextChanged;

        // lblHouseDash
        lblHouseDash.AutoSize = true;
        lblHouseDash.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHouseDash.ForeColor = Color.FromArgb(100, 116, 139);
        lblHouseDash.Location = new Point(122, 276);
        lblHouseDash.Name = "lblHouseDash";
        lblHouseDash.Size = new Size(16, 21);
        lblHouseDash.TabIndex = 10;
        lblHouseDash.Text = "-";

        // txtHouseLetter
        txtHouseLetter.CharacterCasing = CharacterCasing.Upper;
        txtHouseLetter.Font = new Font("Segoe UI", 10F);
        txtHouseLetter.Location = new Point(142, 276);
        txtHouseLetter.MaxLength = 1;
        txtHouseLetter.Name = "txtHouseLetter";
        txtHouseLetter.PlaceholderText = "B";
        txtHouseLetter.Size = new Size(46, 25);
        txtHouseLetter.TabIndex = 11;
        txtHouseLetter.TextAlign = HorizontalAlignment.Center;
        txtHouseLetter.KeyPress += txtHouseLetter_KeyPress;
        txtHouseLetter.TextChanged += HouseInput_TextChanged;

        // lblHousePreview
        lblHousePreview.AutoSize = true;
        lblHousePreview.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblHousePreview.ForeColor = Color.FromArgb(37, 99, 235);
        lblHousePreview.Location = new Point(204, 280);
        lblHousePreview.Name = "lblHousePreview";
        lblHousePreview.Size = new Size(80, 17);
        lblHousePreview.TabIndex = 12;
        lblHousePreview.Text = "Preview: -";

        // lblHouseHint
        lblHouseHint.AutoSize = true;
        lblHouseHint.Font = new Font("Segoe UI", 8F);
        lblHouseHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblHouseHint.Location = new Point(18, 305);
        lblHouseHint.Name = "lblHouseHint";
        lblHouseHint.Size = new Size(242, 13);
        lblHouseHint.TabIndex = 13;
        lblHouseHint.Text = "Number (required) + optional letter, e.g., 189-B";

        // lblOccupancyStatus
        lblOccupancyStatus.AutoSize = true;
        lblOccupancyStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOccupancyStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblOccupancyStatus.Location = new Point(18, 334);
        lblOccupancyStatus.Name = "lblOccupancyStatus";
        lblOccupancyStatus.Size = new Size(118, 15);
        lblOccupancyStatus.TabIndex = 14;
        lblOccupancyStatus.Text = "Occupancy Status *";

        // cmbOccupancyStatus
        cmbOccupancyStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOccupancyStatus.Font = new Font("Segoe UI", 10F);
        cmbOccupancyStatus.FormattingEnabled = true;
        cmbOccupancyStatus.Location = new Point(18, 354);
        cmbOccupancyStatus.Name = "cmbOccupancyStatus";
        cmbOccupancyStatus.Size = new Size(288, 25);
        cmbOccupancyStatus.TabIndex = 15;
        cmbOccupancyStatus.SelectedIndexChanged += InputField_TextChanged;

        // btnPrimaryAction
        btnPrimaryAction.BackColor = Color.FromArgb(37, 99, 235);
        btnPrimaryAction.Cursor = Cursors.Hand;
        btnPrimaryAction.FlatAppearance.BorderSize = 0;
        btnPrimaryAction.FlatStyle = FlatStyle.Flat;
        btnPrimaryAction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPrimaryAction.ForeColor = Color.White;
        btnPrimaryAction.Location = new Point(18, 404);
        btnPrimaryAction.Name = "btnPrimaryAction";
        btnPrimaryAction.Size = new Size(170, 40);
        btnPrimaryAction.TabIndex = 16;
        btnPrimaryAction.Text = "+ Add Resident";
        btnPrimaryAction.UseVisualStyleBackColor = false;
        btnPrimaryAction.Click += btnPrimaryAction_Click;

        // btnClear
        btnClear.BackColor = Color.FromArgb(226, 232, 240);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnClear.ForeColor = Color.FromArgb(51, 65, 85);
        btnClear.Location = new Point(196, 404);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(110, 40);
        btnClear.TabIndex = 17;
        btnClear.Text = "Clear Form";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;

        // pnlRecordsCard
        pnlRecordsCard.BackColor = Color.White;
        pnlRecordsCard.BorderStyle = BorderStyle.FixedSingle;
        pnlRecordsCard.Controls.Add(dgvCensus);
        pnlRecordsCard.Controls.Add(pnlToolbar);
        pnlRecordsCard.Dock = DockStyle.Fill;
        pnlRecordsCard.Location = new Point(371, 15);
        pnlRecordsCard.Name = "pnlRecordsCard";
        pnlRecordsCard.Padding = new Padding(14);
        pnlRecordsCard.Size = new Size(734, 530);
        pnlRecordsCard.TabIndex = 1;

        // pnlToolbar
        pnlToolbar.Controls.Add(btnSortDirection);
        pnlToolbar.Controls.Add(cmbSortBy);
        pnlToolbar.Controls.Add(lblSortBy);
        pnlToolbar.Controls.Add(cmbFilterStatus);
        pnlToolbar.Controls.Add(lblFilterStatus);
        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(lblSearch);
        pnlToolbar.Controls.Add(btnDelete);
        pnlToolbar.Controls.Add(btnExportExcel);
        pnlToolbar.Controls.Add(btnRefresh);
        pnlToolbar.Controls.Add(lblRecordsCount);
        pnlToolbar.Controls.Add(lblRecordsTitle);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(14, 14);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(704, 82);
        pnlToolbar.TabIndex = 0;

        // lblRecordsTitle
        lblRecordsTitle.AutoSize = true;
        lblRecordsTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblRecordsTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblRecordsTitle.Location = new Point(0, 6);
        lblRecordsTitle.Name = "lblRecordsTitle";
        lblRecordsTitle.Size = new Size(125, 21);
        lblRecordsTitle.TabIndex = 0;
        lblRecordsTitle.Text = "Census Records";

        // lblRecordsCount
        lblRecordsCount.AutoSize = true;
        lblRecordsCount.Font = new Font("Segoe UI", 9F);
        lblRecordsCount.ForeColor = Color.FromArgb(100, 116, 139);
        lblRecordsCount.Location = new Point(132, 9);
        lblRecordsCount.Name = "lblRecordsCount";
        lblRecordsCount.Size = new Size(64, 15);
        lblRecordsCount.TabIndex = 1;
        lblRecordsCount.Text = "0 records";

        // btnRefresh
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = Color.FromArgb(226, 232, 240);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.FromArgb(30, 41, 59);
        btnRefresh.Location = new Point(458, 2);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(84, 30);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;

        // btnExportExcel
        btnExportExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportExcel.BackColor = Color.FromArgb(22, 163, 74);
        btnExportExcel.Cursor = Cursors.Hand;
        btnExportExcel.FlatAppearance.BorderSize = 0;
        btnExportExcel.FlatStyle = FlatStyle.Flat;
        btnExportExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExportExcel.ForeColor = Color.White;
        btnExportExcel.Location = new Point(550, 2);
        btnExportExcel.Name = "btnExportExcel";
        btnExportExcel.Size = new Size(110, 30);
        btnExportExcel.TabIndex = 3;
        btnExportExcel.Text = "Export Excel";
        btnExportExcel.UseVisualStyleBackColor = false;
        btnExportExcel.Click += btnExportExcel_Click;

        // btnDelete (icon-only trash button beside Export Excel)
        btnDelete.AccessibleName = "Delete selected residents";
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.BackColor = Color.FromArgb(226, 232, 240);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.Enabled = false;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(668, 2);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(36, 30);
        btnDelete.TabIndex = 4;
        btnDelete.Text = string.Empty;
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        btnDelete.Paint += btnDelete_Paint;

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSearch.ForeColor = Color.FromArgb(71, 85, 105);
        lblSearch.Location = new Point(0, 49);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(49, 15);
        lblSearch.TabIndex = 5;
        lblSearch.Text = "Search:";

        // txtSearch
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(55, 45);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search name or house no. (e.g., 189-B)...";
        txtSearch.Size = new Size(259, 24);
        txtSearch.TabIndex = 6;
        txtSearch.TextChanged += FilterOrSortCriteria_Changed;

        // lblFilterStatus
        lblFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFilterStatus.AutoSize = true;
        lblFilterStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFilterStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblFilterStatus.Location = new Point(324, 49);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(45, 15);
        lblFilterStatus.TabIndex = 7;
        lblFilterStatus.Text = "Status:";

        // cmbFilterStatus
        cmbFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.Font = new Font("Segoe UI", 9.5F);
        cmbFilterStatus.FormattingEnabled = true;
        cmbFilterStatus.Location = new Point(373, 45);
        cmbFilterStatus.Name = "cmbFilterStatus";
        cmbFilterStatus.Size = new Size(96, 24);
        cmbFilterStatus.TabIndex = 8;
        cmbFilterStatus.SelectedIndexChanged += FilterOrSortCriteria_Changed;

        // lblSortBy
        lblSortBy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSortBy.AutoSize = true;
        lblSortBy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSortBy.ForeColor = Color.FromArgb(71, 85, 105);
        lblSortBy.Location = new Point(479, 49);
        lblSortBy.Name = "lblSortBy";
        lblSortBy.Size = new Size(34, 15);
        lblSortBy.TabIndex = 9;
        lblSortBy.Text = "Sort:";

        // cmbSortBy
        cmbSortBy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbSortBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSortBy.Font = new Font("Segoe UI", 9.5F);
        cmbSortBy.FormattingEnabled = true;
        cmbSortBy.Location = new Point(517, 45);
        cmbSortBy.Name = "cmbSortBy";
        cmbSortBy.Size = new Size(135, 24);
        cmbSortBy.TabIndex = 10;
        cmbSortBy.SelectedIndexChanged += cmbSortBy_SelectedIndexChanged;

        // btnSortDirection
        btnSortDirection.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSortDirection.BackColor = Color.FromArgb(241, 245, 249);
        btnSortDirection.Cursor = Cursors.Hand;
        btnSortDirection.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSortDirection.FlatStyle = FlatStyle.Flat;
        btnSortDirection.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnSortDirection.ForeColor = Color.FromArgb(30, 41, 59);
        btnSortDirection.Location = new Point(658, 45);
        btnSortDirection.Name = "btnSortDirection";
        btnSortDirection.Size = new Size(46, 24);
        btnSortDirection.TabIndex = 11;
        btnSortDirection.Text = "Asc";
        btnSortDirection.UseVisualStyleBackColor = false;
        btnSortDirection.Click += btnSortDirection_Click;

        // dgvCensus
        dgvCensus.AllowUserToAddRows = false;
        dgvCensus.AllowUserToDeleteRows = false;
        dgvCensus.AllowUserToResizeRows = false;
        gridAlternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvCensus.AlternatingRowsDefaultCellStyle = gridAlternatingStyle;
        dgvCensus.AutoGenerateColumns = false;
        dgvCensus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCensus.BackgroundColor = Color.White;
        dgvCensus.BorderStyle = BorderStyle.FixedSingle;
        dgvCensus.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvCensus.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        gridHeaderStyle.BackColor = Color.FromArgb(37, 99, 235);
        gridHeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gridHeaderStyle.ForeColor = Color.White;
        gridHeaderStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
        gridHeaderStyle.SelectionForeColor = Color.White;
        gridHeaderStyle.WrapMode = DataGridViewTriState.True;
        dgvCensus.ColumnHeadersDefaultCellStyle = gridHeaderStyle;
        dgvCensus.ColumnHeadersHeight = 36;
        dgvCensus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvCensus.Columns.AddRange(colSelect, colFullName, colHouseNo, colOccupancyStatus, colCreatedAt, colUpdatedAt);
        gridCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        gridCellStyle.BackColor = Color.White;
        gridCellStyle.Font = new Font("Segoe UI", 9.5F);
        gridCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
        gridCellStyle.Padding = new Padding(4, 2, 4, 2);
        gridCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        gridCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 95);
        gridCellStyle.WrapMode = DataGridViewTriState.False;
        dgvCensus.DefaultCellStyle = gridCellStyle;
        dgvCensus.Dock = DockStyle.Fill;
        dgvCensus.EnableHeadersVisualStyles = false;
        dgvCensus.GridColor = Color.FromArgb(226, 232, 240);
        dgvCensus.Location = new Point(14, 96);
        dgvCensus.MultiSelect = false;
        dgvCensus.Name = "dgvCensus";
        dgvCensus.ReadOnly = true;
        dgvCensus.RowHeadersVisible = false;
        dgvCensus.RowTemplate.Height = 32;
        dgvCensus.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCensus.Size = new Size(704, 418);
        dgvCensus.TabIndex = 1;
        dgvCensus.CellClick += dgvCensus_CellClick;
        dgvCensus.CellPainting += dgvCensus_CellPainting;
        dgvCensus.ColumnHeaderMouseClick += dgvCensus_ColumnHeaderMouseClick;

        // colSelect
        colSelect.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colSelect.HeaderText = "";
        colSelect.MinimumWidth = 36;
        colSelect.Name = "colSelect";
        colSelect.ReadOnly = true;
        colSelect.Resizable = DataGridViewTriState.False;
        colSelect.SortMode = DataGridViewColumnSortMode.NotSortable;
        colSelect.Width = 36;

        // colFullName
        colFullName.DataPropertyName = "FullName";
        colFullName.FillWeight = 34F;
        colFullName.HeaderText = "Full Name";
        colFullName.Name = "colFullName";
        colFullName.ReadOnly = true;
        colFullName.SortMode = DataGridViewColumnSortMode.Programmatic;

        // colHouseNo
        colHouseNo.DataPropertyName = "FormattedHouseNo";
        colHouseNo.FillWeight = 14F;
        colHouseNo.HeaderText = "House No.";
        colHouseNo.Name = "colHouseNo";
        colHouseNo.ReadOnly = true;
        colHouseNo.SortMode = DataGridViewColumnSortMode.Programmatic;

        // colOccupancyStatus
        colOccupancyStatus.DataPropertyName = "OccupancyStatus";
        colOccupancyStatus.FillWeight = 13F;
        colOccupancyStatus.HeaderText = "Status";
        colOccupancyStatus.Name = "colOccupancyStatus";
        colOccupancyStatus.ReadOnly = true;
        colOccupancyStatus.SortMode = DataGridViewColumnSortMode.Programmatic;

        // colCreatedAt
        colCreatedAt.DataPropertyName = "FormattedCreatedAt";
        colCreatedAt.FillWeight = 20F;
        colCreatedAt.HeaderText = "Date Recorded";
        colCreatedAt.Name = "colCreatedAt";
        colCreatedAt.ReadOnly = true;
        colCreatedAt.SortMode = DataGridViewColumnSortMode.Programmatic;

        // colUpdatedAt
        colUpdatedAt.DataPropertyName = "FormattedUpdatedAt";
        colUpdatedAt.FillWeight = 19F;
        colUpdatedAt.HeaderText = "Latest Update";
        colUpdatedAt.Name = "colUpdatedAt";
        colUpdatedAt.ReadOnly = true;
        colUpdatedAt.SortMode = DataGridViewColumnSortMode.Programmatic;

        // statusStrip
        statusStrip.BackColor = Color.White;
        statusStrip.Items.AddRange(new ToolStripItem[] { lblConnectionStatus, lblActionStatus, pbLoading });
        statusStrip.Location = new Point(0, 628);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new Padding(8, 0, 14, 0);
        statusStrip.Size = new Size(1120, 26);
        statusStrip.TabIndex = 2;

        // lblConnectionStatus
        lblConnectionStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblConnectionStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblConnectionStatus.Name = "lblConnectionStatus";
        lblConnectionStatus.Size = new Size(146, 21);
        lblConnectionStatus.Text = "Database: Connecting...";

        // lblActionStatus
        lblActionStatus.Name = "lblActionStatus";
        lblActionStatus.Size = new Size(830, 21);
        lblActionStatus.Spring = true;
        lblActionStatus.Text = "Ready";
        lblActionStatus.TextAlign = ContentAlignment.MiddleLeft;

        // pbLoading
        pbLoading.MarqueeAnimationSpeed = 25;
        pbLoading.Name = "pbLoading";
        pbLoading.Size = new Size(110, 18);
        pbLoading.Style = ProgressBarStyle.Marquee;
        pbLoading.Visible = false;

        // errProvider
        errProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errProvider.ContainerControl = this;

        // inputHintToolTip
        inputHintToolTip.ToolTipIcon = ToolTipIcon.Warning;
        inputHintToolTip.ToolTipTitle = "Invalid Character";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1120, 654);
        Controls.Add(pnlMain);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1040, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Neighborhood Census System";
        Load += MainForm_Load;

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlMain.ResumeLayout(false);
        pnlInputCard.ResumeLayout(false);
        pnlInputCard.PerformLayout();
        pnlRecordsCard.ResumeLayout(false);
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCensus).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlHeader = null!;
    private Label lblAppTitle = null!;
    private Label lblSummaryStats = null!;
    private Button btnDatabaseConfig = null!;
    private TableLayoutPanel pnlMain = null!;
    private Panel pnlInputCard = null!;
    private Label lblInputSectionTitle = null!;
    private Label lblModeBadge = null!;
    private Label lblFirstName = null!;
    private TextBox txtFirstName = null!;
    private Label lblMiddleName = null!;
    private TextBox txtMiddleName = null!;
    private Label lblLastName = null!;
    private TextBox txtLastName = null!;
    private Label lblHouseNo = null!;
    private TextBox txtHouseNumber = null!;
    private Label lblHouseDash = null!;
    private TextBox txtHouseLetter = null!;
    private Label lblHousePreview = null!;
    private Label lblHouseHint = null!;
    private Label lblOccupancyStatus = null!;
    private ComboBox cmbOccupancyStatus = null!;
    private Button btnPrimaryAction = null!;
    private Button btnClear = null!;
    private Panel pnlRecordsCard = null!;
    private Panel pnlToolbar = null!;
    private Label lblRecordsTitle = null!;
    private Label lblRecordsCount = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblFilterStatus = null!;
    private ComboBox cmbFilterStatus = null!;
    private Label lblSortBy = null!;
    private ComboBox cmbSortBy = null!;
    private Button btnSortDirection = null!;
    private Button btnRefresh = null!;
    private Button btnExportExcel = null!;
    private Button btnDelete = null!;
    private DataGridView dgvCensus = null!;
    private DataGridViewCheckBoxColumn colSelect = null!;
    private DataGridViewTextBoxColumn colFullName = null!;
    private DataGridViewTextBoxColumn colHouseNo = null!;
    private DataGridViewTextBoxColumn colOccupancyStatus = null!;
    private DataGridViewTextBoxColumn colCreatedAt = null!;
    private DataGridViewTextBoxColumn colUpdatedAt = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblConnectionStatus = null!;
    private ToolStripStatusLabel lblActionStatus = null!;
    private ToolStripProgressBar pbLoading = null!;
    private ErrorProvider errProvider = null!;
    private ToolTip inputHintToolTip = null!;
    private ToolTip uiToolTip = null!;
}
