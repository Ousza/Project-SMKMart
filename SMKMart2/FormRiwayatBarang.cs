using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SMKMart2
{
    public partial class FormRiwayatBarang : Form
    {
        private string pathRiwayat = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "riwayat_barang.txt");

        public FormRiwayatBarang()
        {
            InitializeComponent();

            // 1. Isi pilihan filter otomatis
            var cmb = this.Controls.OfType<ComboBox>().FirstOrDefault();
            if (cmb != null)
            {
                cmb.Items.Clear();
                cmb.Items.AddRange(new object[] { "Semua", "Barang Baru", "Restock", "Hapus" });
                cmb.SelectedIndex = 0;
                cmb.SelectedIndexChanged += (s, e) => MuatLog(cmb.SelectedItem?.ToString() ?? "Semua");
            }

            // 2. Hubungkan tombol Tutup otomatis
            var btn = this.Controls.OfType<Button>().FirstOrDefault();
            if (btn != null)
            {
                btn.Click += (s, e) => this.Close();
            }

            // 3. Tampilkan semua data saat form dibuka
            MuatLog("Semua");
        }

        private void MuatLog(string filter)
        {
            var dgv = this.Controls.OfType<DataGridView>().FirstOrDefault();
            if (dgv == null) return;

            // Buat kolom otomatis jika belum sempat dibuat di Designer
            if (dgv.Columns.Count == 0)
            {
                dgv.Columns.Add("Waktu", "Waktu");
                dgv.Columns.Add("Aktivitas", "Jenis Aktivitas");
                dgv.Columns.Add("Detail", "Keterangan Barang");
            }

            dgv.Rows.Clear();

            if (!File.Exists(pathRiwayat)) return;

            string[] barisLog = File.ReadAllLines(pathRiwayat);

            // Urutkan dari riwayat paling baru di atas
            for (int i = barisLog.Length - 1; i >= 0; i--)
            {
                string baris = barisLog[i];
                if (string.IsNullOrWhiteSpace(baris)) continue;

                string waktu = "-";
                string sisa = baris;

                int tutupKurung = baris.IndexOf(']');
                if (baris.StartsWith("[") && tutupKurung > 0)
                {
                    waktu = baris.Substring(1, tutupKurung - 1);
                    sisa = baris.Substring(tutupKurung + 1).Trim();
                }

                string[] bagian = sisa.Split(new[] { '|' }, 2);
                string aktivitas = bagian[0].Trim();
                string keterangan = bagian.Length > 1 ? bagian[1].Trim() : sisa;

                if (filter == "Semua" || aktivitas.Equals(filter, StringComparison.OrdinalIgnoreCase))
                {
                    int idx = dgv.Rows.Add(waktu, aktivitas, keterangan);

                    if (aktivitas == "HAPUS")
                        dgv.Rows[idx].Cells[1].Style.ForeColor = Color.Firebrick;
                    else if (aktivitas == "RESTOCK")
                        dgv.Rows[idx].Cells[1].Style.ForeColor = Color.DarkGreen;
                    else if (aktivitas == "BARANG BARU")
                        dgv.Rows[idx].Cells[1].Style.ForeColor = Color.RoyalBlue;
                }
            }
        }


    }
}