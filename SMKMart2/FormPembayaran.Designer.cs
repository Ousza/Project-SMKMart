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
            panel2 = new Panel();
            label3 = new Label();
            textBox1 = new TextBox();
            label4 = new Label();
            panel3 = new Panel();
            label5 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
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
            rbcash.Location = new Point(48, 185);
            rbcash.Name = "rbcash";
            rbcash.Size = new Size(75, 29);
            rbcash.TabIndex = 2;
            rbcash.TabStop = true;
            rbcash.Text = "Cash";
            rbcash.UseVisualStyleBackColor = true;
            // 
            // rbdebit
            // 
            rbdebit.AutoSize = true;
            rbdebit.Location = new Point(155, 185);
            rbdebit.Name = "rbdebit";
            rbdebit.Size = new Size(80, 29);
            rbdebit.TabIndex = 3;
            rbdebit.TabStop = true;
            rbdebit.Text = "Debit";
            rbdebit.UseVisualStyleBackColor = true;
            // 
            // rbqris
            // 
            rbqris.AutoSize = true;
            rbqris.Location = new Point(270, 185);
            rbqris.Name = "rbqris";
            rbqris.Size = new Size(69, 29);
            rbqris.TabIndex = 4;
            rbqris.TabStop = true;
            rbqris.Text = "Qris";
            rbqris.UseVisualStyleBackColor = true;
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
            // panel2
            // 
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(14, 213);
            panel2.Name = "panel2";
            panel2.Size = new Size(370, 210);
            panel2.TabIndex = 6;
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
            // textBox1
            // 
            textBox1.Location = new Point(18, 62);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(332, 45);
            textBox1.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(18, 124);
            label4.Name = "label4";
            label4.Size = new Size(160, 38);
            label4.TabIndex = 2;
            label4.Text = "Kembalian :";
            // 
            // panel3
            // 
            panel3.Controls.Add(label5);
            panel3.Location = new Point(12, 8);
            panel3.Name = "panel3";
            panel3.Size = new Size(370, 210);
            panel3.TabIndex = 7;
            panel3.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 154);
            label5.Name = "label5";
            label5.Size = new Size(221, 25);
            label5.TabIndex = 0;
            label5.Text = " Scan QRIS di atas sebesar";
            // 
            // FormPembayaran
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 484);
            Controls.Add(panel2);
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
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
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
        private Panel panel2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private Panel panel3;
        private Label label5;
    }
}