namespace REMEDIAL_DESKTOP_XI_0111655433_IKHSAN_ABDURRAHMAN
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtKodeAntrean = new System.Windows.Forms.TextBox();
            this.txtNamaPelanggan = new System.Windows.Forms.TextBox();
            this.txtNamaMenu = new System.Windows.Forms.TextBox();
            this.txtJumlah = new System.Windows.Forms.TextBox();
            this.txtTotalHarga = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.dgvAntrean = new System.Windows.Forms.DataGridView();
            this.Kode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nama_pelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nama_menu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jumlah = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.total_harga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status_ambil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.lblTotalAntrean = new System.Windows.Forms.Label();
            this.lblTotalNilai = new System.Windows.Forms.Label();
            this.btnCari = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnBersihkan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrean)).BeginInit();
            this.SuspendLayout();
            // 
            // txtKodeAntrean
            // 
            this.txtKodeAntrean.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKodeAntrean.Location = new System.Drawing.Point(12, 55);
            this.txtKodeAntrean.Name = "txtKodeAntrean";
            this.txtKodeAntrean.Size = new System.Drawing.Size(160, 20);
            this.txtKodeAntrean.TabIndex = 0;
            // 
            // txtNamaPelanggan
            // 
            this.txtNamaPelanggan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNamaPelanggan.Location = new System.Drawing.Point(12, 122);
            this.txtNamaPelanggan.Name = "txtNamaPelanggan";
            this.txtNamaPelanggan.Size = new System.Drawing.Size(160, 20);
            this.txtNamaPelanggan.TabIndex = 1;
            // 
            // txtNamaMenu
            // 
            this.txtNamaMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNamaMenu.Location = new System.Drawing.Point(12, 194);
            this.txtNamaMenu.Name = "txtNamaMenu";
            this.txtNamaMenu.Size = new System.Drawing.Size(160, 20);
            this.txtNamaMenu.TabIndex = 2;
            // 
            // txtJumlah
            // 
            this.txtJumlah.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJumlah.Location = new System.Drawing.Point(12, 268);
            this.txtJumlah.Name = "txtJumlah";
            this.txtJumlah.Size = new System.Drawing.Size(160, 20);
            this.txtJumlah.TabIndex = 3;
            // 
            // txtTotalHarga
            // 
            this.txtTotalHarga.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalHarga.Location = new System.Drawing.Point(12, 340);
            this.txtTotalHarga.Name = "txtTotalHarga";
            this.txtTotalHarga.Size = new System.Drawing.Size(160, 20);
            this.txtTotalHarga.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Kode Antrean";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nama Pelanggan";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 178);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Nama Menu";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 252);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Jumlah";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 324);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Total Harga";
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.Color.Lime;
            this.btnSimpan.Location = new System.Drawing.Point(12, 381);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(77, 39);
            this.btnSimpan.TabIndex = 10;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = false;
            // 
            // btnHapus
            // 
            this.btnHapus.BackColor = System.Drawing.Color.Red;
            this.btnHapus.Location = new System.Drawing.Point(95, 381);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(77, 39);
            this.btnHapus.TabIndex = 11;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = false;
            // 
            // dgvAntrean
            // 
            this.dgvAntrean.AllowUserToAddRows = false;
            this.dgvAntrean.AllowUserToDeleteRows = false;
            this.dgvAntrean.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAntrean.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Kode,
            this.nama_pelanggan,
            this.nama_menu,
            this.jumlah,
            this.total_harga,
            this.status_ambil});
            this.dgvAntrean.Location = new System.Drawing.Point(215, 55);
            this.dgvAntrean.Name = "dgvAntrean";
            this.dgvAntrean.ReadOnly = true;
            this.dgvAntrean.RowHeadersVisible = false;
            this.dgvAntrean.Size = new System.Drawing.Size(604, 305);
            this.dgvAntrean.TabIndex = 12;
            // 
            // Kode
            // 
            this.Kode.HeaderText = "Kode";
            this.Kode.Name = "Kode";
            this.Kode.ReadOnly = true;
            // 
            // nama_pelanggan
            // 
            this.nama_pelanggan.HeaderText = "Nama Pelanggan";
            this.nama_pelanggan.Name = "nama_pelanggan";
            this.nama_pelanggan.ReadOnly = true;
            // 
            // nama_menu
            // 
            this.nama_menu.HeaderText = "Nama Menu";
            this.nama_menu.Name = "nama_menu";
            this.nama_menu.ReadOnly = true;
            // 
            // jumlah
            // 
            this.jumlah.HeaderText = "Jumlah";
            this.jumlah.Name = "jumlah";
            this.jumlah.ReadOnly = true;
            // 
            // total_harga
            // 
            this.total_harga.HeaderText = "Total Harga";
            this.total_harga.Name = "total_harga";
            this.total_harga.ReadOnly = true;
            // 
            // status_ambil
            // 
            this.status_ambil.HeaderText = "Status Ambil";
            this.status_ambil.Name = "status_ambil";
            this.status_ambil.ReadOnly = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(190, 24);
            this.label6.TabIndex = 13;
            this.label6.Text = "Dashboard Antrean";
            // 
            // txtCari
            // 
            this.txtCari.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCari.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtCari.Location = new System.Drawing.Point(215, 29);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(186, 20);
            this.txtCari.TabIndex = 14;
            this.txtCari.Text = "Search...";
            // 
            // lblTotalAntrean
            // 
            this.lblTotalAntrean.AutoSize = true;
            this.lblTotalAntrean.Location = new System.Drawing.Point(573, 32);
            this.lblTotalAntrean.Name = "lblTotalAntrean";
            this.lblTotalAntrean.Size = new System.Drawing.Size(85, 13);
            this.lblTotalAntrean.TabIndex = 15;
            this.lblTotalAntrean.Text = "Total antrean : 0";
            // 
            // lblTotalNilai
            // 
            this.lblTotalNilai.AutoSize = true;
            this.lblTotalNilai.Location = new System.Drawing.Point(699, 32);
            this.lblTotalNilai.Name = "lblTotalNilai";
            this.lblTotalNilai.Size = new System.Drawing.Size(67, 13);
            this.lblTotalNilai.TabIndex = 16;
            this.lblTotalNilai.Text = "Total nilai : 0";
            // 
            // btnCari
            // 
            this.btnCari.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnCari.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCari.Location = new System.Drawing.Point(407, 29);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(77, 20);
            this.btnCari.TabIndex = 17;
            this.btnCari.Text = "Cari";
            this.btnCari.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(490, 29);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(77, 20);
            this.btnReset.TabIndex = 18;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // btnBersihkan
            // 
            this.btnBersihkan.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnBersihkan.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBersihkan.Location = new System.Drawing.Point(178, 381);
            this.btnBersihkan.Name = "btnBersihkan";
            this.btnBersihkan.Size = new System.Drawing.Size(80, 39);
            this.btnBersihkan.TabIndex = 19;
            this.btnBersihkan.Text = "Bersihkan";
            this.btnBersihkan.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 450);
            this.Controls.Add(this.btnBersihkan);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCari);
            this.Controls.Add(this.lblTotalNilai);
            this.Controls.Add(this.lblTotalAntrean);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dgvAntrean);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTotalHarga);
            this.Controls.Add(this.txtJumlah);
            this.Controls.Add(this.txtNamaMenu);
            this.Controls.Add(this.txtNamaPelanggan);
            this.Controls.Add(this.txtKodeAntrean);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrean)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKodeAntrean;
        private System.Windows.Forms.TextBox txtNamaPelanggan;
        private System.Windows.Forms.TextBox txtNamaMenu;
        private System.Windows.Forms.TextBox txtJumlah;
        private System.Windows.Forms.TextBox txtTotalHarga;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvAntrean;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.Label lblTotalAntrean;
        private System.Windows.Forms.Label lblTotalNilai;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnBersihkan;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kode;
        private System.Windows.Forms.DataGridViewTextBoxColumn nama_pelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn nama_menu;
        private System.Windows.Forms.DataGridViewTextBoxColumn jumlah;
        private System.Windows.Forms.DataGridViewTextBoxColumn total_harga;
        private System.Windows.Forms.DataGridViewTextBoxColumn status_ambil;
    }
}

