using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace SMKMart2
{
    public partial class FormTambahBarang : Form
    {
        private string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Barang.txt");

        public FormTambahBarang()
        {
            InitializeComponent();
            txtid.Clear();
            txtid.Focus();
            txtid.KeyDown += txtid_KeyDown;

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "");
            }

            txtid.Text = GenerateIdUnik();
            if (cmbkategori.Items.Count > 0)
            {
                cmbkategori.SelectedIndex = 0;
            }

        }

        private void txtid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtnama.Focus();
            }
        }

        private void MuatDaftarKategori()
        {
           
            // Kategori bawaan awal (sesuaikan dengan nama ComboBox milikmu, misal cmbKategori / comboBox1)
            string[] kategoriDefault = { "Makanan", "Minuman", "ATK", "Kebutuhan Rumah" };
            foreach (string kat in kategoriDefault)
            {
                if (!cmbkategori.Items.Contains(kat))
                    cmbkategori.Items.Add(kat);
            }

            // Tambahkan juga kategori yang sudah pernah disimpan di Barang.txt
            if (File.Exists(filePath))
            {
                foreach (string baris in File.ReadAllLines(filePath))
                {
                    if (string.IsNullOrWhiteSpace(baris)) continue;
                    string[] data = baris.Split('|');
                    if (data.Length >= 3)
                    {
                        string katFile = data[2].Trim();
                        if (!string.IsNullOrEmpty(katFile) && !cmbkategori.Items.Contains(katFile))
                        {
                            cmbkategori.Items.Add(katFile);
                        }
                    }
                }
            }
        }
    
        private string GenerateIdUnik()
        {
            Random rnd = new Random();
            string idBaru;
            string[] barisAda = File.ReadAllLines(filePath);

            do
            {
                idBaru = "BRG-" + rnd.Next(1000, 9999);
            }
            while (barisAda.Any(b => b.StartsWith(idBaru + "|")));

            return idBaru;
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnsimpan_Click_1(object sender, EventArgs e)
        {
            string kategori = cmbkategori.Text.Trim();

            if (string.IsNullOrEmpty(kategori))
            {
                MessageBox.Show("Kategori tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbkategori.Focus();
                return;
            }

            // Masukkan kategori baru ke daftar dropdown jika belum ada
            if (!cmbkategori.Items.Contains(kategori))
            {
                cmbkategori.Items.Add(kategori);
            }

            if (string.IsNullOrWhiteSpace(txtnama.Text))
            {
                MessageBox.Show("Nama barang wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnama.Focus();
                return;
            }
            
            string id = txtid.Text.Trim().Replace("|","");
            string nama = txtnama.Text.Trim().Replace("|", "");
            int jumlah = (int)numjumlah.Value;

            int harga = (int)numharga.Value;

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("ID / Barcode barang wajib diisi atau di-scan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtid.Focus();
                return;
            }

            if (File.Exists(filePath))
            {
                foreach (string baris in File.ReadAllLines(filePath))
                {
                    if (string.IsNullOrWhiteSpace(baris)) continue;
                    string[] data = baris.Split('|');
                    if (data.Length > 0 && data[0].Equals(id, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("ID / Barcode ini sudah terdaftar pada barang lain!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtid.SelectAll();
                        txtid.Focus();
                        return;
                    }
                }
            }

                if (harga <= 0)
            {
                MessageBox.Show("Masukkan harga yang valid!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numharga.Focus();
                return;
            }

                string barisBaru = $"{id}|{nama}|{kategori}|{jumlah}|{harga}{Environment.NewLine}";
            File.AppendAllText(filePath, barisBaru);

            string pathLog = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "riwayat_barang.txt");
            string logBaru = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] BARANG BARU | {id} - {nama} | Stok Awal: {jumlah} (Harga: {harga})";
            File.AppendAllText(pathLog, logBaru + Environment.NewLine);

            MessageBox.Show("Barang berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        private void btnbatal_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
