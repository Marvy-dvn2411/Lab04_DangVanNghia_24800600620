namespace Lab04_3
{
    partial class FormTimKiemSinhVien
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            pnlBoLoc = new Panel();
            lblTuKhoa = new Label();
            txtTuKhoa = new TextBox();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            lblDiemTu = new Label();
            numDiemTu = new NumericUpDown();
            lblDiemDen = new Label();
            numDiemDen = new NumericUpDown();
            chkBaoGomChuaCoDiem = new CheckBox();
            btnXoaBoLoc = new Button();
            lblKetQua = new Label();
            dgvKetQua = new DataGridView();
            pnlHeader.SuspendLayout();
            pnlBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(235, 242, 252);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(864, 62);
            pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(21, 67, 140);
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(864, 62);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "🔍  TRA CỨU SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBoLoc
            // 
            pnlBoLoc.BackColor = Color.White;
            pnlBoLoc.Controls.Add(lblTuKhoa);
            pnlBoLoc.Controls.Add(txtTuKhoa);
            pnlBoLoc.Controls.Add(lblKhoa);
            pnlBoLoc.Controls.Add(cboKhoa);
            pnlBoLoc.Controls.Add(lblDiemTu);
            pnlBoLoc.Controls.Add(numDiemTu);
            pnlBoLoc.Controls.Add(lblDiemDen);
            pnlBoLoc.Controls.Add(numDiemDen);
            pnlBoLoc.Controls.Add(chkBaoGomChuaCoDiem);
            pnlBoLoc.Controls.Add(btnXoaBoLoc);
            pnlBoLoc.Dock = DockStyle.Top;
            pnlBoLoc.Location = new Point(0, 62);
            pnlBoLoc.Name = "pnlBoLoc";
            pnlBoLoc.Size = new Size(864, 158);
            pnlBoLoc.TabIndex = 1;
            // 
            // lblTuKhoa
            // 
            lblTuKhoa.AutoSize = true;
            lblTuKhoa.Font = new Font("Segoe UI", 9F);
            lblTuKhoa.Location = new Point(22, 18);
            lblTuKhoa.Name = "lblTuKhoa";
            lblTuKhoa.Size = new Size(92, 15);
            lblTuKhoa.TabIndex = 0;
            lblTuKhoa.Text = "Mã SV / Họ tên:";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Font = new Font("Segoe UI", 9.5F);
            txtTuKhoa.Location = new Point(140, 14);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Nhập Mã SV hoặc Họ tên...";
            txtTuKhoa.Size = new Size(310, 24);
            txtTuKhoa.TabIndex = 1;
            txtTuKhoa.TextChanged += BoLoc_Changed;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9F);
            lblKhoa.Location = new Point(22, 54);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(37, 15);
            lblKhoa.TabIndex = 2;
            lblKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Font = new Font("Segoe UI", 9.5F);
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(140, 50);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(310, 24);
            cboKhoa.TabIndex = 3;
            cboKhoa.SelectedIndexChanged += BoLoc_Changed;
            // 
            // lblDiemTu
            // 
            lblDiemTu.AutoSize = true;
            lblDiemTu.Font = new Font("Segoe UI", 9F);
            lblDiemTu.Location = new Point(22, 90);
            lblDiemTu.Name = "lblDiemTu";
            lblDiemTu.Size = new Size(71, 15);
            lblDiemTu.TabIndex = 4;
            lblDiemTu.Text = "Điểm TB từ:";
            // 
            // numDiemTu
            // 
            numDiemTu.DecimalPlaces = 1;
            numDiemTu.Font = new Font("Segoe UI", 9.5F);
            numDiemTu.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numDiemTu.Location = new Point(140, 86);
            numDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemTu.Name = "numDiemTu";
            numDiemTu.Size = new Size(80, 24);
            numDiemTu.TabIndex = 5;
            numDiemTu.ValueChanged += BoLoc_Changed;
            // 
            // lblDiemDen
            // 
            lblDiemDen.AutoSize = true;
            lblDiemDen.Font = new Font("Segoe UI", 9F);
            lblDiemDen.Location = new Point(236, 90);
            lblDiemDen.Name = "lblDiemDen";
            lblDiemDen.Size = new Size(30, 15);
            lblDiemDen.TabIndex = 6;
            lblDiemDen.Text = "đến:";
            // 
            // numDiemDen
            // 
            numDiemDen.DecimalPlaces = 1;
            numDiemDen.Font = new Font("Segoe UI", 9.5F);
            numDiemDen.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numDiemDen.Location = new Point(276, 86);
            numDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemDen.Name = "numDiemDen";
            numDiemDen.Size = new Size(80, 24);
            numDiemDen.TabIndex = 7;
            numDiemDen.Value = new decimal(new int[] { 100, 0, 0, 65536 });
            numDiemDen.ValueChanged += BoLoc_Changed;
            // 
            // chkBaoGomChuaCoDiem
            // 
            chkBaoGomChuaCoDiem.AutoSize = true;
            chkBaoGomChuaCoDiem.Checked = true;
            chkBaoGomChuaCoDiem.CheckState = CheckState.Checked;
            chkBaoGomChuaCoDiem.Font = new Font("Segoe UI", 9F);
            chkBaoGomChuaCoDiem.Location = new Point(22, 124);
            chkBaoGomChuaCoDiem.Name = "chkBaoGomChuaCoDiem";
            chkBaoGomChuaCoDiem.Size = new Size(165, 19);
            chkBaoGomChuaCoDiem.TabIndex = 8;
            chkBaoGomChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
            chkBaoGomChuaCoDiem.UseVisualStyleBackColor = true;
            chkBaoGomChuaCoDiem.CheckedChanged += BoLoc_Changed;
            // 
            // btnXoaBoLoc
            // 
            btnXoaBoLoc.BackColor = Color.FromArgb(108, 117, 125);
            btnXoaBoLoc.FlatAppearance.BorderSize = 0;
            btnXoaBoLoc.FlatStyle = FlatStyle.Flat;
            btnXoaBoLoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoaBoLoc.ForeColor = Color.White;
            btnXoaBoLoc.Location = new Point(242, 118);
            btnXoaBoLoc.Name = "btnXoaBoLoc";
            btnXoaBoLoc.Size = new Size(114, 30);
            btnXoaBoLoc.TabIndex = 9;
            btnXoaBoLoc.Text = "↺  Xóa bộ lọc";
            btnXoaBoLoc.UseVisualStyleBackColor = false;
            btnXoaBoLoc.Click += btnXoaBoLoc_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKetQua.ForeColor = Color.FromArgb(21, 67, 140);
            lblKetQua.Location = new Point(22, 232);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(141, 17);
            lblKetQua.TabIndex = 2;
            lblKetQua.Text = "Tìm thấy: 0 sinh viên";
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(13, 71, 161);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(13, 71, 161);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKetQua.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKetQua.ColumnHeadersHeight = 32;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKetQua.EnableHeadersVisualStyles = false;
            dgvKetQua.Location = new Point(22, 256);
            dgvKetQua.MultiSelect = false;
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.ReadOnly = true;
            dgvKetQua.RowHeadersVisible = false;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.Size = new Size(820, 276);
            dgvKetQua.TabIndex = 3;
            dgvKetQua.CellFormatting += dgvKetQua_CellFormatting;
            // 
            // FormTimKiemSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(864, 551);
            Controls.Add(dgvKetQua);
            Controls.Add(lblKetQua);
            Controls.Add(pnlBoLoc);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(720, 460);
            Name = "FormTimKiemSinhVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tra cứu Sinh viên";
            Load += FormTimKiemSinhVien_Load;
            pnlHeader.ResumeLayout(false);
            pnlBoLoc.ResumeLayout(false);
            pnlBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlBoLoc;
        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label lblDiemTu;
        private System.Windows.Forms.NumericUpDown numDiemTu;
        private System.Windows.Forms.Label lblDiemDen;
        private System.Windows.Forms.NumericUpDown numDiemDen;
        private System.Windows.Forms.CheckBox chkBaoGomChuaCoDiem;
        private System.Windows.Forms.Button btnXoaBoLoc;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.DataGridView dgvKetQua;
    }
}
