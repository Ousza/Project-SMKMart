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
    public partial class FormGudang : Form
    {
        private string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Barang.txt");

        public FormGudang(string namaUser = "Gudang")
        {
            InitializeComponent();
            lblgudang.Text = "Gudang: " + namaUser;
            lbltanggal.Text = "Tanggal: " + DateTime.Now.ToString("dd MMM yyyy");
            lbljam.Text = "Jam: " + DateTime.Now.ToString("HH:mm:ss");
            this.Text = $"SMKMart2 - FormGudang (Aktif: {namaUser})";

            SiapkanKolomTabel();
            LoadDataBarang();
        }

        private void SiapkanKolomTabel()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("colId", "ID Barang");
            dataGridView1.Columns.Add("colNama", "Nama Barang");
            dataGridView1.Columns.Add("colKategori", "Kategori");
            dataGridView1.Columns.Add("colJumlah", "Jumlah Barang");
            dataGridView1.Columns.Add("colHarga", "Harga Barang");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadDataBarang()
        {
            dataGridView1.Rows.Clear();

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "");
                return;
            }

            string[] semuaBaris = File.ReadAllLines(filePath);
            foreach (string baris in semuaBaris)
            {
                if (string.IsNullOrWhiteSpace(baris)) continue;

                // Pecah teks berdasarkan tanda '|'
                string[] data = baris.Split('|');
                if (data.Length >= 5)
                {
                    dataGridView1.Rows.Add(data[0], data[1], data[2], data[3], data[4]);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormTambahBarang formTambah = new FormTambahBarang();

            if (formTambah.ShowDialog() == DialogResult.OK)
            {
                LoadDataBarang();
            }
        }

        private void FormGudang_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbljam.Text = "Jam: " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show(
    "Apakah Anda yakin ingin Log Out?",
    "Konfirmasi Log Out",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

            if (konfirmasi == DialogResult.Yes)
            {
                // Sesuaikan nama class login kamu (FormLogin atau Form1)
                FormLogin login = new FormLogin();
                login.Show();

                // Tutup form kasir/gudang saat ini
                this.Close();
            }
        }
    }
}
