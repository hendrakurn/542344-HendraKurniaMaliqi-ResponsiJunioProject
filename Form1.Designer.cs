namespace TemplateResponsi;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private GroupBox gbDataDeveloper = null!;
    private Label lblNamaDev = null!;
    private TextBox txtNamaDev = null!;
    private Label lblProyek = null!;
    private ComboBox cbProyek = null!;
    private Label lblStatusKontrak = null!;
    private ComboBox cbStatusKontrak = null!;

    private GroupBox gbDataKinerja = null!;
    private Label lblFiturSelesai = null!;
    private TextBox txtFiturSelesai = null!;
    private Label lblJumlahBug = null!;
    private TextBox txtJumlahBug = null!;

    private Button btnLoad = null!;
    private Button btnInsert = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnReset = null!;

    private GroupBox gbPerformaTim = null!;
    private DataGridView dgvData = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        gbDataDeveloper = new GroupBox();
        lblNamaDev = new Label();
        txtNamaDev = new TextBox();
        lblProyek = new Label();
        cbProyek = new ComboBox();
        lblStatusKontrak = new Label();
        cbStatusKontrak = new ComboBox();
        gbDataKinerja = new GroupBox();
        lblFiturSelesai = new Label();
        txtFiturSelesai = new TextBox();
        lblJumlahBug = new Label();
        txtJumlahBug = new TextBox();
        btnLoad = new Button();
        btnInsert = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnReset = new Button();
        gbPerformaTim = new GroupBox();
        dgvData = new DataGridView();
        gbDataDeveloper.SuspendLayout();
        gbDataKinerja.SuspendLayout();
        gbPerformaTim.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
        SuspendLayout();
  
        gbDataDeveloper.Controls.Add(lblNamaDev);
        gbDataDeveloper.Controls.Add(txtNamaDev);
        gbDataDeveloper.Controls.Add(lblProyek);
        gbDataDeveloper.Controls.Add(cbProyek);
        gbDataDeveloper.Controls.Add(lblStatusKontrak);
        gbDataDeveloper.Controls.Add(cbStatusKontrak);
        gbDataDeveloper.Location = new Point(20, 16);
        gbDataDeveloper.Name = "gbDataDeveloper";
        gbDataDeveloper.Size = new Size(460, 130);
        gbDataDeveloper.TabIndex = 0;
        gbDataDeveloper.TabStop = false;
        gbDataDeveloper.Text = "Data Developer";

        lblNamaDev.Location = new Point(16, 28);
        lblNamaDev.Name = "lblNamaDev";
        lblNamaDev.Size = new Size(115, 20);
        lblNamaDev.TabIndex = 0;
        lblNamaDev.Text = "Nama Developer";

        txtNamaDev.Location = new Point(140, 25);
        txtNamaDev.Name = "txtNamaDev";
        txtNamaDev.Size = new Size(295, 23);
        txtNamaDev.TabIndex = 1;

        lblProyek.Location = new Point(16, 61);
        lblProyek.Name = "lblProyek";
        lblProyek.Size = new Size(115, 20);
        lblProyek.TabIndex = 2;
        lblProyek.Text = "Pilih Proyek";
 
        cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
        cbProyek.Location = new Point(140, 58);
        cbProyek.Name = "cbProyek";
        cbProyek.Size = new Size(295, 23);
        cbProyek.TabIndex = 3;

        lblStatusKontrak.Location = new Point(16, 94);
        lblStatusKontrak.Name = "lblStatusKontrak";
        lblStatusKontrak.Size = new Size(115, 20);
        lblStatusKontrak.TabIndex = 4;
        lblStatusKontrak.Text = "Status Kontrak";

        cbStatusKontrak.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatusKontrak.Items.AddRange(new object[] { "fulltime", "freelance" });
        cbStatusKontrak.Location = new Point(140, 91);
        cbStatusKontrak.Name = "cbStatusKontrak";
        cbStatusKontrak.Size = new Size(295, 23);
        cbStatusKontrak.TabIndex = 5;

        gbDataKinerja.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gbDataKinerja.Controls.Add(lblFiturSelesai);
        gbDataKinerja.Controls.Add(txtFiturSelesai);
        gbDataKinerja.Controls.Add(lblJumlahBug);
        gbDataKinerja.Controls.Add(txtJumlahBug);
        gbDataKinerja.Location = new Point(500, 16);
        gbDataKinerja.Name = "gbDataKinerja";
        gbDataKinerja.Size = new Size(360, 130);
        gbDataKinerja.TabIndex = 1;
        gbDataKinerja.TabStop = false;
        gbDataKinerja.Text = "Data Kinerja";

        lblFiturSelesai.Location = new Point(16, 36);
        lblFiturSelesai.Name = "lblFiturSelesai";
        lblFiturSelesai.Size = new Size(105, 20);
        lblFiturSelesai.TabIndex = 0;
        lblFiturSelesai.Text = "Fitur Selesai";

        txtFiturSelesai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtFiturSelesai.Location = new Point(130, 33);
        txtFiturSelesai.Name = "txtFiturSelesai";
        txtFiturSelesai.Size = new Size(205, 23);
        txtFiturSelesai.TabIndex = 1;

        lblJumlahBug.Location = new Point(16, 76);
        lblJumlahBug.Name = "lblJumlahBug";
        lblJumlahBug.Size = new Size(105, 20);
        lblJumlahBug.TabIndex = 2;
        lblJumlahBug.Text = "Jumlah Bug";
 
        txtJumlahBug.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtJumlahBug.Location = new Point(130, 73);
        txtJumlahBug.Name = "txtJumlahBug";
        txtJumlahBug.Size = new Size(205, 23);
        txtJumlahBug.TabIndex = 3;
 
        btnLoad.Location = new Point(20, 158);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(95, 32);
        btnLoad.TabIndex = 2;
        btnLoad.Text = "Load";
        btnLoad.Click += btnLoad_Click;

        btnInsert.Location = new Point(125, 158);
        btnInsert.Name = "btnInsert";
        btnInsert.Size = new Size(95, 32);
        btnInsert.TabIndex = 3;
        btnInsert.Text = "Insert";
        btnInsert.Click += btnInsert_Click;

        btnUpdate.Location = new Point(230, 158);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(95, 32);
        btnUpdate.TabIndex = 4;
        btnUpdate.Text = "Update";
 
        btnDelete.Location = new Point(335, 158);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(95, 32);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Delete";
        btnDelete.Click += btnDelete_Click;

        btnReset.Location = new Point(440, 158);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(95, 32);
        btnReset.TabIndex = 6;
        btnReset.Text = "Reset";
        btnReset.Click += btnReset_Click;
        gbPerformaTim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gbPerformaTim.Controls.Add(dgvData);
        gbPerformaTim.Location = new Point(20, 202);
        gbPerformaTim.Name = "gbPerformaTim";
        gbPerformaTim.Size = new Size(840, 330);
        gbPerformaTim.TabIndex = 7;
        gbPerformaTim.TabStop = false;
        gbPerformaTim.Text = "Daftar Performa Tim";

        dgvData.AllowUserToAddRows = false;
        dgvData.AllowUserToDeleteRows = false;
        dgvData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvData.Location = new Point(12, 24);
        dgvData.MultiSelect = false;
        dgvData.Name = "dgvData";
        dgvData.ReadOnly = true;
        dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvData.Size = new Size(816, 294);
        dgvData.TabIndex = 0;
        dgvData.CellClick += dgvData_CellClick;

        ClientSize = new Size(880, 550);
        Controls.Add(gbDataDeveloper);
        Controls.Add(gbDataKinerja);
        Controls.Add(btnLoad);
        Controls.Add(btnInsert);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Controls.Add(btnReset);
        Controls.Add(gbPerformaTim);
        MinimumSize = new Size(880, 550);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Developer Team Performance Tracker";
        Load += Form1_Load;
        gbDataDeveloper.ResumeLayout(false);
        gbDataDeveloper.PerformLayout();
        gbDataKinerja.ResumeLayout(false);
        gbDataKinerja.PerformLayout();
        gbPerformaTim.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
        ResumeLayout(false);
    }
}
