namespace SMKMart2
{
    partial class FormAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnriwayattransaksi = new Button();
            btnriwayatgudang = new Button();
            btndaftarbarang = new Button();
            label1 = new Label();
            btnkelolauser = new Button();
            dataGridView1 = new DataGridView();
            btnformkasir = new Button();
            btnlogout = new Button();
            panel1 = new Panel();
            lbluser = new Label();
            lbljam = new Label();
            lbltanggal = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lbljudultabel = new Label();
            panelaksiuser = new Panel();
            btntambahuser = new Button();
            btnhapususer = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panelaksiuser.SuspendLayout();
            SuspendLayout();
            // 
            // btnriwayattransaksi
            // 
            btnriwayattransaksi.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnriwayattransaksi.Location = new Point(17, 337);
            btnriwayattransaksi.Margin = new Padding(3, 4, 3, 4);
            btnriwayattransaksi.Name = "btnriwayattransaksi";
            btnriwayattransaksi.Size = new Size(148, 46);
            btnriwayattransaksi.TabIndex = 11;
            btnriwayattransaksi.Text = "Riwayat Transaksi";
            btnriwayattransaksi.UseVisualStyleBackColor = true;
            // 
            // btnriwayatgudang
            // 
            btnriwayatgudang.Font = new Font("Segoe UI", 8F);
            btnriwayatgudang.Location = new Point(17, 283);
            btnriwayatgudang.Margin = new Padding(3, 4, 3, 4);
            btnriwayatgudang.Name = "btnriwayatgudang";
            btnriwayatgudang.Size = new Size(148, 46);
            btnriwayatgudang.TabIndex = 10;
            btnriwayatgudang.Text = "Riwayat Gudang";
            btnriwayatgudang.UseVisualStyleBackColor = true;
            // 
            // btndaftarbarang
            // 
            btndaftarbarang.Font = new Font("Segoe UI", 8F);
            btndaftarbarang.Location = new Point(17, 175);
            btndaftarbarang.Margin = new Padding(3, 4, 3, 4);
            btndaftarbarang.Name = "btndaftarbarang";
            btndaftarbarang.Size = new Size(148, 46);
            btndaftarbarang.TabIndex = 9;
            btndaftarbarang.Text = "Daftar Barang";
            btndaftarbarang.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(299, 54);
            label1.TabIndex = 8;
            label1.Text = "PANEL ADMIN";
            // 
            // btnkelolauser
            // 
            btnkelolauser.Font = new Font("Segoe UI", 8F);
            btnkelolauser.Location = new Point(17, 121);
            btnkelolauser.Margin = new Padding(3, 4, 3, 4);
            btnkelolauser.Name = "btnkelolauser";
            btnkelolauser.Size = new Size(148, 46);
            btnkelolauser.TabIndex = 7;
            btnkelolauser.Text = "Kelola Pengguna";
            btnkelolauser.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 43);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(892, 340);
            dataGridView1.TabIndex = 6;
            // 
            // btnformkasir
            // 
            btnformkasir.Font = new Font("Segoe UI", 8F);
            btnformkasir.Location = new Point(17, 229);
            btnformkasir.Margin = new Padding(3, 4, 3, 4);
            btnformkasir.Name = "btnformkasir";
            btnformkasir.Size = new Size(148, 46);
            btnformkasir.TabIndex = 12;
            btnformkasir.Text = "Form Kasir";
            btnformkasir.UseVisualStyleBackColor = true;
            // 
            // btnlogout
            // 
            btnlogout.Font = new Font("Segoe UI", 8F);
            btnlogout.Location = new Point(17, 505);
            btnlogout.Margin = new Padding(3, 4, 3, 4);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(148, 46);
            btnlogout.TabIndex = 13;
            btnlogout.Text = "Log Out";
            btnlogout.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.Controls.Add(lbluser);
            panel1.Controls.Add(lbljam);
            panel1.Controls.Add(lbltanggal);
            panel1.Location = new Point(849, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(217, 91);
            panel1.TabIndex = 14;
            // 
            // lbluser
            // 
            lbluser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbluser.AutoSize = true;
            lbluser.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbluser.Location = new Point(27, 6);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(116, 32);
            lbluser.TabIndex = 10;
            lbluser.Text = "Admin : -";
            // 
            // lbljam
            // 
            lbljam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbljam.AutoSize = true;
            lbljam.Location = new Point(27, 67);
            lbljam.Name = "lbljam";
            lbljam.Size = new Size(64, 25);
            lbljam.TabIndex = 12;
            lbljam.Text = "ini jam";
            // 
            // lbltanggal
            // 
            lbltanggal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbltanggal.AutoSize = true;
            lbltanggal.Location = new Point(27, 40);
            lbltanggal.Name = "lbltanggal";
            lbltanggal.Size = new Size(94, 25);
            lbltanggal.TabIndex = 11;
            lbltanggal.Text = "Tanggal : -";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            // 
            // lbljudultabel
            // 
            lbljudultabel.AutoSize = true;
            lbljudultabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbljudultabel.Location = new Point(3, 11);
            lbljudultabel.Name = "lbljudultabel";
            lbljudultabel.Size = new Size(170, 28);
            lbljudultabel.TabIndex = 15;
            lbljudultabel.Text = "Kelola Pengguna";
            // 
            // panelaksiuser
            // 
            panelaksiuser.Controls.Add(btntambahuser);
            panelaksiuser.Controls.Add(btnhapususer);
            panelaksiuser.Controls.Add(lbljudultabel);
            panelaksiuser.Controls.Add(dataGridView1);
            panelaksiuser.Location = new Point(171, 108);
            panelaksiuser.Name = "panelaksiuser";
            panelaksiuser.Size = new Size(895, 443);
            panelaksiuser.TabIndex = 16;
            // 
            // btntambahuser
            // 
            btntambahuser.Font = new Font("Segoe UI", 8F);
            btntambahuser.Location = new Point(609, 390);
            btntambahuser.Name = "btntambahuser";
            btntambahuser.Size = new Size(140, 50);
            btntambahuser.TabIndex = 17;
            btntambahuser.Text = "Tambah Pengguna";
            btntambahuser.UseVisualStyleBackColor = true;
            // 
            // btnhapususer
            // 
            btnhapususer.Font = new Font("Segoe UI", 8F);
            btnhapususer.Location = new Point(755, 390);
            btnhapususer.Name = "btnhapususer";
            btnhapususer.Size = new Size(140, 50);
            btnhapususer.TabIndex = 16;
            btnhapususer.Text = "Hapus Pengguna";
            btnhapususer.UseVisualStyleBackColor = true;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 564);
            Controls.Add(panelaksiuser);
            Controls.Add(panel1);
            Controls.Add(btnlogout);
            Controls.Add(btnformkasir);
            Controls.Add(btnriwayattransaksi);
            Controls.Add(btnriwayatgudang);
            Controls.Add(btndaftarbarang);
            Controls.Add(label1);
            Controls.Add(btnkelolauser);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormAdmin";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelaksiuser.ResumeLayout(false);
            panelaksiuser.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnriwayattransaksi;
        private Button btnriwayatgudang;
        private Button btndaftarbarang;
        private Label label1;
        private Button btnkelolauser;
        private DataGridView dataGridView1;
        private Button btnformkasir;
        private Button btnlogout;
        private Panel panel1;
        private Label lbluser;
        private Label lbljam;
        private Label lbltanggal;
        private System.Windows.Forms.Timer timer1;
        private Label lbljudultabel;
        private Panel panelaksiuser;
        private Button btntambahuser;
        private Button btnhapususer;
    }
}