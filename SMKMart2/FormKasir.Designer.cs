namespace SMKMart2
{
    partial class FormKasir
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
            button1 = new Button();
            label1 = new Label();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            lblkasir = new Label();
            lbltanggal = new Label();
            lbljam = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1 = new Panel();
            txtcari = new TextBox();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            lbltotal = new Label();
            button2 = new Button();
            panel2 = new Panel();
            dataGridView2 = new DataGridView();
            label3 = new Label();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 7F);
            button1.Location = new Point(12, 120);
            button1.Name = "button1";
            button1.Size = new Size(190, 70);
            button1.TabIndex = 1;
            button1.Text = "Tambahkan Ke Keranjang";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(343, 67);
            label1.TabIndex = 2;
            label1.Text = "PANEL KASIR";
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button3.Location = new Point(642, 661);
            button3.Name = "button3";
            button3.Size = new Size(424, 76);
            button3.TabIndex = 4;
            button3.Text = "Checkout";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button4.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(12, 586);
            button4.Name = "button4";
            button4.Size = new Size(190, 70);
            button4.TabIndex = 5;
            button4.Text = "Riwayat Transaksi";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button5.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(12, 666);
            button5.Name = "button5";
            button5.Size = new Size(190, 70);
            button5.TabIndex = 6;
            button5.Text = "Log Out";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // lblkasir
            // 
            lblkasir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblkasir.AutoSize = true;
            lblkasir.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblkasir.Location = new Point(10, 6);
            lblkasir.Name = "lblkasir";
            lblkasir.Size = new Size(99, 32);
            lblkasir.TabIndex = 10;
            lblkasir.Text = "Kasir : -";
            // 
            // lbltanggal
            // 
            lbltanggal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbltanggal.AutoSize = true;
            lbltanggal.Location = new Point(10, 40);
            lbltanggal.Name = "lbltanggal";
            lbltanggal.Size = new Size(94, 25);
            lbltanggal.TabIndex = 11;
            lbltanggal.Text = "Tanggal : -";
            // 
            // lbljam
            // 
            lbljam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbljam.AutoSize = true;
            lbljam.Location = new Point(10, 67);
            lbljam.Name = "lbljam";
            lbljam.Size = new Size(64, 25);
            lbljam.TabIndex = 12;
            lbljam.Text = "ini jam";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.Controls.Add(lblkasir);
            panel1.Controls.Add(lbljam);
            panel1.Controls.Add(lbltanggal);
            panel1.Location = new Point(846, 7);
            panel1.Name = "panel1";
            panel1.Size = new Size(217, 91);
            panel1.TabIndex = 13;
            // 
            // txtcari
            // 
            txtcari.Location = new Point(170, 2);
            txtcari.Name = "txtcari";
            txtcari.PlaceholderText = "Scan Barcode/Cari Barang";
            txtcari.Size = new Size(236, 31);
            txtcari.TabIndex = 11;
            txtcari.TextChanged += txtcari_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(2, 35);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(389, 611);
            dataGridView1.TabIndex = 9;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(160, 32);
            label2.TabIndex = 10;
            label2.Text = "Daftar Barang";
            // 
            // lbltotal
            // 
            lbltotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lbltotal.AutoSize = true;
            lbltotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltotal.Location = new Point(1, 510);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(164, 38);
            lbltotal.TabIndex = 16;
            lbltotal.Text = "Total : Rp 0";
            lbltotal.Click += lbltotal_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 7F);
            button2.Location = new Point(12, 200);
            button2.Name = "button2";
            button2.Size = new Size(190, 70);
            button2.TabIndex = 17;
            button2.Text = "Hapus Dari Keranjang";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panel2.Controls.Add(dataGridView2);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(lbltotal);
            panel2.Location = new Point(642, 104);
            panel2.Name = "panel2";
            panel2.Size = new Size(421, 551);
            panel2.TabIndex = 19;
            panel2.Paint += panel2_Paint;
            // 
            // dataGridView2
            // 
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(3, 43);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.Size = new Size(418, 328);
            dataGridView2.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(3, 8);
            label3.Name = "label3";
            label3.Size = new Size(121, 32);
            label3.TabIndex = 11;
            label3.Text = "Keranjang";
            label3.Click += label3_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(txtcari);
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(218, 79);
            panel3.Name = "panel3";
            panel3.Size = new Size(391, 649);
            panel3.TabIndex = 20;
            // 
            // FormKasir
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 740);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(button2);
            Controls.Add(panel1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(label1);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "FormKasir";
            Text = "FormKasir";
            WindowState = FormWindowState.Maximized;
            Load += FormKasir_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Label label1;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label lblkasir;
        private Label lbltanggal;
        private Label lbljam;
        private System.Windows.Forms.Timer timer1;
        private Panel panel1;
        private Label label2;
        private DataGridView dataGridView1;
        private TextBox txtcari;
        private Label lbltotal;
        private Button button2;
        private Panel panel2;
        private DataGridView dataGridView2;
        private Label label3;
        private Panel panel3;
    }
}