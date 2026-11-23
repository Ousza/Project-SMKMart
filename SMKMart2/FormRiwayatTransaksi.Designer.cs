namespace SMKMart2
{
    partial class FormRiwayatTransaksi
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
            label2 = new Label();
            dtpTanggal = new DateTimePicker();
            btnFilter = new Button();
            btnSemua = new Button();
            txtLog = new TextBox();
            btnTutup = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(125, 25);
            label2.TabIndex = 0;
            label2.Text = "Filter Tanggal :";
            // 
            // dtpTanggal
            // 
            dtpTanggal.Format = DateTimePickerFormat.Short;
            dtpTanggal.Location = new Point(135, 9);
            dtpTanggal.Name = "dtpTanggal";
            dtpTanggal.Size = new Size(151, 31);
            dtpTanggal.TabIndex = 1;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(290, 9);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(112, 34);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Cari";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // btnSemua
            // 
            btnSemua.Location = new Point(410, 9);
            btnSemua.Name = "btnSemua";
            btnSemua.Size = new Size(112, 34);
            btnSemua.TabIndex = 3;
            btnSemua.Text = "Tampilkan";
            btnSemua.UseVisualStyleBackColor = true;
            // 
            // txtLog
            // 
            txtLog.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.Location = new Point(12, 46);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(554, 377);
            txtLog.TabIndex = 4;
            // 
            // btnTutup
            // 
            btnTutup.Location = new Point(454, 438);
            btnTutup.Name = "btnTutup";
            btnTutup.Size = new Size(112, 34);
            btnTutup.TabIndex = 5;
            btnTutup.Text = "Tutup";
            btnTutup.UseVisualStyleBackColor = true;
            // 
            // FormRiwayatTransaksi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 484);
            Controls.Add(btnTutup);
            Controls.Add(txtLog);
            Controls.Add(btnSemua);
            Controls.Add(btnFilter);
            Controls.Add(dtpTanggal);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRiwayatTransaksi";
            StartPosition = FormStartPosition.CenterParent;
            Text = "RiwayatTransaksi - SMKMART";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtpTanggal;
        private Button btnFilter;
        private Button btnSemua;
        private TextBox txtLog;
        private Button btnTutup;
    }
}