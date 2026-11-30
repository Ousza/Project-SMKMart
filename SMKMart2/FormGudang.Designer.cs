namespace SMKMart2
{
    partial class FormGudang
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
            lblgudang = new Label();
            panel1 = new Panel();
            lbljam = new Label();
            lbltanggal = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            button5 = new Button();
            label1 = new Label();
            button1 = new Button();
            panel2 = new Panel();
            txtcari = new TextBox();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            btnhapusbarang = new Button();
            button3 = new Button();
            button6 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblgudang
            // 
            lblgudang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblgudang.AutoSize = true;
            lblgudang.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblgudang.Location = new Point(26, 6);
            lblgudang.Name = "lblgudang";
            lblgudang.Size = new Size(131, 32);
            lblgudang.TabIndex = 10;
            lblgudang.Text = "Gudang : -";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.Controls.Add(lblgudang);
            panel1.Controls.Add(lbljam);
            panel1.Controls.Add(lbltanggal);
            panel1.Location = new Point(825, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(241, 105);
            panel1.TabIndex = 23;
            // 
            // lbljam
            // 
            lbljam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbljam.AutoSize = true;
            lbljam.Location = new Point(33, 67);
            lbljam.Name = "lbljam";
            lbljam.Size = new Size(64, 25);
            lbljam.TabIndex = 12;
            lbljam.Text = "ini jam";
            // 
            // lbltanggal
            // 
            lbltanggal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbltanggal.AutoSize = true;
            lbltanggal.Location = new Point(29, 39);
            lbltanggal.Name = "lbltanggal";
            lbltanggal.Size = new Size(94, 25);
            lbltanggal.TabIndex = 11;
            lbltanggal.Text = "Tanggal : -";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button5.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(12, 510);
            button5.Name = "button5";
            button5.Size = new Size(148, 47);
            button5.TabIndex = 22;
            button5.Text = "Log Out";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.Location = new Point(12, 5);
            label1.Name = "label1";
            label1.Size = new Size(418, 67);
            label1.TabIndex = 18;
            label1.Text = "PANEL GUDANG";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 7F);
            button1.Location = new Point(12, 117);
            button1.Name = "button1";
            button1.Size = new Size(148, 47);
            button1.TabIndex = 17;
            button1.Text = "Tambahkan Barang";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(txtcari);
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(166, 116);
            panel2.Name = "panel2";
            panel2.Size = new Size(900, 441);
            panel2.TabIndex = 29;
            // 
            // txtcari
            // 
            txtcari.Location = new Point(166, 3);
            txtcari.Name = "txtcari";
            txtcari.PlaceholderText = "Scan Barcode/Cari Barang";
            txtcari.Size = new Size(241, 31);
            txtcari.TabIndex = 14;
            txtcari.TextChanged += textBox1_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 36);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(900, 405);
            dataGridView1.TabIndex = 12;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(0, 1);
            label2.Name = "label2";
            label2.Size = new Size(160, 32);
            label2.TabIndex = 13;
            label2.Text = "Daftar Barang";
            // 
            // btnhapusbarang
            // 
            btnhapusbarang.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnhapusbarang.Location = new Point(12, 222);
            btnhapusbarang.Name = "btnhapusbarang";
            btnhapusbarang.Size = new Size(148, 47);
            btnhapusbarang.TabIndex = 30;
            btnhapusbarang.Text = "Hapus Barang";
            btnhapusbarang.UseVisualStyleBackColor = true;
            btnhapusbarang.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(12, 275);
            button3.Name = "button3";
            button3.Size = new Size(148, 47);
            button3.TabIndex = 31;
            button3.Text = "Riwayat Barang";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.Location = new Point(12, 170);
            button6.Name = "button6";
            button6.Size = new Size(148, 47);
            button6.TabIndex = 32;
            button6.Text = "Restock";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // FormGudang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 564);
            Controls.Add(button6);
            Controls.Add(button3);
            Controls.Add(btnhapusbarang);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button5);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "FormGudang";
            Text = "FormGudang";
            WindowState = FormWindowState.Maximized;
            Load += FormGudang_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblgudang;
        private Panel panel1;
        private Label lbljam;
        private Label lbltanggal;
        private System.Windows.Forms.Timer timer1;
        private Button button5;
        private Label label1;
        private Button button1;
        private Panel panel2;
        private TextBox txtcari;
        private DataGridView dataGridView1;
        private Label label2;
        private Button btnhapusbarang;
        private Button button3;
        private Button button6;
    }
}