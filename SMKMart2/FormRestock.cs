using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SMKMart2
{
    public partial class FormRestock : Form
    {
        private int stokSekarang;

        public FormRestock()
        {
            InitializeComponent();
        }

        public FormRestock(string id, string nama, int stok)
        {
            InitializeComponent();
            stokSekarang = stok;

            txtid.Text = id;
            txtnama.Text = nama;
            txtstoklama.Text = stokSekarang.ToString();

            // Otomatis hubungkan tombol Simpan & Batal berdasarkan teks tombolnya
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                if (btn.Text.Equals("Simpan", StringComparison.OrdinalIgnoreCase))
                    btn.Click += (s, e) => ProsesSimpanRestock();
                else if (btn.Text.Equals("Batal", StringComparison.OrdinalIgnoreCase))
                    btn.Click += (s, e) =>
                    {
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                    };
            }
        }

        private void ProsesSimpanRestock()
        {
            int tambahan = (int)numtambah.Value;
            int stokBaru = stokSekarang + tambahan;

            string pathBin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Barang.txt");
            string pathProject = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Barang.txt"));

            bool berhasilUpdate = false;

            foreach (string targetPath in new[] { pathBin, pathProject })
            {
                if (!File.Exists(targetPath)) continue;

                string[] semuaBaris = File.ReadAllLines(targetPath);
                for (int i = 0; i < semuaBaris.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(semuaBaris[i])) continue;

                    string[] data = semuaBaris[i].Split('|');
                    if (data.Length >= 4 && data[0].Trim() == txtid.Text.Trim())
                    {
                        data[3] = stokBaru.ToString();
                        semuaBaris[i] = string.Join("|", data);
                        berhasilUpdate = true;
                        break;
                    }
                }
                File.WriteAllLines(targetPath, semuaBaris);
            }

            if (berhasilUpdate)
            {
                string logRestock = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] RESTOCK | {txtid.Text} - {txtnama.Text} | +{tambahan} (Total: {stokBaru})";
                File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "riwayat_barang.txt"), logRestock + Environment.NewLine);

                MessageBox.Show($"Stok {txtnama.Text} berhasil ditambah +{tambahan}.\nTotal stok sekarang: {stokBaru}", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("ID Barang tidak ditemukan di dalam Barang.txt!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
