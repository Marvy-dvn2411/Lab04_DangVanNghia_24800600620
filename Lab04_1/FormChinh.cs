using Lab04_1.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab04_1
{
    public partial class FormChinh : Form
    {
        // Id của sinh viên đang được chọn để sửa (null = đang ở chế độ nhập sinh viên mới)
        private int? idDangSua = null;

        public FormChinh()
        {
            InitializeComponent();
        }

        // ===== 6.2 Form_Load =====
        private void FormChinh_Load(object? sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        // ===== 6.1 Thêm khoa =====
        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            FormThemKhoa formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var db = new QuanLySinhVienDbContext();
                    db.Khoas.Add(new Khoa { TenKhoa = formThemKhoa.TenKhoaMoi! });
                    db.SaveChanges();
                    LayDanhSachKhoa();
                    MessageBox.Show("Thêm khoa mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listKhoa = db.Khoas.ToList();

                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
                cboKhoa.DataSource = listKhoa;

                if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách khoa:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listStudent = db.SinhViens.Include(sv => sv.Khoa).ToList();
                dgvSinhVien.DataSource = listStudent;
                lblTongSo.Text = $"Tổng số sinh viên: {db.SinhViens.Count()}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể kết nối cơ sở dữ liệu:\n{ex.Message}\n\n" +
                    "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;

            txtMaSV.Enabled = true;
            idDangSua = null;
            dgvSinhVien.ClearSelection();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        // ===== 6.3 Thêm sinh viên =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            // --- Validate ---
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            double? diemTB = null;

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Họ tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem))
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải nằm trong khoảng 0 – 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                diemTB = diem;
            }

            if (cboKhoa.SelectedItem is not Khoa khoa)
            {
                MessageBox.Show("Vui lòng chọn Khoa (hoặc bấm + để thêm khoa mới)!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- Lưu ---
            try
            {
                using var db = new QuanLySinhVienDbContext();

                // Kiểm tra trùng Mã SV bằng truy vấn THẬT trong database
                if (db.SinhViens.Any(sv => sv.MaSV == maSV))
                {
                    MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.SinhViens.Add(new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    KhoaId = khoa.Id,
                    DiemTB = diemTB
                });
                db.SaveChanges();   // BẮT BUỘC: chưa gọi thì chưa ghi thật xuống database

                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== 6.4 Chọn sinh viên trên DataGridView =====
        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            SinhVien? sv = dgvSinhVien.Rows[e.RowIndex].DataBoundItem as SinhVien;
            if (sv == null) return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cboKhoa.SelectedValue = sv.KhoaId;   // so khớp theo Id (an toàn hơn SelectedItem vì khác DbContext)
            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";
            idDangSua = sv.Id;
            txtMaSV.Enabled = false;   // khóa Mã SV vì đây là khóa định danh, không cho đổi khi sửa
        }
    }
}
