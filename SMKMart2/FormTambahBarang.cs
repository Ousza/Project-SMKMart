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
            if (string.IsNullOrWhiteSpace(txtnama.Text))
            {
                MessageBox.Show("Nama barang wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnama.Focus();
                return;
            }

            string id = txtid.Text;
            string nama = txtnama.Text.Trim().Replace("|", "");
            string kategori = cmbkategori.SelectedItem?.ToString() ?? "Umum";
            int jumlah = (int)numjumlah.Value;

            int harga = (int)numharga.Value;

            if (harga <= 0)
            {
                MessageBox.Show("Masukkan harga yang valid!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numharga.Focus();
                return;
            }

                string barisBaru = $"{id}|{nama}|{kategori}|{jumlah}|{harga}{Environment.NewLine}";
            File.AppendAllText(filePath, barisBaru);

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
