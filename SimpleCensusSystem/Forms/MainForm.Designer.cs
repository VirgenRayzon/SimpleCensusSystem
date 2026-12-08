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
        lblAppSubtitle = new Label();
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
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();

        pnlRecordsCard = new Panel();
        pnlToolbar = new Panel();
        lblRecordsTitle = new Label();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblFilterStatus = new Label();
        cmbFilterStatus = new ComboBox();
        btnRefresh = new Button();
        btnExportExcel = new Button();
        dgvCensus = new DataGridView();
        colFullName = new DataGridViewTextBoxColumn();
        colHouseNo = new DataGridViewTextBoxColumn();
        colOccupancyStatus = new DataGridViewTextBoxColumn();
        colCreatedAt = new DataGridViewTextBoxColumn();

        statusStrip = new StatusStrip();
        lblConnectionStatus = new ToolStripStatusLabel();
        lblActionStatus = new ToolStripStatusLabel();
        pbLoading = new ToolStripProgressBar();
        errProvider = new ErrorProvider(components);
        inputHintToolTip = new ToolTip(components);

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
        pnlHeader.Controls.Add(lblAppSubtitle);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(16, 10, 16, 10);
        pnlHeader.Size = new Size(1100, 68);
        pnlHeader.TabIndex = 0;

        // lblAppTitle
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(18, 10);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(211, 26);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "Neighborhood Census System";

        // lblAppSubtitle
        lblAppSubtitle.AutoSize = true;
        lblAppSubtitle.Font = new Font("Segoe UI", 9F);
        lblAppSubtitle.ForeColor = Color.FromArgb(203, 213, 225);
        lblAppSubtitle.Location = new Point(20, 38);
        lblAppSubtitle.Name = "lblAppSubtitle";
        lblAppSubtitle.Size = new Size(256, 15);
        lblAppSubtitle.TabIndex = 1;
        lblAppSubtitle.Text = "SQL Server / LocalDB  |  Firebase  |  Excel Export Ready";

        // lblSummaryStats
        lblSummaryStats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSummaryStats.AutoSize = false;
        lblSummaryStats.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSummaryStats.ForeColor = Color.FromArgb(226, 232, 240);
        lblSummaryStats.Location = new Point(510, 22);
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
        btnDatabaseConfig.Location = new Point(954, 17);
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
        pnlMain.Size = new Size(1100, 560);
        pnlMain.TabIndex = 1;

        // pnlInputCard
        pnlInputCard.BackColor = Color.White;
        pnlInputCard.BorderStyle = BorderStyle.FixedSingle;
        pnlInputCard.Controls.Add(btnClear);
        pnlInputCard.Controls.Add(btnDelete);
        pnlInputCard.Controls.Add(btnUpdate);
        pnlInputCard.Controls.Add(btnAdd);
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

        // btnAdd
        btnAdd.BackColor = Color.FromArgb(37, 99, 235);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(18, 404);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(138, 38);
        btnAdd.TabIndex = 16;
        btnAdd.Text = "+ Add Resident";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // btnUpdate
        btnUpdate.BackColor = Color.FromArgb(217, 119, 6);
        btnUpdate.Cursor = Cursors.Hand;
        btnUpdate.Enabled = false;
        btnUpdate.FlatAppearance.BorderSize = 0;
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(168, 404);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(138, 38);
        btnUpdate.TabIndex = 17;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;

        // btnDelete
        btnDelete.BackColor = Color.FromArgb(220, 38, 38);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.Enabled = false;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(18, 452);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(138, 38);
        btnDelete.TabIndex = 18;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        // btnClear
        btnClear.BackColor = Color.FromArgb(226, 232, 240);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnClear.ForeColor = Color.FromArgb(51, 65, 85);
        btnClear.Location = new Point(168, 452);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(138, 38);
        btnClear.TabIndex = 19;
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
        pnlRecordsCard.Size = new Size(714, 530);
        pnlRecordsCard.TabIndex = 1;

        // pnlToolbar
        pnlToolbar.Controls.Add(btnExportExcel);
        pnlToolbar.Controls.Add(btnRefresh);
        pnlToolbar.Controls.Add(cmbFilterStatus);
        pnlToolbar.Controls.Add(lblFilterStatus);
        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(lblSearch);
        pnlToolbar.Controls.Add(lblRecordsTitle);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(14, 14);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(684, 76);
        pnlToolbar.TabIndex = 0;

        // lblRecordsTitle
        lblRecordsTitle.AutoSize = true;
        lblRecordsTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblRecordsTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblRecordsTitle.Location = new Point(0, 2);
        lblRecordsTitle.Name = "lblRecordsTitle";
        lblRecordsTitle.Size = new Size(125, 21);
        lblRecordsTitle.TabIndex = 0;
        lblRecordsTitle.Text = "Census Records";

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSearch.ForeColor = Color.FromArgb(71, 85, 105);
        lblSearch.Location = new Point(0, 42);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(49, 15);
        lblSearch.TabIndex = 1;
        lblSearch.Text = "Search:";

        // txtSearch
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(55, 38);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search name or house no. (e.g., 189-B)...";
        txtSearch.Size = new Size(242, 24);
        txtSearch.TabIndex = 2;
        txtSearch.TextChanged += FilterCriteria_Changed;

        // lblFilterStatus
        lblFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFilterStatus.AutoSize = true;
        lblFilterStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFilterStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblFilterStatus.Location = new Point(307, 42);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(45, 15);
        lblFilterStatus.TabIndex = 3;
        lblFilterStatus.Text = "Status:";

        // cmbFilterStatus
        cmbFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.Font = new Font("Segoe UI", 9.5F);
        cmbFilterStatus.FormattingEnabled = true;
        cmbFilterStatus.Location = new Point(358, 38);
        cmbFilterStatus.Name = "cmbFilterStatus";
        cmbFilterStatus.Size = new Size(106, 24);
        cmbFilterStatus.TabIndex = 4;
        cmbFilterStatus.SelectedIndexChanged += FilterCriteria_Changed;

        // btnRefresh
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = Color.FromArgb(226, 232, 240);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.FromArgb(30, 41, 59);
        btnRefresh.Location = new Point(474, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(88, 30);
        btnRefresh.TabIndex = 5;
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
        btnExportExcel.Location = new Point(570, 35);
        btnExportExcel.Name = "btnExportExcel";
        btnExportExcel.Size = new Size(114, 30);
        btnExportExcel.TabIndex = 6;
        btnExportExcel.Text = "Export Excel";
        btnExportExcel.UseVisualStyleBackColor = false;
        btnExportExcel.Click += btnExportExcel_Click;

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
        dgvCensus.Columns.AddRange(colFullName, colHouseNo, colOccupancyStatus, colCreatedAt);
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
        dgvCensus.Location = new Point(14, 90);
        dgvCensus.MultiSelect = false;
        dgvCensus.Name = "dgvCensus";
        dgvCensus.ReadOnly = true;
        dgvCensus.RowHeadersVisible = false;
        dgvCensus.RowTemplate.Height = 32;
        dgvCensus.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCensus.Size = new Size(684, 424);
        dgvCensus.TabIndex = 1;
        dgvCensus.CellClick += dgvCensus_CellClick;

        // colFullName
        colFullName.DataPropertyName = "FullName";
        colFullName.FillWeight = 40F;
        colFullName.HeaderText = "Full Name";
        colFullName.Name = "colFullName";
        colFullName.ReadOnly = true;

        // colHouseNo
        colHouseNo.DataPropertyName = "FormattedHouseNo";
        colHouseNo.FillWeight = 18F;
        colHouseNo.HeaderText = "House No.";
        colHouseNo.Name = "colHouseNo";
        colHouseNo.ReadOnly = true;

        // colOccupancyStatus
        colOccupancyStatus.DataPropertyName = "OccupancyStatus";
        colOccupancyStatus.FillWeight = 18F;
        colOccupancyStatus.HeaderText = "Status";
        colOccupancyStatus.Name = "colOccupancyStatus";
        colOccupancyStatus.ReadOnly = true;

        // colCreatedAt
        colCreatedAt.DataPropertyName = "FormattedCreatedAt";
        colCreatedAt.FillWeight = 24F;
        colCreatedAt.HeaderText = "Date Recorded";
        colCreatedAt.Name = "colCreatedAt";
        colCreatedAt.ReadOnly = true;

        // statusStrip
        statusStrip.BackColor = Color.White;
        statusStrip.Items.AddRange(new ToolStripItem[] { lblConnectionStatus, lblActionStatus, pbLoading });
        statusStrip.Location = new Point(0, 628);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new Padding(8, 0, 14, 0);
        statusStrip.Size = new Size(1100, 26);
        statusStrip.TabIndex = 2;

        // lblConnectionStatus
        lblConnectionStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblConnectionStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblConnectionStatus.Name = "lblConnectionStatus";
        lblConnectionStatus.Size = new Size(146, 21);
        lblConnectionStatus.Text = "Database: Connecting...";

        // lblActionStatus
        lblActionStatus.Name = "lblActionStatus";
        lblActionStatus.Size = new Size(810, 21);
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
        ClientSize = new Size(1100, 654);
        Controls.Add(pnlMain);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1020, 640);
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
    private Label lblAppSubtitle = null!;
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
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;
    private Panel pnlRecordsCard = null!;
    private Panel pnlToolbar = null!;
    private Label lblRecordsTitle = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblFilterStatus = null!;
    private ComboBox cmbFilterStatus = null!;
    private Button btnRefresh = null!;
    private Button btnExportExcel = null!;
    private DataGridView dgvCensus = null!;
    private DataGridViewTextBoxColumn colFullName = null!;
    private DataGridViewTextBoxColumn colHouseNo = null!;
    private DataGridViewTextBoxColumn colOccupancyStatus = null!;
    private DataGridViewTextBoxColumn colCreatedAt = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblConnectionStatus = null!;
    private ToolStripStatusLabel lblActionStatus = null!;
    private ToolStripProgressBar pbLoading = null!;
    private ErrorProvider errProvider = null!;
    private ToolTip inputHintToolTip = null!;
}
