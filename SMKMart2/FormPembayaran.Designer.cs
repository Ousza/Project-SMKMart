namespace SMKMart2
{
    partial class FormPembayaran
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
            panel1 = new Panel();
            lbltotaltagihan = new Label();
            label1 = new Label();
            rbcash = new RadioButton();
            rbdebit = new RadioButton();
            rbqris = new RadioButton();
            label2 = new Label();
            pnlcash = new Panel();
            lblkembalian = new Label();
            txtuangcash = new TextBox();
            label3 = new Label();
            pnlqris = new Panel();
            label6 = new Label();
            pnldebit = new Panel();
            btnsimulasiedc = new Button();
            textBox1 = new TextBox();
            lblinfodebit = new Label();
            label5 = new Label();
            cmbbank = new ComboBox();
            btnbatal = new Button();
            btnbayar = new Button();
            panel1.SuspendLayout();
            pnlcash.SuspendLayout();
            pnlqris.SuspendLayout();
            pnldebit.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(lbltotaltagihan);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-1, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(398, 130);
            panel1.TabIndex = 0;
            // 
            // lbltotaltagihan
            // 
            lbltotaltagihan.AutoSize = true;
            lbltotaltagihan.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltotaltagihan.Location = new Point(98, 60);
            lbltotaltagihan.Name = "lbltotaltagihan";
            lbltotaltagihan.Size = new Size(88, 45);
            lbltotaltagihan.TabIndex = 1;
            lbltotaltagihan.Text = "Rp 0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(98, 10);
            label1.Name = "label1";
            label1.Size = new Size(200, 32);
            label1.TabIndex = 0;
            label1.Text = "TOTAL TAGIHAN";
            // 
            // rbcash
            // 
            rbcash.AutoSize = true;
            rbcash.Location = new Point(55, 185);
            rbcash.Name = "rbcash";
            rbcash.Size = new Size(75, 29);
            rbcash.TabIndex = 2;
            rbcash.TabStop = true;
            rbcash.Text = "Cash";
            rbcash.UseVisualStyleBackColor = true;
            rbcash.CheckedChanged += rbcash_CheckedChanged;
            // 
            // rbdebit
            // 
            rbdebit.AutoSize = true;
            rbdebit.Location = new Point(165, 185);
            rbdebit.Name = "rbdebit";
            rbdebit.Size = new Size(80, 29);
            rbdebit.TabIndex = 3;
            rbdebit.TabStop = true;
            rbdebit.Text = "Debit";
            rbdebit.UseVisualStyleBackColor = true;
            rbdebit.CheckedChanged += rbdebit_CheckedChanged;
            // 
            // rbqris
            // 
            rbqris.AutoSize = true;
            rbqris.Location = new Point(280, 185);
            rbqris.Name = "rbqris";
            rbqris.Size = new Size(69, 29);
            rbqris.TabIndex = 4;
            rbqris.TabStop = true;
            rbqris.Text = "Qris";
            rbqris.UseVisualStyleBackColor = true;
            rbqris.CheckedChanged += rbqris_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 140);
            label2.Name = "label2";
            label2.Size = new Size(198, 38);
            label2.TabIndex = 5;
            label2.Text = "Metode Tunai";
            // 
            // pnlcash
            // 
            pnlcash.Controls.Add(lblkembalian);
            pnlcash.Controls.Add(txtuangcash);
            pnlcash.Controls.Add(label3);
            pnlcash.Location = new Point(15, 215);
            pnlcash.Name = "pnlcash";
            pnlcash.Size = new Size(370, 210);
            pnlcash.TabIndex = 6;
            // 
            // lblkembalian
            // 
            lblkembalian.AutoSize = true;
            lblkembalian.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblkembalian.Location = new Point(18, 124);
            lblkembalian.Name = "lblkembalian";
            lblkembalian.Size = new Size(160, 38);
            lblkembalian.TabIndex = 2;
            lblkembalian.Text = "Kembalian :";
            // 
            // txtuangcash
            // 
            txtuangcash.Font = new Font("Segoe UI", 12F);
            txtuangcash.Location = new Point(18, 62);
            txtuangcash.Multiline = true;
            txtuangcash.Name = "txtuangcash";
            txtuangcash.Size = new Size(332, 45);
            txtuangcash.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(18, 20);
            label3.Name = "label3";
            label3.Size = new Size(276, 30);
            label3.TabIndex = 0;
            label3.Text = "Masukkan Uang Tunai (Rp):";
            // 
            // pnlqris
            // 
            pnlqris.Controls.Add(label6);
            pnlqris.Location = new Point(15, 215);
            pnlqris.Name = "pnlqris";
            pnlqris.Size = new Size(370, 210);
            pnlqris.TabIndex = 8;
            pnlqris.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(80, 170);
            label6.Name = "label6";
            label6.Size = new Size(205, 32);
            label6.TabIndex = 0;
            label6.Text = " Scan QRIS di atas";
            // 
            // pnldebit
            // 
            pnldebit.Controls.Add(btnsimulasiedc);
            pnldebit.Controls.Add(textBox1);
            pnldebit.Controls.Add(lblinfodebit);
            pnldebit.Controls.Add(label5);
            pnldebit.Controls.Add(cmbbank);
            pnldebit.Location = new Point(15, 216);
            pnldebit.Name = "pnldebit";
            pnldebit.Size = new Size(370, 210);
            pnldebit.TabIndex = 7;
            pnldebit.Visible = false;
            // 
            // btnsimulasiedc
            // 
            btnsimulasiedc.FlatStyle = FlatStyle.System;
            btnsimulasiedc.Font = new Font("Segoe UI", 9F);
            btnsimulasiedc.Location = new Point(235, 148);
            btnsimulasiedc.Name = "btnsimulasiedc";
            btnsimulasiedc.Size = new Size(115, 33);
            btnsimulasiedc.TabIndex = 5;
            btnsimulasiedc.Text = "Simulasi EDC";
            btnsimulasiedc.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(35, 150);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(195, 31);
            textBox1.TabIndex = 4;
            // 
            // lblinfodebit
            // 
            lblinfodebit.AutoSize = true;
            lblinfodebit.Font = new Font("Segoe UI", 10F);
            lblinfodebit.Location = new Point(35, 105);
            lblinfodebit.Name = "lblinfodebit";
            lblinfodebit.Size = new Size(225, 28);
            lblinfodebit.TabIndex = 3;
            lblinfodebit.Text = "No Referensi / Approval:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(35, 25);
            label5.Name = "label5";
            label5.Size = new Size(159, 28);
            label5.TabIndex = 1;
            label5.Text = " Pilih Bank / EDC:";
            // 
            // cmbbank
            // 
            cmbbank.FormattingEnabled = true;
            cmbbank.Location = new Point(35, 62);
            cmbbank.Name = "cmbbank";
            cmbbank.Size = new Size(302, 33);
            cmbbank.TabIndex = 0;
            // 
            // btnbatal
            // 
            btnbatal.Location = new Point(150, 440);
            btnbatal.Name = "btnbatal";
            btnbatal.Size = new Size(112, 34);
            btnbatal.TabIndex = 7;
            btnbatal.Text = "Batal";
            btnbatal.UseVisualStyleBackColor = true;
            // 
            // btnbayar
            // 
            btnbayar.Location = new Point(270, 440);
            btnbayar.Name = "btnbayar";
            btnbayar.Size = new Size(112, 34);
            btnbayar.TabIndex = 8;
            btnbayar.Text = "Bayar";
            btnbayar.UseVisualStyleBackColor = true;
            // 
            // FormPembayaran
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 484);
            Controls.Add(pnlqris);
            Controls.Add(pnldebit);
            Controls.Add(pnlcash);
            Controls.Add(btnbayar);
            Controls.Add(btnbatal);
            Controls.Add(label2);
            Controls.Add(rbqris);
            Controls.Add(rbdebit);
            Controls.Add(rbcash);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPembayaran";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Pembayaran";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlcash.ResumeLayout(false);
            pnlcash.PerformLayout();
            pnlqris.ResumeLayout(false);
            pnlqris.PerformLayout();
            pnldebit.ResumeLayout(false);
            pnldebit.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label lbltotaltagihan;
        private RadioButton rbcash;
        private RadioButton rbdebit;
        private RadioButton rbqris;
        private Label label2;
        private Panel pnlcash;
        private Label label3;
        private Label lblkembalian;
        private TextBox txtuangcash;
        private Panel pnldebit;
        private Panel pnlqris;
        private Label label6;
        private Button btnbatal;
        private Button btnbayar;
        private ComboBox cmbbank;
        private Button btnsimulasiedc;
        private TextBox textBox1;
        private Label lblinfodebit;
        private Label label5;
    }
}