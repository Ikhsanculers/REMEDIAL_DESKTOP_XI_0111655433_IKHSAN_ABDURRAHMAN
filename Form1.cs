using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REMEDIAL_DESKTOP_XI_0111655433_IKHSAN_ABDURRAHMAN
{
    public partial class Form1 : Form
    {
        private readonly string connStr = "Server=localhost;Port=3306;Database=db_kopi_remedial_desktop;User=root;Password=;";
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void TampilData(string keyword = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT kode_antrean, nama_pelanggan, nama_menu, jumlah, total_harga, status_ambil FROM tb_antrean_kopi";

                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        sql += " WHERE nama_pelanggan LIKE @keyword OR kode_antrean LIKE @keyword";
                    }

                    sql += " ORDER BY id_antrean DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(keyword))
                        {
                            cmd.Parameters.AddWithValue("@keyword", "%" + keyword.Trim() + "%");
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvAntrean.AutoGenerateColumns = false;
                            dgvAntrean.AllowUserToAddRows = false;

                            string[] namaKolom = { "kode_antrean", "nama_pelanggan", "nama_menu", "jumlah", "total_harga", "status_ambil" };
                            for (int i = 0; i < dgvAntrean.Columns.Count && i < namaKolom.Length; i++)
                            {
                                if (string.IsNullOrEmpty(dgvAntrean.Columns[i].DataPropertyName))
                                {
                                    dgvAntrean.Columns[i].DataPropertyName = namaKolom[i];
                                }
                            }

                            dgvAntrean.DataSource = dt;

                            long totalNilai = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["total_harga"] != DBNull.Value)
                                {
                                    totalNilai += Convert.ToInt64(row["total_harga"]);
                                }
                            }

                            lblTotalAntrean.Text = $"Total Antrean: {dt.Rows.Count} Data";
                            lblTotalNilai.Text = $"Total Nilai: Rp {totalNilai.ToString("N0", new CultureInfo("id-ID"))}";

                            WarnaiBarisStatus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void WarnaiBarisStatus()
        {
            foreach (DataGridViewRow row in dgvAntrean.Rows)
            {
                if (row.IsNewRow) continue;

                string status = row.Cells["status_ambil"].Value?.ToString() ?? "";
                if (status == "Menunggu")
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else if (status == "Sudah Diambil")
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void dgvAntrean_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            WarnaiBarisStatus();
        }

        private void BersihkanInput()
        {
            txtKodeAntrean.Clear();
            txtNamaPelanggan.Clear();
            txtNamaMenu.Clear();
            txtJumlah.Clear();
            txtTotalHarga.Clear();
            selectedId = -1;
            dgvAntrean.ClearSelection();
            txtKodeAntrean.Focus();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKodeAntrean.Text) ||
                string.IsNullOrWhiteSpace(txtNamaPelanggan.Text) ||
                string.IsNullOrWhiteSpace(txtNamaMenu.Text) ||
                string.IsNullOrWhiteSpace(txtJumlah.Text) ||
                string.IsNullOrWhiteSpace(txtTotalHarga.Text))
            {
                MessageBox.Show("Semua field wajib diisi !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtJumlah.Text.Trim(), out int jumlah) || jumlah <= 0 ||
                !int.TryParse(txtTotalHarga.Text.Trim(), out int totalHarga) || totalHarga <= 0)
            {
                MessageBox.Show("Jumlah dan total harga harus berupa angka lebih dari 0 !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string cekSql = "SELECT COUNT(*) FROM tb_antrean_kopi WHERE kode_antrean = @kode";
                    using (MySqlCommand cekCmd = new MySqlCommand(cekSql, conn))
                    {
                        cekCmd.Parameters.AddWithValue("@kode", txtKodeAntrean.Text.Trim());
                        int count = Convert.ToInt32(cekCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Kode antrean sudah terdaftar !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertSql = @"INSERT INTO tb_antrean_kopi (kode_antrean, nama_pelanggan, nama_menu, jumlah, total_harga, status_ambil) 
                                         VALUES (@kode, @pelanggan, @menu, @jumlah, @total, 'Menunggu')";

                    using (MySqlCommand cmd = new MySqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@kode", txtKodeAntrean.Text.Trim());
                        cmd.Parameters.AddWithValue("@pelanggan", txtNamaPelanggan.Text.Trim());
                        cmd.Parameters.AddWithValue("@menu", txtNamaMenu.Text.Trim());
                        cmd.Parameters.AddWithValue("@jumlah", jumlah);
                        cmd.Parameters.AddWithValue("@total", totalHarga);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data antrean berhasil ditambahkan !", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BersihkanInput();
                    TampilData();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Kode antrean sudah terdaftar !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menyimpan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAntrean_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAntrean.Rows[e.RowIndex];
                if (row.Cells["id_antrean"].Value != null && row.Cells["id_antrean"].Value != DBNull.Value)
                {
                    selectedId = Convert.ToInt32(row.Cells["id_antrean"].Value);
                }
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pilih data antrean yang ingin dihapus terlebih dahulu !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show("Apakah Anda yakin ingin menghapus antrean ini ?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))

                    {
                        conn.Open();
                        string deleteSql = "DELETE FROM tb_antrean_kopi WHERE id_antrean = @id";
                        using (MySqlCommand cmd = new MySqlCommand(deleteSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Data antrean berhasil dihapus !", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BersihkanInput();
                    TampilData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanInput();
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            TampilData(txtCari.Text);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCari.Clear();
            TampilData();
        }
    }
}
