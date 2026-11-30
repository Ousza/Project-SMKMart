using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMKMart2
{
    public partial class FormKasir : Form
    {
        private string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Barang.txt");

        private string riwayatTransaksiPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\riwayat_transaksi.txt");

        public FormKasir(string namaKasir = "Kasir")
        {
            InitializeComponent();
            lblkasir.Text = "Kasir: " + namaKasir;
            this.Text = "SMKMart2 - FormKasir (Aktif: " + namaKasir + ")";
            lbltanggal.Text = "Tanggal: " + DateTime.Now.ToString("dd MMM yyyy");
            lbljam.Text = "Jam: " + DateTime.Now.ToString("HH:mm:ss");

            SiapkanKolomTabel();
            LoadDataBarang();
            HitungTotal();
        }

        private void SiapkanKolomTabel()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("colId", "ID Barang");
            dataGridView1.Columns.Add("colNama", "Nama Barang");
            dataGridView1.Columns.Add("colKategori", "Kategori");
            dataGridView1.Columns.Add("colStok", "Stok");
            dataGridView1.Columns.Add("colHarga", "Harga");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView2.Columns.Clear();
            dataGridView2.Columns.Add("kNama", "Nama Barang");
            dataGridView2.Columns.Add("kHarga", "Harga");
            dataGridView2.Columns.Add("kQty", "Qty");

            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadDataBarang()
        {
            dataGridView1.Rows.Clear();
            if (!File.Exists(filePath)) return;

            string[] semuaBaris = File.ReadAllLines(filePath);
            foreach (string baris in semuaBaris)
            {
                if (string.IsNullOrWhiteSpace(baris)) continue;

                string[] data = baris.Split('|');
                if (data.Length >= 5)
                {
                    dataGridView1.Rows.Add(data[0], data[1], data[2], data[3], data[4]);
                }
            }
        }

        private void HitungTotal()
        {
            int total = 0;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                int harga = Convert.ToInt32(row.Cells["kHarga"].Value ?? 0);
                int qty = Convert.ToInt32(row.Cells["kQty"].Value ?? 0);
                total += harga * qty;
            }
            lbltotal.Text = $"Total : Rp {total:N0}";
        }

        private string FormatRupiah(int nominal)
        {
            return "Rp" + nominal.ToString("N0").Replace(",", ".");
        }

        private int HitungTransaksiHariIni()
        {
            if (!File.Exists(riwayatTransaksiPath)) return 0;

            string hariIni = DateTime.Now.ToString("yyyy-MM-dd");
            int jumlah = 0;

            foreach (string line in File.ReadAllLines(riwayatTransaksiPath))
            {
                if (line.Trim().StartsWith("Tanggal") && line.Contains(hariIni))
                {
                    jumlah++;
                }
            }
            return jumlah;
        }

        private string RataTengah(string teks, int lebar = 42)
        {
            if (teks.Length >= lebar) return teks;
            int spasiKiri = (lebar - teks.Length) / 2;
            return new string(' ', spasiKiri) + teks;
        }

        private void TampilkanStruk(string isiStruk)
        {
            Form formStruk = new Form
            {
                Text = "Struk Pembelian - SMKMART",
                Size = new Size(470, 500),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = SystemColors.Control
            };

            TextBox txtStruk = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                WordWrap = false,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Consolas", 10F, FontStyle.Regular),
                Location = new Point(15, 15),
                Size = new Size(424, 385),
                Text = isiStruk.Replace("\n", Environment.NewLine)
            };
            txtStruk.SelectionStart = 0;
            txtStruk.SelectionLength = 0;

            Button btnOk = new Button
            {
                Text = "OK",
                Size = new Size(90, 30),
                Location = new Point(349, 412),
                DialogResult = DialogResult.OK
            };

            formStruk.AcceptButton = btnOk;
            formStruk.Controls.Add(txtStruk);
            formStruk.Controls.Add(btnOk);
            formStruk.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormKasir_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbljam.Text = "Jam: " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtcari_TextChanged(object sender, EventArgs e)
        {
            string kataKunci = txtcari.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string id = row.Cells["colId"].Value?.ToString()?.ToLower() ?? "";
                string nama = row.Cells["colNama"].Value?.ToString()?.ToLower() ?? "";

                row.Visible = id.Contains(kataKunci) || nama.Contains(kataKunci);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih barang terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow barisPilih = dataGridView1.SelectedRows[0];
            string namaBarang = barisPilih.Cells[1].Value?.ToString() ?? "";
            int stokTersedia = Convert.ToInt32(barisPilih.Cells[3].Value ?? 0);
            int hargaBarang = Convert.ToInt32(barisPilih.Cells[4].Value ?? 0);

            if (stokTersedia <= 0)
            {
                MessageBox.Show("Stok barang habis!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cek apakah nama barang sudah ada di Keranjang (dataGridView2)
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if ((row.Cells["kNama"].Value?.ToString() ?? "") == namaBarang)
                {
                    int qtySekarang = Convert.ToInt32(row.Cells["kQty"].Value ?? 0);
                    if (qtySekarang + 1 > stokTersedia)
                    {
                        MessageBox.Show("Jumlah melebihi stok tersedia!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    row.Cells["kQty"].Value = qtySekarang + 1;
                    HitungTotal();
                    return;
                }
            }

            // Tambahkan baris baru (3 kolom: Nama Barang, Harga, Qty)
            dataGridView2.Rows.Add(namaBarang, hargaBarang, 1);
            HitungTotal();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Pastikan keranjang tidak kosong
            if (dataGridView2.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang belanja masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hitung total belanja dari keranjang
            int totalBelanja = 0;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                int harga = Convert.ToInt32(row.Cells["kHarga"].Value ?? 0);
                int qty = Convert.ToInt32(row.Cells["kQty"].Value ?? 0);
                totalBelanja += harga * qty;
            }

            // 3. Tampilkan pop-up FormPembayaran
            using (FormPembayaran popup = new FormPembayaran(totalBelanja))
            {
                // Selama tombol Proses Bayar di FormPembayaran belum dibuat,
                // pop-up akan tampil dulu saat Checkout diklik.
                if (popup.ShowDialog() != DialogResult.OK)
                {
                    return; // Berhenti di sini jika pop-up ditutup (klik X atau Batal)
                }

                string metodeBayar = popup.MetodeTerpilih;
                int uangBayar = popup.UangDibayarkan;
                int kembalian = popup.Kembalian;

                // 4. Potong stok di Barang.txt
                if (File.Exists(filePath))
                {
                    string[] semuaBaris = File.ReadAllLines(filePath);
                    for (int i = 0; i < semuaBaris.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(semuaBaris[i])) continue;

                        string[] data = semuaBaris[i].Split('|');
                        if (data.Length >= 5)
                        {
                            string namaFile = data[1];
                            int stokLama = Convert.ToInt32(data[3]);

                            foreach (DataGridViewRow itemKeranjang in dataGridView2.Rows)
                            {
                                string namaKeranjang = itemKeranjang.Cells["kNama"].Value?.ToString() ?? "";
                                if (namaFile == namaKeranjang)
                                {
                                    int qtyBeli = Convert.ToInt32(itemKeranjang.Cells["kQty"].Value ?? 0);
                                    int stokBaru = Math.Max(0, stokLama - qtyBeli);
                                    data[3] = stokBaru.ToString();
                                    semuaBaris[i] = string.Join("|", data);
                                    break;
                                }
                            }
                        }
                    }
                    File.WriteAllLines(filePath, semuaBaris);
                }

                // 5. Simpan log ke riwayat_transaksi.txt
                DateTime waktuTransaksi = DateTime.Now;
                string waktuStr = waktuTransaksi.ToString("yyyy-MM-dd HH:mm");
                int nomorUrut = HitungTransaksiHariIni() + 1;
                string idTransaksi = $"SMK{nomorUrut:D3}{waktuTransaksi:yyyyMMddHHmmss}";
                string namaKasir = lblkasir.Text.Replace("Kasir:", "").Trim();

                StringBuilder rincianItem = new StringBuilder();
                foreach (DataGridViewRow item in dataGridView2.Rows)
                {
                    string nama = item.Cells["kNama"].Value?.ToString() ?? "";
                    int harga = Convert.ToInt32(item.Cells["kHarga"].Value ?? 0);
                    int qty = Convert.ToInt32(item.Cells["kQty"].Value ?? 0);
                    int subtotal = harga * qty;

                    rincianItem.AppendLine($"- {nama} x{qty} = {FormatRupiah(subtotal)}");
                }

                string logTransaksi =
                    "=== TRANSAKSI ===\n" +
                    $"ID Transaksi: {idTransaksi}\n" +
                    $"Tanggal : {waktuStr}\n" +
                    $"Kasir   : {namaKasir}\n" +
                    $"Metode  : {metodeBayar}\n" +
                    "----------------------------------------\n" +
                    rincianItem.ToString() +
                    $"TOTAL: {FormatRupiah(totalBelanja)}\n" +
                    $"Dibayar: {FormatRupiah(uangBayar)}\n" +
                    $"Kembalian: {FormatRupiah(kembalian)}\n" +
                    "----------------------------------------\n\n";

                File.AppendAllText(riwayatTransaksiPath, logTransaksi);

                // 6. Tampilkan Struk
                string garis = new string('=', 42);
                string garisTipis = new string('-', 42);

                string struk =
                    $"{garis}\n" +
                    $"{RataTengah("STRUK PEMBELIAN")}\n" +
                    $"{RataTengah("SMKMART")}\n" +
                    $"{garis}\n" +
                    $"ID Transaksi : {idTransaksi}\n" +
                    $"Tanggal      : {waktuStr}\n" +
                    $"Kasir        : {namaKasir}\n" +
                    $"Metode       : {metodeBayar}\n" +
                    $"{garisTipis}\n" +
                    rincianItem.ToString() +
                    $"{garisTipis}\n" +
                    $"TOTAL HARGA     : {FormatRupiah(totalBelanja)}\n" +
                    $"UANG DIBAYARKAN : {FormatRupiah(uangBayar)}\n" +
                    $"KEMBALIAN       : {FormatRupiah(kembalian)}\n" +
                    $"{garis}\n" +
                    $"{RataTengah("Terima kasih telah berbelanja")}\n" +
                    $"{RataTengah("di SMKMART!")}\n" +
                    $"{garis}";

                TampilkanStruk(struk);

                // 7. Reset keranjang & refresh stok
                dataGridView2.Rows.Clear();
                HitungTotal();
                LoadDataBarang();
            }

        }

        private void lbltotal_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih barang di keranjang yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow baris = dataGridView2.SelectedRows[0];
            int qty = Convert.ToInt32(baris.Cells["kQty"].Value ?? 0);

            if (qty > 1)
            {
                qty--;
                baris.Cells["kQty"].Value = qty - 1;
            }
            else
            {
                dataGridView2.Rows.Remove(baris);
            }

            HitungTotal();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormRiwayatTransaksi frmRiwayat = new FormRiwayatTransaksi();
            frmRiwayat.ShowDialog();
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
