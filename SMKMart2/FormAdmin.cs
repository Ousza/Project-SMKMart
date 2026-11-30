using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SMKMart2
{
    public partial class FormAdmin : Form
    {
        private string adminAktif = "Admin";

        public FormAdmin()
        {
            InitializeComponent();
            InisialisasiAdmin();
        }

        public FormAdmin(string username)
        {
            InitializeComponent();
            adminAktif = username;
            InisialisasiAdmin();
        }

        private void InisialisasiAdmin()
        {
            lbluser.Text = $"Admin: {adminAktif}";

            // Jalankan Jam & Tanggal
            lbltanggal.Text = $"Tanggal: {DateTime.Now:dd MMM yyyy}";
            lbljam.Text = $"Jam: {DateTime.Now:HH:mm:ss}";
            timer1.Interval = 1000;
            timer1.Tick += (s, e) =>
            {
                lbltanggal.Text = $"Tanggal: {DateTime.Now:dd MMM yyyy}";
                lbljam.Text = $"Jam: {DateTime.Now:HH:mm:ss}";
            };
            timer1.Start();

            // Hubungkan Tombol Menu Kiri
            btnkelolauser.Click += (s, e) => TampilkanModePengguna();
            btndaftarbarang.Click += (s, e) => TampilkanModeBarang();
            btnformkasir.Click += (s, e) => new FormKasir(adminAktif).ShowDialog();
            btnriwayatgudang.Click += (s, e) => new FormRiwayatBarang().ShowDialog();
            btnriwayattransaksi.Click += (s, e) => new FormRiwayatTransaksi().ShowDialog();
            btnlogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Yakin ingin keluar dari akun Admin?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    new FormLogin().Show();
                    this.Close();
                }
            };

            // Hubungkan Tombol Aksi Pengguna
            btntambahuser.Click += Btntambahuser_Click;
            btnhapususer.Click += Btnhapususer_Click;

            // Tampilan awal saat FormAdmin dibuka
            TampilkanModePengguna();
        }

        private void TampilkanModePengguna()
        {
            lbljudultabel.Text = "KELOLA PENGGUNA SISTEM";
            btntambahuser.Visible = true;
            btnhapususer.Visible = true;

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Add("Username", "Username");
            dataGridView1.Columns.Add("Password", "Password");
            dataGridView1.Columns.Add("Role", "Role / Jabatan");

            string pathUser = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "User.txt");
            if (!File.Exists(pathUser)) return;

            foreach (string baris in File.ReadAllLines(pathUser))
            {
                if (string.IsNullOrWhiteSpace(baris)) continue;
                string[] data = baris.Split(',');
                if (data.Length >= 3)
                {
                    dataGridView1.Rows.Add(data[0].Trim(), data[1].Trim(), data[2].Trim());
                }
            }
        }

        private void TampilkanModeBarang()
        {
            lbljudultabel.Text = "DAFTAR STOK BARANG GUDANG";
            btntambahuser.Visible = false;
            btnhapususer.Visible = false;

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Add("ID", "ID Barang");
            dataGridView1.Columns.Add("Nama", "Nama Barang");
            dataGridView1.Columns.Add("Kategori", "Kategori");
            dataGridView1.Columns.Add("Stok", "Stok");
            dataGridView1.Columns.Add("Harga", "Harga");

            string pathBarang = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Barang.txt");
            if (!File.Exists(pathBarang)) return;

            foreach (string baris in File.ReadAllLines(pathBarang))
            {
                if (string.IsNullOrWhiteSpace(baris)) continue;
                string[] data = baris.Split(',');
                if (data.Length >= 5)
                {
                    int idx = dataGridView1.Rows.Add(data[0], data[1], data[2], data[3], data[4]);
                    if (int.TryParse(data[3], out int stok) && stok <= 5)
                        dataGridView1.Rows[idx].DefaultCellStyle.ForeColor = Color.Firebrick;
                }
            }
        }

        private void Btntambahuser_Click(object? sender, EventArgs e)
        {
            Form popupUser = new Form
            {
                Text = "Tambah Pengguna Baru",
                Size = new Size(350, 280),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label l1 = new Label { Text = "Username :", Location = new Point(20, 20), AutoSize = true };
            TextBox txtU = new TextBox { Location = new Point(20, 42), Size = new Size(280, 25) };

            Label l2 = new Label { Text = "Password :", Location = new Point(20, 75), AutoSize = true };
            TextBox txtP = new TextBox { Location = new Point(20, 97), Size = new Size(280, 25) };

            Label l3 = new Label { Text = "Role :", Location = new Point(20, 130), AutoSize = true };
            ComboBox cmbR = new ComboBox { Location = new Point(20, 152), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbR.Items.AddRange(new object[] { "Admin", "Kasir", "Gudang" });
            cmbR.SelectedIndex = 1;

            Button btnOk = new Button { Text = "Simpan", DialogResult = DialogResult.OK, Location = new Point(135, 190), Size = new Size(80, 30) };
            Button btnNo = new Button { Text = "Batal", DialogResult = DialogResult.Cancel, Location = new Point(220, 190), Size = new Size(80, 30) };

            popupUser.Controls.AddRange(new Control[] { l1, txtU, l2, txtP, l3, cmbR, btnOk, btnNo });

            if (popupUser.ShowDialog() == DialogResult.OK)
            {
                string u = txtU.Text.Trim();
                string p = txtP.Text.Trim();
                string r = cmbR.SelectedItem?.ToString() ?? "Kasir";

                if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
                {
                    MessageBox.Show("Username dan Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string pathBin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "User.txt");
                string pathProject = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\User.txt"));

                var daftarUser = File.Exists(pathBin)
                    ? File.ReadAllLines(pathBin).Where(b => !string.IsNullOrWhiteSpace(b)).ToList()
                    : new System.Collections.Generic.List<string>();

                if (daftarUser.Any(b => b.Split(',')[0].Trim().Equals(u, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Username sudah digunakan!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                daftarUser.Add($"{u},{p},{r.ToLower()}");

                foreach (string target in new[] { pathBin, pathProject })
                {
                    if (File.Exists(target) || target == pathBin)
                        File.WriteAllLines(target, daftarUser);
                }

                MessageBox.Show($"Pengguna '{u}' ({r}) berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TampilkanModePengguna();

            }
        }

        private void Btnhapususer_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Pilih pengguna yang ingin dihapus terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string targetUser = dataGridView1.CurrentRow.Cells[0].Value?.ToString()?.Trim() ?? "";
            if (string.IsNullOrEmpty(targetUser)) return;

            if (targetUser.Equals(adminAktif, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Tidak bisa menghapus akun yang sedang dipakai login!", "Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show($"Hapus akun pengguna '{targetUser}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string pathBin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "User.txt");
            string pathProject = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\User.txt"));

            foreach (string target in new[] { pathBin, pathProject })
            {
                if (!File.Exists(target)) continue;
                var sisa = File.ReadAllLines(target)
                    .Where(b => !string.IsNullOrWhiteSpace(b) && !b.Split(',')[0].Trim().Equals(targetUser, StringComparison.OrdinalIgnoreCase))
                    .ToArray();
                File.WriteAllLines(target, sisa);
            }

            MessageBox.Show($"Pengguna '{targetUser}' berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TampilkanModePengguna();
        }
    }
}