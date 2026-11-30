using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SMKMart2
{
    public partial class FormPembayaran : Form
    {
        private int totalTagihan;

        public string MetodeTerpilih { get; private set; } = "Cash";
        public int UangDibayarkan { get; private set; }
        public int Kembalian { get; private set; }

        public FormPembayaran()
        {
            InitializeComponent();
        }

        public FormPembayaran(int total)
        {
            InitializeComponent();
            totalTagihan = total;

            // 1. Tampilkan nominal tagihan di header
            lbltotaltagihan.Text = FormatRupiah(totalTagihan);

            // 2. Isi daftar bank otomatis jika ada ComboBox di pnldebit
            var cmbBank = pnldebit.Controls.OfType<ComboBox>().FirstOrDefault();
            if (cmbBank != null)
            {
                if (cmbBank.Items.Count == 0)
                    cmbBank.Items.AddRange(new object[] { "BCA", "BRI", "BNI", "Mandiri", "Bank Jatim" });
                if (cmbBank.SelectedIndex < 0)
                    cmbBank.SelectedIndex = 0;
            }

            // 3. Tampilkan tagihan di label Debit & QRIS
            var lblDebit = pnldebit.Controls.OfType<Label>().FirstOrDefault(l => l.Text.Contains("Tagihan") || l.Text.Contains("EDC") || l.Text.Contains("Rp"));
            if (lblDebit != null)
                lblDebit.Text = $"Tagihan Mesin EDC : {FormatRupiah(totalTagihan)}";

            var lblQris = pnlqris.Controls.OfType<Label>().FirstOrDefault();
            if (lblQris != null)
                lblQris.Text = $"Scan QRIS di atas sebesar {FormatRupiah(totalTagihan)}";

            // 4. Buat gambar QR sementara jika PictureBox ada dan masih kosong
            var picQris = pnlqris.Controls.OfType<PictureBox>().FirstOrDefault();
            if (picQris != null && picQris.Image == null)
            {
                picQris.SizeMode = PictureBoxSizeMode.Zoom;
                picQris.Image = BuatDummyQR(160);
            }

            // 5. Hubungkan tombol Simulasi EDC otomatis jika ada button di pnldebit
            var btnSimulasi = pnldebit.Controls.OfType<Button>().FirstOrDefault();
            if (btnSimulasi != null)
            {
                btnSimulasi.Click += (s, e) =>
                {
                    var txtRef = pnldebit.Controls.OfType<TextBox>().FirstOrDefault();
                    if (txtRef != null)
                        txtRef.Text = new Random().Next(100000, 999999).ToString();
                };
            }

            // 6. Hitung kembalian otomatis saat mengetik nominal Cash
            var txtCash = pnlcash.Controls.OfType<TextBox>().FirstOrDefault();
            if (txtCash != null)
                txtCash.TextChanged += (s, e) => HitungKembalian();

            // 7. Hubungkan RadioButton & Tombol Bawah
            rbcash.CheckedChanged += (s, e) => Aturpanel();
            rbdebit.CheckedChanged += (s, e) => Aturpanel();
            rbqris.CheckedChanged += (s, e) => Aturpanel();

            btnbatal.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            btnbayar.Click += ProsesPembayaran;

            // Tampilan awal ke Cash
            rbcash.Checked = true;
            Aturpanel();
        }

        private string FormatRupiah(int nominal)
        {
            return "Rp " + nominal.ToString("N0").Replace(",", ".");
        }

        private void Aturpanel()
        {
            pnlcash.Visible = rbcash.Checked;
            pnldebit.Visible = rbdebit.Checked;
            pnlqris.Visible = rbqris.Checked;

            if (rbcash.Checked)
            {
                MetodeTerpilih = "Cash";
                pnlcash.BringToFront();
                pnlcash.Controls.OfType<TextBox>().FirstOrDefault()?.Focus();
            }
            else if (rbdebit.Checked)
            {
                MetodeTerpilih = "Debit";
                pnldebit.BringToFront();
            }
            else if (rbqris.Checked)
            {
                MetodeTerpilih = "QRIS";
                pnlqris.BringToFront();
            }
        }

        private void HitungKembalian()
        {
            var txtCash = pnlcash.Controls.OfType<TextBox>().FirstOrDefault();
            var lblKembali = pnlcash.Controls.OfType<Label>().FirstOrDefault(l => l.Text.Contains("Kembalian") || l.Text.Contains("Kurang") || l.Text.Contains("Rp"));

            if (txtCash == null || lblKembali == null) return;

            string bersih = txtCash.Text.Replace(".", "").Replace(",", "").Trim();
            if (int.TryParse(bersih, out int tunai))
            {
                int sisa = tunai - totalTagihan;
                if (sisa >= 0)
                {
                    lblKembali.Text = $"Kembalian : {FormatRupiah(sisa)}";
                    lblKembali.ForeColor = Color.Green;
                }
                else
                {
                    lblKembali.Text = $"Kurang : {FormatRupiah(Math.Abs(sisa))}";
                    lblKembali.ForeColor = Color.Firebrick;
                }
            }
            else
            {
                lblKembali.Text = "Kembalian : Rp 0";
                lblKembali.ForeColor = Color.Green;
            }
        }

        private void ProsesPembayaran(object? sender, EventArgs e)
        {
            if (rbcash.Checked)
            {
                var txtCash = pnlcash.Controls.OfType<TextBox>().FirstOrDefault();
                string bersih = (txtCash?.Text ?? "").Replace(".", "").Replace(",", "").Trim();
                if (!int.TryParse(bersih, out int tunai) || tunai < totalTagihan)
                {
                    MessageBox.Show("Uang tunai kurang atau belum diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCash?.Focus();
                    return;
                }
                MetodeTerpilih = "Cash";
                UangDibayarkan = tunai;
                Kembalian = tunai - totalTagihan;
            }
            else if (rbdebit.Checked)
            {
                var cmbBank = pnldebit.Controls.OfType<ComboBox>().FirstOrDefault();
                var txtRef = pnldebit.Controls.OfType<TextBox>().FirstOrDefault();

                if (txtRef != null && string.IsNullOrWhiteSpace(txtRef.Text))
                {
                    MessageBox.Show("Masukkan No. Referensi / Approval dari mesin EDC!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRef.Focus();
                    return;
                }

                string bank = cmbBank?.SelectedItem?.ToString() ?? "EDC";
                string refNo = txtRef?.Text.Trim() ?? "-";
                MetodeTerpilih = $"Debit ({bank} - Ref: {refNo})";
                UangDibayarkan = totalTagihan;
                Kembalian = 0;
            }
            else if (rbqris.Checked)
            {
                MetodeTerpilih = "QRIS";
                UangDibayarkan = totalTagihan;
                Kembalian = 0;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private Bitmap BuatDummyQR(int ukuran)
        {
            Bitmap bmp = new Bitmap(ukuran, ukuran);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                Random rnd = new Random(2026);
                int sel = ukuran / 16;
                for (int x = 1; x < 15; x++)
                {
                    for (int y = 1; y < 15; y++)
                    {
                        if (rnd.Next(2) == 0)
                            g.FillRectangle(Brushes.Black, x * sel, y * sel, sel, sel);
                    }
                }
            }
            return bmp;
        }

        // Pengaman jika Designer masih terhubung ke event lama
        private void rbcash_CheckedChanged(object sender, EventArgs e) => Aturpanel();
        private void rbdebit_CheckedChanged(object sender, EventArgs e) => Aturpanel();
        private void rbqris_CheckedChanged(object sender, EventArgs e) => Aturpanel();
        private void btnsimulasiedc_Click(object sender, EventArgs e)
        {
            var txtRef = pnldebit.Controls.OfType<TextBox>().FirstOrDefault();
            if (txtRef != null) txtRef.Text = new Random().Next(100000, 999999).ToString();
        }
    }

}
