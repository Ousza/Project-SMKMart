using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SMKMart2
{
    public partial class FormRiwayatTransaksi : Form
    {
        private string riwayatPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\riwayat_transaksi.txt");
        private string semuaIsi = "";
        public FormRiwayatTransaksi()
        {
            InitializeComponent();
            MuatSemuaRiwayat();

            btnFilter.Click += BtnFilter_Click;
            btnSemua.Click += (s, e) => txtLog.Text = semuaIsi;
            btnTutup.Click += (s, e) => this.Close();
        }

        private void MuatSemuaRiwayat()
        {
            if (!File.Exists(riwayatPath) || new FileInfo(riwayatPath).Length == 0)
            {
                txtLog.Text = "Belum ada riwayat transaksi yang tersimpan.";
                return;
            }

            semuaIsi = File.ReadAllText(riwayatPath).Replace("\n", Environment.NewLine);
            txtLog.Text = semuaIsi;
        }

        private void BtnFilter_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(semuaIsi)) return;

            string targetTgl = dtpTanggal.Value.ToString("yyyy-MM-dd");
            string[] daftarBlok = semuaIsi.Split(new[] { "=== TRANSAKSI ===" }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder hasil = new StringBuilder();

            foreach (string blok in daftarBlok)
            {
                if (blok.Contains($"Tanggal : {targetTgl}"))
                {
                    hasil.AppendLine("=== TRANSAKSI ===");
                    hasil.AppendLine(blok.Trim());
                    hasil.AppendLine();
                }
            }

            txtLog.Text = hasil.Length > 0
                ? hasil.ToString().Replace("\n", Environment.NewLine)
                : $"Tidak ada transaksi pada tanggal {targetTgl}.";
        }
    }
}
