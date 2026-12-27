namespace Lab04_2
{
    partial class FormQuanLyKhoa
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
            grpThongTinKhoa = new GroupBox();
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            lblNamThanhLap = new Label();
            numNamThanhLap = new NumericUpDown();
            chkChuaRoNam = new CheckBox();
            lblTongSoGiangVien = new Label();
            numTongSoGiangVien = new NumericUpDown();
            chkChuaRoGV = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvKhoa = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSo = new ToolStripStatusLabel();
            pnlHeader.SuspendLayout();
            grpThongTinKhoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTongSoGiangVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(235, 242, 252);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(884, 64);
            pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(21, 67, 140);
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(884, 64);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "🏛  QUẢN LÝ KHOA";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTinKhoa
            // 
            grpThongTinKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpThongTinKhoa.Controls.Add(lblTenKhoa);
            grpThongTinKhoa.Controls.Add(txtTenKhoa);
            grpThongTinKhoa.Controls.Add(lblNamThanhLap);
            grpThongTinKhoa.Controls.Add(numNamThanhLap);
            grpThongTinKhoa.Controls.Add(chkChuaRoNam);
            grpThongTinKhoa.Controls.Add(lblTongSoGiangVien);
            grpThongTinKhoa.Controls.Add(numTongSoGiangVien);
            grpThongTinKhoa.Controls.Add(chkChuaRoGV);
            grpThongTinKhoa.Controls.Add(btnThem);
            grpThongTinKhoa.Controls.Add(btnSua);
            grpThongTinKhoa.Controls.Add(btnXoa);
            grpThongTinKhoa.Controls.Add(btnLamMoi);
            grpThongTinKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpThongTinKhoa.Location = new Point(16, 80);
            grpThongTinKhoa.Name = "grpThongTinKhoa";
            grpThongTinKhoa.Size = new Size(288, 434);
            grpThongTinKhoa.TabIndex = 1;
            grpThongTinKhoa.TabStop = false;
            grpThongTinKhoa.Text = "Thông Tin Khoa";
            // 
            // lblTenKhoa
            // 
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Font = new Font("Segoe UI", 9F);
            lblTenKhoa.Location = new Point(16, 36);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(59, 15);
            lblTenKhoa.TabIndex = 0;
            lblTenKhoa.Text = "Tên Khoa:";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Font = new Font("Segoe UI", 9.5F);
            txtTenKhoa.Location = new Point(16, 58);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(256, 24);
            txtTenKhoa.TabIndex = 1;
            // 
            // lblNamThanhLap
            // 
            lblNamThanhLap.AutoSize = true;
            lblNamThanhLap.Font = new Font("Segoe UI", 9F);
            lblNamThanhLap.Location = new Point(16, 106);
            lblNamThanhLap.Name = "lblNamThanhLap";
            lblNamThanhLap.Size = new Size(88, 15);
            lblNamThanhLap.TabIndex = 2;
            lblNamThanhLap.Text = "Năm thành lập:";
            // 
            // numNamThanhLap
            // 
            numNamThanhLap.Enabled = false;
            numNamThanhLap.Font = new Font("Segoe UI", 9.5F);
            numNamThanhLap.Location = new Point(16, 128);
            numNamThanhLap.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNamThanhLap.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numNamThanhLap.Name = "numNamThanhLap";
            numNamThanhLap.Size = new Size(120, 24);
            numNamThanhLap.TabIndex = 3;
            numNamThanhLap.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // chkChuaRoNam
            // 
            chkChuaRoNam.AutoSize = true;
            chkChuaRoNam.Checked = true;
            chkChuaRoNam.CheckState = CheckState.Checked;
            chkChuaRoNam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkChuaRoNam.Location = new Point(148, 130);
            chkChuaRoNam.Name = "chkChuaRoNam";
            chkChuaRoNam.Size = new Size(71, 19);
            chkChuaRoNam.TabIndex = 4;
            chkChuaRoNam.Text = "Chưa rõ";
            chkChuaRoNam.UseVisualStyleBackColor = true;
            chkChuaRoNam.CheckedChanged += chkChuaRoNam_CheckedChanged;
            // 
            // lblTongSoGiangVien
            // 
            lblTongSoGiangVien.AutoSize = true;
            lblTongSoGiangVien.Font = new Font("Segoe UI", 9F);
            lblTongSoGiangVien.Location = new Point(16, 174);
            lblTongSoGiangVien.Name = "lblTongSoGiangVien";
            lblTongSoGiangVien.Size = new Size(113, 15);
            lblTongSoGiangVien.TabIndex = 5;
            lblTongSoGiangVien.Text = "Tổng số Giảng viên:";
            // 
            // numTongSoGiangVien
            // 
            numTongSoGiangVien.Enabled = false;
            numTongSoGiangVien.Font = new Font("Segoe UI", 9.5F);
            numTongSoGiangVien.Location = new Point(16, 196);
            numTongSoGiangVien.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numTongSoGiangVien.Name = "numTongSoGiangVien";
            numTongSoGiangVien.Size = new Size(120, 24);
            numTongSoGiangVien.TabIndex = 6;
            // 
            // chkChuaRoGV
            // 
            chkChuaRoGV.AutoSize = true;
            chkChuaRoGV.Checked = true;
            chkChuaRoGV.CheckState = CheckState.Checked;
            chkChuaRoGV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkChuaRoGV.Location = new Point(148, 198);
            chkChuaRoGV.Name = "chkChuaRoGV";
            chkChuaRoGV.Size = new Size(71, 19);
            chkChuaRoGV.TabIndex = 7;
            chkChuaRoGV.Text = "Chưa rõ";
            chkChuaRoGV.UseVisualStyleBackColor = true;
            chkChuaRoGV.CheckedChanged += chkChuaRoGV_CheckedChanged;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(16, 256);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(122, 42);
            btnThem.TabIndex = 8;
            btnThem.Text = "➕  Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(150, 256);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(122, 42);
            btnSua.TabIndex = 9;
            btnSua.Text = "✎  Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(16, 310);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(122, 42);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "✖  Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(150, 310);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(122, 42);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "↺  Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvKhoa
            // 
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AllowUserToDeleteRows = false;
            dgvKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoa.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(13, 71, 161);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(13, 71, 161);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKhoa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhoa.ColumnHeadersHeight = 34;
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhoa.EnableHeadersVisualStyles = false;
            dgvKhoa.Location = new Point(316, 86);
            dgvKhoa.MultiSelect = false;
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersVisible = false;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(552, 428);
            dgvKhoa.TabIndex = 2;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            dgvKhoa.CellFormatting += dgvKhoa_CellFormatting;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSo });
            statusStrip1.Location = new Point(0, 529);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(884, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(778, 17);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongSo
            // 
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(91, 17);
            lblTongSo.Text = "Tổng số Khoa: 0";
            // 
            // FormQuanLyKhoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(884, 551);
            Controls.Add(statusStrip1);
            Controls.Add(dgvKhoa);
            Controls.Add(grpThongTinKhoa);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(750, 480);
            Name = "FormQuanLyKhoa";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Khoa";
            Load += FormQuanLyKhoa_Load;
            pnlHeader.ResumeLayout(false);
            grpThongTinKhoa.ResumeLayout(false);
            grpThongTinKhoa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTongSoGiangVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpThongTinKhoa;
        private System.Windows.Forms.Label lblTenKhoa;
        private System.Windows.Forms.TextBox txtTenKhoa;
        private System.Windows.Forms.Label lblNamThanhLap;
        private System.Windows.Forms.NumericUpDown numNamThanhLap;
        private System.Windows.Forms.CheckBox chkChuaRoNam;
        private System.Windows.Forms.Label lblTongSoGiangVien;
        private System.Windows.Forms.NumericUpDown numTongSoGiangVien;
        private System.Windows.Forms.CheckBox chkChuaRoGV;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvKhoa;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblTrangThai;
        private System.Windows.Forms.ToolStripStatusLabel lblTongSo;
    }
}
