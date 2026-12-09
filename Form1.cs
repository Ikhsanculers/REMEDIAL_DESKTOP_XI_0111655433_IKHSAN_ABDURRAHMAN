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
            LoadData();
        }

        private void LoadData(string keyword = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT id_antrean, kode_antrean, nama_pelanggan, nama_menu, jumlah, total_harga, status_ambil " +
                                 "FROM tb_antrean_kopi ";

                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        sql += "WHERE nama_pelanggan LIKE @key OR kode_antrean LIKE @key ";
                    }

                    sql += "ORDER BY id_antrean DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(keyword))
                        {
                            cmd.Parameters.AddWithValue("@key", "%" + keyword.Trim() + "%");
                        }

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvAntrean.DataSource = dt;

                        if (dgvAntrean.Columns["id_antrean"] != null)
                            dgvAntrean.Columns["id_antrean"].Visible = false;

                        dgvAntrean.Columns["kode_antrean"].HeaderText = "Kode Antrean";
                        dgvAntrean.Columns["nama_pelanggan"].HeaderText = "Nama Pelanggan";
                        dgvAntrean.Columns["nama_menu"].HeaderText = "Nama Menu";
                        dgvAntrean.Columns["jumlah"].HeaderText = "Jumlah";
                        dgvAntrean.Columns["total_harga"].HeaderText = "Total Harga";
                        dgvAntrean.Columns["status_ambil"].HeaderText = "Status Ambil";

                        dgvAntrean.Columns["total_harga"].DefaultCellStyle.Format = "N0";
                        dgvAntrean.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        int totalAntrean = dt.Rows.Count;
                        long totalNilai = 0;

                        foreach (DataGridViewRow row in dgvAntrean.Rows)
                        {
                            if (row.IsNewRow) continue;

                            if (row.Cells["total_harga"].Value != null)
                            {
                                totalNilai += Convert.ToInt64(row.Cells["total_harga"].Value);
                            }

                            string status = row.Cells["status_ambil"].Value?.ToString();
                            if (status == "Menunggu")
                            {
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                            }
                            else
                            {
                                row.DefaultCellStyle.BackColor = Color.White;
                            }
                        }

                        lblTotalAntrean.Text = $"Total Antrean: {totalAntrean} Data";
                        lblTotalNilai.Text = $"Total Nilai: Rp {totalNilai:N0}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void btnSimpan_Click_1(object sender, EventArgs e)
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
                    string sql = "INSERT INTO tb_antrean_kopi (kode_antrean, nama_pelanggan, nama_menu, jumlah, total_harga, status_ambil) " +
                                 "VALUES (@kode, @pelanggan, @menu, @jumlah, @harga, 'Menunggu')";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@kode", txtKodeAntrean.Text.Trim());
                        cmd.Parameters.AddWithValue("@pelanggan", txtNamaPelanggan.Text.Trim());
                        cmd.Parameters.AddWithValue("@menu", txtNamaMenu.Text.Trim());
                        cmd.Parameters.AddWithValue("@jumlah", jumlah);
                        cmd.Parameters.AddWithValue("@harga", totalHarga);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data antrean berhasil ditambahkan !", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BersihkanInput();
                LoadData();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Kode antrean sudah terdaftar !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Terjadi kesalahan database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAntrean_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAntrean.Rows[e.RowIndex];
                if (row.Cells["id_antrean"].Value != null && row.Cells["id_antrean"].Value != DBNull.Value)
                {
                    selectedId = Convert.ToInt32(row.Cells["id_antrean"].Value);
                    txtKodeAntrean.Text = row.Cells["kode_antrean"].Value?.ToString() ?? "";
                    txtNamaPelanggan.Text = row.Cells["nama_pelanggan"].Value?.ToString() ?? "";
                    txtNamaMenu.Text = row.Cells["nama_menu"].Value?.ToString() ?? "";
                    txtJumlah.Text = row.Cells["jumlah"].Value?.ToString() ?? "";
                    txtTotalHarga.Text = row.Cells["total_harga"].Value?.ToString() ?? "";
                }
            }
        }

        private void btnHapus_Click_1(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pilih data antrean yang ingin dihapus terlebih dahulu !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus antrean ini ?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        string sql = "DELETE FROM tb_antrean_kopi WHERE id_antrean = @id";

                        using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Data antrean berhasil dihapus !", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BersihkanInput();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBersihkan_Click_1(object sender, EventArgs e)
        {
            BersihkanInput();
        }

        private void btnCari_Click_1(object sender, EventArgs e)
        {
            LoadData(txtCari.Text);
        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            txtCari.Clear();
            LoadData();
        }
    }
}
