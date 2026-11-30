namespace SMKMart2
{
    partial class FormRestock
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
            txtid = new TextBox();
            txtnama = new TextBox();
            txtstoklama = new TextBox();
            numtambah = new NumericUpDown();
            btnbatal = new Button();
            btnsimpan = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lbljumlahtambah = new Label();
            ((System.ComponentModel.ISupportInitialize)numtambah).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(30, 5);
            label1.Name = "label1";
            label1.Size = new Size(211, 32);
            label1.TabIndex = 0;
            label1.Text = "RESTOCK BARANG";
            // 
            // txtid
            // 
            txtid.Location = new Point(136, 57);
            txtid.Name = "txtid";
            txtid.ReadOnly = true;
            txtid.Size = new Size(105, 31);
            txtid.TabIndex = 1;
            // 
            // txtnama
            // 
            txtnama.Location = new Point(136, 92);
            txtnama.Name = "txtnama";
            txtnama.ReadOnly = true;
            txtnama.Size = new Size(105, 31);
            txtnama.TabIndex = 2;
            // 
            // txtstoklama
            // 
            txtstoklama.Location = new Point(136, 127);
            txtstoklama.Name = "txtstoklama";
            txtstoklama.ReadOnly = true;
            txtstoklama.Size = new Size(105, 31);
            txtstoklama.TabIndex = 3;
            // 
            // numtambah
            // 
            numtambah.Location = new Point(30, 190);
            numtambah.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numtambah.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numtambah.Name = "numtambah";
            numtambah.Size = new Size(211, 31);
            numtambah.TabIndex = 4;
            numtambah.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnbatal
            // 
            btnbatal.Location = new Point(46, 229);
            btnbatal.Name = "btnbatal";
            btnbatal.Size = new Size(112, 34);
            btnbatal.TabIndex = 6;
            btnbatal.Text = "Batal";
            btnbatal.UseVisualStyleBackColor = true;
            // 
            // btnsimpan
            // 
            btnsimpan.Location = new Point(164, 229);
            btnsimpan.Name = "btnsimpan";
            btnsimpan.Size = new Size(112, 34);
            btnsimpan.TabIndex = 7;
            btnsimpan.Text = "Simpan";
            btnsimpan.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 60);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 8;
            label2.Text = "ID Barang";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 126);
            label3.Name = "label3";
            label3.Size = new Size(47, 25);
            label3.TabIndex = 9;
            label3.Text = "Stok";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 93);
            label4.Name = "label4";
            label4.Size = new Size(119, 25);
            label4.TabIndex = 10;
            label4.Text = "Nama Barang";
            // 
            // lbljumlahtambah
            // 
            lbljumlahtambah.AutoSize = true;
            lbljumlahtambah.Font = new Font("Segoe UI", 8F);
            lbljumlahtambah.Location = new Point(70, 163);
            lbljumlahtambah.Name = "lbljumlahtambah";
            lbljumlahtambah.Size = new Size(125, 21);
            lbljumlahtambah.TabIndex = 11;
            lbljumlahtambah.Text = "Jumlah Tambah :";
            // 
            // FormRestock
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(278, 264);
            Controls.Add(lbljumlahtambah);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnsimpan);
            Controls.Add(btnbatal);
            Controls.Add(numtambah);
            Controls.Add(txtstoklama);
            Controls.Add(txtnama);
            Controls.Add(txtid);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "FormRestock";
            StartPosition = FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)numtambah).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtid;
        private TextBox txtnama;
        private TextBox textBox2;
        private TextBox txtstoklama;
        private NumericUpDown numtambah;
        private Button btnbatal;
        private Button btnsimpan;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lbljumlahtambah;
    }
}