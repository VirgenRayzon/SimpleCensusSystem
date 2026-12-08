#nullable enable

namespace SimpleCensusSystem.Forms;

partial class DatabaseConfigDialog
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
        lblHeader = new Label();
        lblSubtitle = new Label();
        lblProvider = new Label();
        cmbProvider = new ComboBox();

        pnlSqlConfig = new Panel();
        lblSqlServer = new Label();
        cmbSqlServer = new ComboBox();
        lblSqlDatabase = new Label();
        txtSqlDatabase = new TextBox();
        lblSqlTable = new Label();
        txtSqlTable = new TextBox();
        chkIntegratedSecurity = new CheckBox();
        lblSqlUser = new Label();
        txtSqlUser = new TextBox();
        lblSqlPassword = new Label();
        txtSqlPassword = new TextBox();
        chkTrustServerCert = new CheckBox();

        pnlFirebaseConfig = new Panel();
        lblCredentialsPath = new Label();
        txtCredentialsPath = new TextBox();
        btnBrowse = new Button();
        lblProjectId = new Label();
        txtProjectId = new TextBox();
        lblDatabaseId = new Label();
        txtDatabaseId = new TextBox();
        lblCollectionName = new Label();
        txtCollectionName = new TextBox();

        btnTestConnection = new Button();
        btnSave = new Button();
        btnCancel = new Button();

        pnlSqlConfig.SuspendLayout();
        pnlFirebaseConfig.SuspendLayout();
        SuspendLayout();

        // lblHeader
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHeader.ForeColor = Color.FromArgb(30, 58, 95);
        lblHeader.Location = new Point(20, 14);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(230, 21);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Database Configuration";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSubtitle.Location = new Point(20, 40);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(370, 15);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Choose SQL Server (SQLEXPRESS / LocalDB) or Firebase Cloud Firestore.";

        // lblProvider
        lblProvider.AutoSize = true;
        lblProvider.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProvider.Location = new Point(20, 68);
        lblProvider.Name = "lblProvider";
        lblProvider.Size = new Size(118, 15);
        lblProvider.TabIndex = 2;
        lblProvider.Text = "Database Provider *";

        // cmbProvider
        cmbProvider.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProvider.Font = new Font("Segoe UI", 9.5F);
        cmbProvider.FormattingEnabled = true;
        cmbProvider.Location = new Point(20, 88);
        cmbProvider.Name = "cmbProvider";
        cmbProvider.Size = new Size(480, 24);
        cmbProvider.TabIndex = 3;
        cmbProvider.SelectedIndexChanged += cmbProvider_SelectedIndexChanged;

        // pnlSqlConfig
        pnlSqlConfig.BackColor = Color.FromArgb(248, 250, 252);
        pnlSqlConfig.BorderStyle = BorderStyle.FixedSingle;
        pnlSqlConfig.Controls.Add(chkTrustServerCert);
        pnlSqlConfig.Controls.Add(txtSqlPassword);
        pnlSqlConfig.Controls.Add(lblSqlPassword);
        pnlSqlConfig.Controls.Add(txtSqlUser);
        pnlSqlConfig.Controls.Add(lblSqlUser);
        pnlSqlConfig.Controls.Add(chkIntegratedSecurity);
        pnlSqlConfig.Controls.Add(txtSqlTable);
        pnlSqlConfig.Controls.Add(lblSqlTable);
        pnlSqlConfig.Controls.Add(txtSqlDatabase);
        pnlSqlConfig.Controls.Add(lblSqlDatabase);
        pnlSqlConfig.Controls.Add(cmbSqlServer);
        pnlSqlConfig.Controls.Add(lblSqlServer);
        pnlSqlConfig.Location = new Point(20, 124);
        pnlSqlConfig.Name = "pnlSqlConfig";
        pnlSqlConfig.Size = new Size(480, 240);
        pnlSqlConfig.TabIndex = 4;

        // lblSqlServer
        lblSqlServer.AutoSize = true;
        lblSqlServer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSqlServer.Location = new Point(14, 14);
        lblSqlServer.Name = "lblSqlServer";
        lblSqlServer.Size = new Size(125, 15);
        lblSqlServer.TabIndex = 0;
        lblSqlServer.Text = "Server / Instance *";

        // cmbSqlServer
        cmbSqlServer.DropDownStyle = ComboBoxStyle.DropDown;
        cmbSqlServer.Font = new Font("Segoe UI", 9.5F);
        cmbSqlServer.FormattingEnabled = true;
        cmbSqlServer.Items.AddRange(new object[]
        {
            @".\SQLEXPRESS",
            @"(localdb)\MSSQLLocalDB",
            @"(localdb)\ProjectModels",
            "localhost"
        });
        cmbSqlServer.Location = new Point(14, 34);
        cmbSqlServer.Name = "cmbSqlServer";
        cmbSqlServer.Size = new Size(450, 24);
        cmbSqlServer.TabIndex = 1;

        // lblSqlDatabase
        lblSqlDatabase.AutoSize = true;
        lblSqlDatabase.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSqlDatabase.Location = new Point(14, 70);
        lblSqlDatabase.Name = "lblSqlDatabase";
        lblSqlDatabase.Size = new Size(106, 15);
        lblSqlDatabase.TabIndex = 2;
        lblSqlDatabase.Text = "Database Name *";

        // txtSqlDatabase
        txtSqlDatabase.Location = new Point(14, 90);
        txtSqlDatabase.Name = "txtSqlDatabase";
        txtSqlDatabase.Size = new Size(218, 23);
        txtSqlDatabase.TabIndex = 3;
        txtSqlDatabase.Text = "SimpleCensusDb";

        // lblSqlTable
        lblSqlTable.AutoSize = true;
        lblSqlTable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSqlTable.Location = new Point(246, 70);
        lblSqlTable.Name = "lblSqlTable";
        lblSqlTable.Size = new Size(84, 15);
        lblSqlTable.TabIndex = 4;
        lblSqlTable.Text = "Table Name *";

        // txtSqlTable
        txtSqlTable.Location = new Point(246, 90);
        txtSqlTable.Name = "txtSqlTable";
        txtSqlTable.Size = new Size(218, 23);
        txtSqlTable.TabIndex = 5;
        txtSqlTable.Text = "Residents";

        // chkIntegratedSecurity
        chkIntegratedSecurity.AutoSize = true;
        chkIntegratedSecurity.Checked = true;
        chkIntegratedSecurity.CheckState = CheckState.Checked;
        chkIntegratedSecurity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        chkIntegratedSecurity.Location = new Point(14, 126);
        chkIntegratedSecurity.Name = "chkIntegratedSecurity";
        chkIntegratedSecurity.Size = new Size(305, 19);
        chkIntegratedSecurity.TabIndex = 6;
        chkIntegratedSecurity.Text = "Use Windows Authentication (Integrated Security)";
        chkIntegratedSecurity.CheckedChanged += chkIntegratedSecurity_CheckedChanged;

        // lblSqlUser
        lblSqlUser.AutoSize = true;
        lblSqlUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSqlUser.Location = new Point(14, 154);
        lblSqlUser.Name = "lblSqlUser";
        lblSqlUser.Size = new Size(92, 15);
        lblSqlUser.TabIndex = 7;
        lblSqlUser.Text = "SQL Username";

        // txtSqlUser
        txtSqlUser.Enabled = false;
        txtSqlUser.Location = new Point(14, 174);
        txtSqlUser.Name = "txtSqlUser";
        txtSqlUser.Size = new Size(218, 23);
        txtSqlUser.TabIndex = 8;

        // lblSqlPassword
        lblSqlPassword.AutoSize = true;
        lblSqlPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSqlPassword.Location = new Point(246, 154);
        lblSqlPassword.Name = "lblSqlPassword";
        lblSqlPassword.Size = new Size(88, 15);
        lblSqlPassword.TabIndex = 9;
        lblSqlPassword.Text = "SQL Password";

        // txtSqlPassword
        txtSqlPassword.Enabled = false;
        txtSqlPassword.Location = new Point(246, 174);
        txtSqlPassword.Name = "txtSqlPassword";
        txtSqlPassword.Size = new Size(218, 23);
        txtSqlPassword.TabIndex = 10;
        txtSqlPassword.UseSystemPasswordChar = true;

        // chkTrustServerCert
        chkTrustServerCert.AutoSize = true;
        chkTrustServerCert.Checked = true;
        chkTrustServerCert.CheckState = CheckState.Checked;
        chkTrustServerCert.Location = new Point(14, 208);
        chkTrustServerCert.Name = "chkTrustServerCert";
        chkTrustServerCert.Size = new Size(156, 19);
        chkTrustServerCert.TabIndex = 11;
        chkTrustServerCert.Text = "Trust Server Certificate";

        // pnlFirebaseConfig
        pnlFirebaseConfig.BackColor = Color.FromArgb(248, 250, 252);
        pnlFirebaseConfig.BorderStyle = BorderStyle.FixedSingle;
        pnlFirebaseConfig.Controls.Add(txtCollectionName);
        pnlFirebaseConfig.Controls.Add(lblCollectionName);
        pnlFirebaseConfig.Controls.Add(txtDatabaseId);
        pnlFirebaseConfig.Controls.Add(lblDatabaseId);
        pnlFirebaseConfig.Controls.Add(txtProjectId);
        pnlFirebaseConfig.Controls.Add(lblProjectId);
        pnlFirebaseConfig.Controls.Add(btnBrowse);
        pnlFirebaseConfig.Controls.Add(txtCredentialsPath);
        pnlFirebaseConfig.Controls.Add(lblCredentialsPath);
        pnlFirebaseConfig.Location = new Point(20, 124);
        pnlFirebaseConfig.Name = "pnlFirebaseConfig";
        pnlFirebaseConfig.Size = new Size(480, 240);
        pnlFirebaseConfig.TabIndex = 5;
        pnlFirebaseConfig.Visible = false;

        // lblCredentialsPath
        lblCredentialsPath.AutoSize = true;
        lblCredentialsPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCredentialsPath.Location = new Point(14, 14);
        lblCredentialsPath.Name = "lblCredentialsPath";
        lblCredentialsPath.Size = new Size(166, 15);
        lblCredentialsPath.TabIndex = 0;
        lblCredentialsPath.Text = "Service Account JSON Key *";

        // txtCredentialsPath
        txtCredentialsPath.Location = new Point(14, 34);
        txtCredentialsPath.Name = "txtCredentialsPath";
        txtCredentialsPath.PlaceholderText = "e.g., C:\\Keys\\firebase-key.json";
        txtCredentialsPath.Size = new Size(354, 23);
        txtCredentialsPath.TabIndex = 1;

        // btnBrowse
        btnBrowse.BackColor = Color.FromArgb(226, 232, 240);
        btnBrowse.FlatAppearance.BorderSize = 0;
        btnBrowse.FlatStyle = FlatStyle.Flat;
        btnBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBrowse.Location = new Point(376, 33);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(88, 25);
        btnBrowse.TabIndex = 2;
        btnBrowse.Text = "Browse...";
        btnBrowse.UseVisualStyleBackColor = false;
        btnBrowse.Click += btnBrowse_Click;

        // lblProjectId
        lblProjectId.AutoSize = true;
        lblProjectId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProjectId.Location = new Point(14, 70);
        lblProjectId.Name = "lblProjectId";
        lblProjectId.Size = new Size(125, 15);
        lblProjectId.TabIndex = 3;
        lblProjectId.Text = "Firebase Project ID *";

        // txtProjectId
        txtProjectId.Location = new Point(14, 90);
        txtProjectId.Name = "txtProjectId";
        txtProjectId.PlaceholderText = "Auto-filled when you browse the JSON key";
        txtProjectId.Size = new Size(450, 23);
        txtProjectId.TabIndex = 4;

        // lblDatabaseId
        lblDatabaseId.AutoSize = true;
        lblDatabaseId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDatabaseId.Location = new Point(14, 126);
        lblDatabaseId.Name = "lblDatabaseId";
        lblDatabaseId.Size = new Size(141, 15);
        lblDatabaseId.TabIndex = 5;
        lblDatabaseId.Text = "Firestore Database ID";

        // txtDatabaseId
        txtDatabaseId.Location = new Point(14, 146);
        txtDatabaseId.Name = "txtDatabaseId";
        txtDatabaseId.Size = new Size(218, 23);
        txtDatabaseId.TabIndex = 6;
        txtDatabaseId.Text = "(default)";

        // lblCollectionName
        lblCollectionName.AutoSize = true;
        lblCollectionName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCollectionName.Location = new Point(246, 126);
        lblCollectionName.Name = "lblCollectionName";
        lblCollectionName.Size = new Size(110, 15);
        lblCollectionName.TabIndex = 7;
        lblCollectionName.Text = "Collection Name";

        // txtCollectionName
        txtCollectionName.Location = new Point(246, 146);
        txtCollectionName.Name = "txtCollectionName";
        txtCollectionName.Size = new Size(218, 23);
        txtCollectionName.TabIndex = 8;
        txtCollectionName.Text = "residents";

        // btnTestConnection
        btnTestConnection.BackColor = Color.FromArgb(226, 232, 240);
        btnTestConnection.Cursor = Cursors.Hand;
        btnTestConnection.FlatAppearance.BorderSize = 0;
        btnTestConnection.FlatStyle = FlatStyle.Flat;
        btnTestConnection.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTestConnection.ForeColor = Color.FromArgb(30, 41, 59);
        btnTestConnection.Location = new Point(20, 380);
        btnTestConnection.Name = "btnTestConnection";
        btnTestConnection.Size = new Size(140, 34);
        btnTestConnection.TabIndex = 6;
        btnTestConnection.Text = "Test Connection";
        btnTestConnection.UseVisualStyleBackColor = false;
        btnTestConnection.Click += btnTestConnection_Click;

        // btnSave
        btnSave.BackColor = Color.FromArgb(37, 99, 235);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(280, 380);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(130, 34);
        btnSave.TabIndex = 7;
        btnSave.Text = "Save && Connect";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;

        // btnCancel
        btnCancel.BackColor = Color.FromArgb(226, 232, 240);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9.5F);
        btnCancel.Location = new Point(418, 380);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(82, 34);
        btnCancel.TabIndex = 8;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;

        // DatabaseConfigDialog
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 430);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(btnTestConnection);
        Controls.Add(pnlFirebaseConfig);
        Controls.Add(pnlSqlConfig);
        Controls.Add(cmbProvider);
        Controls.Add(lblProvider);
        Controls.Add(lblSubtitle);
        Controls.Add(lblHeader);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DatabaseConfigDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Database Configuration";
        pnlSqlConfig.ResumeLayout(false);
        pnlSqlConfig.PerformLayout();
        pnlFirebaseConfig.ResumeLayout(false);
        pnlFirebaseConfig.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblHeader = null!;
    private Label lblSubtitle = null!;
    private Label lblProvider = null!;
    private ComboBox cmbProvider = null!;
    private Panel pnlSqlConfig = null!;
    private Label lblSqlServer = null!;
    private ComboBox cmbSqlServer = null!;
    private Label lblSqlDatabase = null!;
    private TextBox txtSqlDatabase = null!;
    private Label lblSqlTable = null!;
    private TextBox txtSqlTable = null!;
    private CheckBox chkIntegratedSecurity = null!;
    private Label lblSqlUser = null!;
    private TextBox txtSqlUser = null!;
    private Label lblSqlPassword = null!;
    private TextBox txtSqlPassword = null!;
    private CheckBox chkTrustServerCert = null!;
    private Panel pnlFirebaseConfig = null!;
    private Label lblCredentialsPath = null!;
    private TextBox txtCredentialsPath = null!;
    private Button btnBrowse = null!;
    private Label lblProjectId = null!;
    private TextBox txtProjectId = null!;
    private Label lblDatabaseId = null!;
    private TextBox txtDatabaseId = null!;
    private Label lblCollectionName = null!;
    private TextBox txtCollectionName = null!;
    private Button btnTestConnection = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
}

