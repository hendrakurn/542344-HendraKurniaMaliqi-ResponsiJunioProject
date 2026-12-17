using System.Data;
using Npgsql;

namespace TemplateResponsi;

public partial class Form1 : Form
{
    private int selectedId = 0;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        if (cbStatusKontrak.Items.Count > 0)
            cbStatusKontrak.SelectedIndex = 0;

        LoadProyek();
        dgvData.DataSource = null;
    }

    private void btnLoad_Click(object? sender, EventArgs e)
    {
        LoadData();
    }

    private void LoadProyek()
    {
        try
        {
            var dt = Db.Query("SELECT id_proyek, nama_proyek FROM proyek ORDER BY id_proyek");
            cbProyek.DataSource = dt;
            cbProyek.DisplayMember = "nama_proyek";
            cbProyek.ValueMember = "id_proyek";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"gagal memuat data proyek: {ex.Message}", "error");
        }
    }

    private void LoadData()
    {
        try
        {
            var dt = Db.Query("SELECT * FROM fn_select()");
            var rows = new List<object>();

            foreach (DataRow row in dt.Rows)
            {
                string statusKontrak = row["status_kontrak"].ToString() ?? "fulltime";
                bool isFreelance = statusKontrak.Trim().Equals("freelance", StringComparison.OrdinalIgnoreCase);
                Developer dev = isFreelance ? new DeveloperFreelance() : new DeveloperFulltime();
                dev.Id = Convert.ToInt32(row["id_dev"]);
                dev.IdProyek = Convert.ToInt32(row["id_proyek"]);
                dev.NamaProyek = row["nama_proyek"].ToString() ?? string.Empty;
                dev.NamaDev = row["nama_dev"].ToString() ?? string.Empty;
                dev.StatusKontrak = statusKontrak;
                dev.FiturSelesai = Convert.ToInt32(row["fitur_selesai"]);
                dev.JumlahBug = Convert.ToInt32(row["jumlah_bug"]);

                rows.Add(new
                {
                    dev.Id,
                    dev.IdProyek,
                    Proyek = dev.NamaProyek,
                    NamaDeveloper = dev.NamaDev,
                    StatusKontrak = dev.StatusKontrak,
                    FiturSelesai = dev.FiturSelesai,
                    JumlahBug = dev.JumlahBug,
                    SkorPerforma = dev.HitungSkorPerforma(),
                    TotalGaji = dev.HitungTotalGaji()
                });
            }

            dgvData.DataSource = rows;

            if (dgvData.Columns["IdProyek"] is not null)
                dgvData.Columns["IdProyek"]!.Visible = false;
            if (dgvData.Columns["NamaDeveloper"] is not null)
                dgvData.Columns["NamaDeveloper"]!.HeaderText = "Nama Developer";
            if (dgvData.Columns["StatusKontrak"] is not null)
                dgvData.Columns["StatusKontrak"]!.HeaderText = "Status Kontrak";
            if (dgvData.Columns["FiturSelesai"] is not null)
                dgvData.Columns["FiturSelesai"]!.HeaderText = "Fitur Selesai";
            if (dgvData.Columns["JumlahBug"] is not null)
                dgvData.Columns["JumlahBug"]!.HeaderText = "Jumlah Bug";
            if (dgvData.Columns["SkorPerforma"] is not null)
                dgvData.Columns["SkorPerforma"]!.HeaderText = "Skor Performa";
            if (dgvData.Columns["TotalGaji"] is not null)
            {
                dgvData.Columns["TotalGaji"]!.HeaderText = "Total Gaji";
                dgvData.Columns["TotalGaji"]!.DefaultCellStyle.Format = "N0";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"gagal memuat data performa tim: {ex.Message}", "Error");
        }
    }

    private bool TryReadInput(
        out int idProyek,
        out string namaDev,
        out string statusKontrak,
        out int fiturSelesai,
        out int jumlahBug)
    {
        idProyek = 0;
        namaDev = txtNamaDev.Text.Trim();
        statusKontrak = cbStatusKontrak.SelectedItem?.ToString() ?? string.Empty;
        fiturSelesai = 0;
        jumlahBug = 0;

        if (cbProyek.SelectedValue is null)
        {
            MessageBox.Show("pilih proyek terlebih dahulu.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(namaDev) || string.IsNullOrWhiteSpace(statusKontrak))
        {
            MessageBox.Show("Nama Developer dan Status Kontrak wajib diisi.");
            return false;
        }

        if (!int.TryParse(txtFiturSelesai.Text.Trim(), out fiturSelesai) || fiturSelesai < 0 ||
            !int.TryParse(txtJumlahBug.Text.Trim(), out jumlahBug) || jumlahBug < 0)
        {
            MessageBox.Show("Fitur Selesai dan Jumlah Bug harus berupa angka bulat >= 0.");
            return false;
        }

        idProyek = Convert.ToInt32(cbProyek.SelectedValue);
        return true;
    }

    private void ResetForm()
    {
        selectedId = 0;
        txtNamaDev.Clear();
        txtFiturSelesai.Clear();
        txtJumlahBug.Clear();
        if (cbProyek.Items.Count > 0) cbProyek.SelectedIndex = 0;
        if (cbStatusKontrak.Items.Count > 0) cbStatusKontrak.SelectedIndex = 0;
        dgvData.ClearSelection();
    }

    private void dgvData_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgvData.Rows[e.RowIndex];
        selectedId = Convert.ToInt32(row.Cells["Id"].Value);
        cbProyek.SelectedValue = Convert.ToInt32(row.Cells["IdProyek"].Value);
        txtNamaDev.Text = row.Cells["NamaDeveloper"].Value?.ToString() ?? string.Empty;

        string status = row.Cells["StatusKontrak"].Value?.ToString()?.Trim() ?? "fulltime";
        cbStatusKontrak.SelectedItem = status.Equals("freelance", StringComparison.OrdinalIgnoreCase)
            ? "freelance"
            : "fulltime";

        txtFiturSelesai.Text = row.Cells["FiturSelesai"].Value?.ToString() ?? "0";
        txtJumlahBug.Text = row.Cells["JumlahBug"].Value?.ToString() ?? "0";
    }

    private void btnInsert_Click(object? sender, EventArgs e)
    {
        if (!TryReadInput(out int idProyek, out string namaDev, out string statusKontrak, out int fiturSelesai, out int jumlahBug))
            return;

        try
        {
            Db.Exec(
                "SELECT fn_insert(@id_proyek, @nama_dev, @status_kontrak, @fitur_selesai, @jumlah_bug)",
                new NpgsqlParameter("@id_proyek", idProyek),
                new NpgsqlParameter("@nama_dev", namaDev),
                new NpgsqlParameter("@status_kontrak", statusKontrak),
                new NpgsqlParameter("@fitur_selesai", fiturSelesai),
                new NpgsqlParameter("@jumlah_bug", jumlahBug)
            );

            LoadData();
            ResetForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"gagal insert: {ex.Message}", "Error");
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Pilih data developer di tabel terlebih dahulu.");
            return;
        }

        if (!TryReadInput(out int idProyek, out string namaDev, out string statusKontrak, out int fiturSelesai, out int jumlahBug))
            return;

        try
        {
            Db.Exec(
                "SELECT fn_update(@id_dev, @id_proyek, @nama_dev, @status_kontrak, @fitur_selesai, @jumlah_bug)",
                new NpgsqlParameter("@id_dev", selectedId),
                new NpgsqlParameter("@id_proyek", idProyek),
                new NpgsqlParameter("@nama_dev", namaDev),
                new NpgsqlParameter("@status_kontrak", statusKontrak),
                new NpgsqlParameter("@fitur_selesai", fiturSelesai),
                new NpgsqlParameter("@jumlah_bug", jumlahBug)
            );

            LoadData();
            ResetForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Gagal update: {ex.Message}", "Error");
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Pilih data developer di tabel terlebih dahulu.");
            return;
        }

        var confirm = MessageBox.Show("Hapus data developer terpilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            Db.Exec(
                "SELECT fn_delete(@id_dev)",
                new NpgsqlParameter("@id_dev", selectedId)
            );

            LoadData();
            ResetForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Gagal delete: {ex.Message}", "Error");
        }
    }

    private void btnReset_Click(object? sender, EventArgs e)
    {
        ResetForm();
    }
}
