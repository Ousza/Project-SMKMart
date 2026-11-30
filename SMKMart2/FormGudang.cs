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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string kataKunci = txtcari.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string id = row.Cells["colId"].Value?.ToString()?.ToLower() ?? "";
                string nama = row.Cells["colNama"].Value?.ToString()?.ToLower() ?? "";

                row.Visible = id.Contains(kataKunci) || nama.Contains(kataKunci);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Pilih barang di tabel yang ingin di-restock terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;
            string idBarang = row.Cells[0].Value?.ToString() ?? "";
            string namaBarang = row.Cells[1].Value?.ToString() ?? "";
            int stokSekarang = Convert.ToInt32(row.Cells[3].Value ?? 0);

            if (string.IsNullOrEmpty(idBarang)) return;

            using (FormRestock frm = new FormRestock(idBarang, namaBarang, stokSekarang))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadDataBarang(); // Refresh tabel setelah restock (sesuaikan nama method load milikmu)
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Pastikan ada baris barang yang dipilih di tabel
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Pilih barang di tabel yang ingin dihapus terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Ambil ID dan Nama barang dari baris terpilih
            DataGridViewRow row = dataGridView1.CurrentRow;
            string idBarang = row.Cells[0].Value?.ToString()?.Trim() ?? "";
            string namaBarang = row.Cells[1].Value?.ToString()?.Trim() ?? "";

            if (string.IsNullOrEmpty(idBarang)) return;

            // 3. Konfirmasi penghapusan agar tidak terhapus tidak sengaja
            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus barang:\n{namaBarang} ({idBarang})?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi != DialogResult.Yes) return;

            // 4. Hapus baris barang dari Barang.txt (baik di folder bin\Debug maupun folder project)
            string pathBin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Barang.txt");
            string pathProject = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Barang.txt"));

            bool berhasilHapus = false;

            foreach (string targetPath in new[] { pathBin, pathProject })
            {
                if (!File.Exists(targetPath)) continue;

                var barisTersisa = File.ReadAllLines(targetPath)
                    .Where(baris =>
                    {
                        if (string.IsNullOrWhiteSpace(baris)) return false;
                        string[] data = baris.Split('|');
                        return !(data.Length > 0 && data[0].Trim() == idBarang);
                    })
                    .ToArray();

                File.WriteAllLines(targetPath, barisTersisa);
                berhasilHapus = true;
            }

            if (berhasilHapus)
            {
                // 5. Catat ke riwayat_barang.txt untuk menu Riwayat Barang
                string logHapus = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] HAPUS | {idBarang} - {namaBarang}";
                File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "riwayat_barang.txt"), logHapus + Environment.NewLine);

                MessageBox.Show($"Barang {namaBarang} berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. Refresh ulang tabel DataGridView
                LoadDataBarang();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (FormRiwayatBarang frm = new FormRiwayatBarang())
            {
                frm.ShowDialog();
            }
        }
    }
}
