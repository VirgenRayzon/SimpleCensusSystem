#nullable enable

namespace SimpleCensusSystem.Forms;

partial class FirebaseConfigDialog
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
        lblCredentialsPath = new Label();
        txtCredentialsPath = new TextBox();
        btnBrowse = new Button();
        lblProjectId = new Label();
        txtProjectId = new TextBox();
        lblDatabaseId = new Label();
        txtDatabaseId = new TextBox();
        lblCollectionName = new Label();
        txtCollectionName = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        // lblHeader
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHeader.ForeColor = Color.FromArgb(30, 58, 95);
        lblHeader.Location = new Point(20, 16);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(256, 21);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Firebase Cloud Firestore Setup";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSubtitle.Location = new Point(20, 42);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(442, 15);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Select your Service Account JSON key downloaded from Firebase Console.";

        // lblCredentialsPath
        lblCredentialsPath.AutoSize = true;
        lblCredentialsPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCredentialsPath.Location = new Point(20, 74);
        lblCredentialsPath.Name = "lblCredentialsPath";
        lblCredentialsPath.Size = new Size(166, 15);
        lblCredentialsPath.TabIndex = 2;
        lblCredentialsPath.Text = "Service Account JSON Key *";

        // txtCredentialsPath
        txtCredentialsPath.Location = new Point(20, 94);
        txtCredentialsPath.Name = "txtCredentialsPath";
        txtCredentialsPath.PlaceholderText = "e.g., C:\\Keys\\firebase-key.json";
        txtCredentialsPath.Size = new Size(370, 23);
        txtCredentialsPath.TabIndex = 3;

        // btnBrowse
        btnBrowse.BackColor = Color.FromArgb(226, 232, 240);
        btnBrowse.FlatAppearance.BorderSize = 0;
        btnBrowse.FlatStyle = FlatStyle.Flat;
        btnBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBrowse.Location = new Point(398, 93);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(88, 25);
        btnBrowse.TabIndex = 4;
        btnBrowse.Text = "Browse...";
        btnBrowse.UseVisualStyleBackColor = false;
        btnBrowse.Click += btnBrowse_Click;

        // lblProjectId
        lblProjectId.AutoSize = true;
        lblProjectId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProjectId.Location = new Point(20, 132);
        lblProjectId.Name = "lblProjectId";
        lblProjectId.Size = new Size(125, 15);
        lblProjectId.TabIndex = 5;
        lblProjectId.Text = "Firebase Project ID *";

        // txtProjectId
        txtProjectId.Location = new Point(20, 152);
        txtProjectId.Name = "txtProjectId";
        txtProjectId.PlaceholderText = "Auto-filled when you browse the JSON key";
        txtProjectId.Size = new Size(466, 23);
        txtProjectId.TabIndex = 6;

        // lblDatabaseId
        lblDatabaseId.AutoSize = true;
        lblDatabaseId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDatabaseId.Location = new Point(20, 190);
        lblDatabaseId.Name = "lblDatabaseId";
        lblDatabaseId.Size = new Size(141, 15);
        lblDatabaseId.TabIndex = 7;
        lblDatabaseId.Text = "Firestore Database ID";

        // txtDatabaseId
        txtDatabaseId.Location = new Point(20, 210);
        txtDatabaseId.Name = "txtDatabaseId";
        txtDatabaseId.Size = new Size(220, 23);
        txtDatabaseId.TabIndex = 8;
        txtDatabaseId.Text = "(default)";

        // lblCollectionName
        lblCollectionName.AutoSize = true;
        lblCollectionName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCollectionName.Location = new Point(266, 190);
        lblCollectionName.Name = "lblCollectionName";
        lblCollectionName.Size = new Size(110, 15);
        lblCollectionName.TabIndex = 9;
        lblCollectionName.Text = "Collection Name";

        // txtCollectionName
        txtCollectionName.Location = new Point(266, 210);
        txtCollectionName.Name = "txtCollectionName";
        txtCollectionName.Size = new Size(220, 23);
        txtCollectionName.TabIndex = 10;
        txtCollectionName.Text = "residents";

        // btnSave
        btnSave.BackColor = Color.FromArgb(37, 99, 235);
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(272, 256);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(124, 34);
        btnSave.TabIndex = 11;
        btnSave.Text = "Save && Connect";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;

        // btnCancel
        btnCancel.BackColor = Color.FromArgb(226, 232, 240);
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9.5F);
        btnCancel.Location = new Point(404, 256);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(82, 34);
        btnCancel.TabIndex = 12;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;

        // FirebaseConfigDialog
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(508, 308);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(txtCollectionName);
        Controls.Add(lblCollectionName);
        Controls.Add(txtDatabaseId);
        Controls.Add(lblDatabaseId);
        Controls.Add(txtProjectId);
        Controls.Add(lblProjectId);
        Controls.Add(btnBrowse);
        Controls.Add(txtCredentialsPath);
        Controls.Add(lblCredentialsPath);
        Controls.Add(lblSubtitle);
        Controls.Add(lblHeader);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FirebaseConfigDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Firebase Configuration";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblHeader = null!;
    private Label lblSubtitle = null!;
    private Label lblCredentialsPath = null!;
    private TextBox txtCredentialsPath = null!;
    private Button btnBrowse = null!;
    private Label lblProjectId = null!;
    private TextBox txtProjectId = null!;
    private Label lblDatabaseId = null!;
    private TextBox txtDatabaseId = null!;
    private Label lblCollectionName = null!;
    private TextBox txtCollectionName = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
}
