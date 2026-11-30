namespace SMKMart2
{
    partial class FormRiwayatBarang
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
            lblfilter = new Label();
            cmbfilter = new ComboBox();
            dgvriwayat = new DataGridView();
            btntutup = new Button();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvriwayat).BeginInit();
            SuspendLayout();
            // 
            // lblfilter
            // 
            lblfilter.AutoSize = true;
            lblfilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblfilter.Location = new Point(12, 21);
            lblfilter.Name = "lblfilter";
            lblfilter.Size = new Size(162, 28);
            lblfilter.TabIndex = 0;
            lblfilter.Text = "Filter Aktivitas :";
            // 
            // cmbfilter
            // 
            cmbfilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbfilter.FormattingEnabled = true;
            cmbfilter.Location = new Point(180, 21);
            cmbfilter.Name = "cmbfilter";
            cmbfilter.Size = new Size(182, 33);
            cmbfilter.TabIndex = 1;
            // 
            // dgvriwayat
            // 
            dgvriwayat.AllowUserToAddRows = false;
            dgvriwayat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvriwayat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvriwayat.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dgvriwayat.Location = new Point(12, 60);
            dgvriwayat.Name = "dgvriwayat";
            dgvriwayat.ReadOnly = true;
            dgvriwayat.RowHeadersVisible = false;
            dgvriwayat.RowHeadersWidth = 62;
            dgvriwayat.Size = new Size(704, 319);
            dgvriwayat.TabIndex = 2;
            // 
            // btntutup
            // 
            btntutup.Location = new Point(604, 385);
            btntutup.Name = "btntutup";
            btntutup.Size = new Size(112, 34);
            btntutup.TabIndex = 3;
            btntutup.Text = "Tutup";
            btntutup.UseVisualStyleBackColor = true;
            // 
            // Column1
            // 
            Column1.HeaderText = "Waktu";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Jenis Aktivitas";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Keterangan Barang";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // FormRiwayatBarang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(728, 424);
            Controls.Add(btntutup);
            Controls.Add(dgvriwayat);
            Controls.Add(cmbfilter);
            Controls.Add(lblfilter);
            Name = "FormRiwayatBarang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Riwayat Aktivitas Barang ";
            ((System.ComponentModel.ISupportInitialize)dgvriwayat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblfilter;
        private ComboBox cmbfilter;
        private DataGridView dgvriwayat;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button btntutup;
    }
}