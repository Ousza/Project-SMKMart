namespace SMKMart2
{
    partial class FormTambahBarang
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtid = new TextBox();
            txtnama = new TextBox();
            btnsimpan = new Button();
            btnbatal = new Button();
            cmbkategori = new ComboBox();
            numjumlah = new NumericUpDown();
            label6 = new Label();
            numharga = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numjumlah).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numharga).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(80, 9);
            label1.Name = "label1";
            label1.Size = new Size(347, 38);
            label1.TabIndex = 0;
            label1.Text = "TAMBAH BARANG BARU";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 80);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 1;
            label2.Text = "ID Barang";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 280);
            label3.Name = "label3";
            label3.Size = new Size(67, 25);
            label3.TabIndex = 2;
            label3.Text = "Jumlah";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 180);
            label4.Name = "label4";
            label4.Size = new Size(78, 25);
            label4.TabIndex = 3;
            label4.Text = "Kategori";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(47, 130);
            label5.Name = "label5";
            label5.Size = new Size(119, 25);
            label5.TabIndex = 4;
            label5.Text = "Nama Barang";
            // 
            // txtid
            // 
            txtid.Location = new Point(190, 80);
            txtid.Name = "txtid";
            txtid.ReadOnly = true;
            txtid.Size = new Size(275, 31);
            txtid.TabIndex = 5;
            // 
            // txtnama
            // 
            txtnama.Location = new Point(190, 130);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(275, 31);
            txtnama.TabIndex = 6;
            // 
            // btnsimpan
            // 
            btnsimpan.Location = new Point(270, 355);
            btnsimpan.Name = "btnsimpan";
            btnsimpan.Size = new Size(112, 34);
            btnsimpan.TabIndex = 9;
            btnsimpan.Text = "Simpan";
            btnsimpan.UseVisualStyleBackColor = true;
            btnsimpan.Click += btnsimpan_Click_1;
            // 
            // btnbatal
            // 
            btnbatal.Location = new Point(390, 355);
            btnbatal.Name = "btnbatal";
            btnbatal.Size = new Size(112, 34);
            btnbatal.TabIndex = 10;
            btnbatal.Text = "Batal";
            btnbatal.UseVisualStyleBackColor = true;
            btnbatal.Click += btnbatal_Click_1;
            // 
            // cmbkategori
            // 
            cmbkategori.FormattingEnabled = true;
            cmbkategori.Items.AddRange(new object[] { "Makanan", "Minuman", "Snack" });
            cmbkategori.Location = new Point(190, 180);
            cmbkategori.Name = "cmbkategori";
            cmbkategori.Size = new Size(275, 33);
            cmbkategori.TabIndex = 11;
            cmbkategori.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // numjumlah
            // 
            numjumlah.Location = new Point(190, 280);
            numjumlah.Name = "numjumlah";
            numjumlah.Size = new Size(85, 31);
            numjumlah.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(47, 230);
            label6.Name = "label6";
            label6.Size = new Size(60, 25);
            label6.TabIndex = 13;
            label6.Text = "Harga";
            // 
            // numharga
            // 
            numharga.Location = new Point(190, 230);
            numharga.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numharga.Name = "numharga";
            numharga.Size = new Size(180, 31);
            numharga.TabIndex = 15;
            // 
            // FormTambahBarang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(508, 394);
            Controls.Add(numharga);
            Controls.Add(label6);
            Controls.Add(numjumlah);
            Controls.Add(cmbkategori);
            Controls.Add(btnbatal);
            Controls.Add(btnsimpan);
            Controls.Add(txtnama);
            Controls.Add(txtid);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormTambahBarang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormTambahBarang";
            ((System.ComponentModel.ISupportInitialize)numjumlah).EndInit();
            ((System.ComponentModel.ISupportInitialize)numharga).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtid;
        private TextBox txtnama;
        private Button btnsimpan;
        private Button btnbatal;
        private ComboBox cmbkategori;
        private NumericUpDown numjumlah;
        private Label label6;
        private NumericUpDown numharga;
    }
}