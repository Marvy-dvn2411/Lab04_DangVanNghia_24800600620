using Lab04_3.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab04_3
{
    public partial class FormChinh : Form
    {
        // Id của sinh viên đang được chọn để sửa/xóa (null = chế độ thêm mới)
        private int? idDangSua = null;

        public FormChinh()
        {
            InitializeComponent();
        }

        private void FormChinh_Load(object? sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();

                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
                cboKhoa.DataSource = listKhoa;

                if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách khoa:\n{ex.Message}",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listStudent = db.SinhViens.Include(sv => sv.Khoa).ToList();
                dgvSinhVien.DataSource = listStudent;
                lblTongSo.Text = $"Tổng số sinh viên: {listStudent.Count}";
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

        private bool KiemTraHopLe(out double? diemTB)
        {
            diemTB = null;
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Họ tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(maSV)) txtMaSV.Focus();
                else txtHoTen.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem))
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                if (diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải nằm trong khoảng 0 – 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                diemTB = diem;
            }

            if (cboKhoa.SelectedItem is not Khoa)
            {
                MessageBox.Show("Vui lòng chọn Khoa (hoặc bấm + để thêm khoa mới)!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnThemKhoa_Click(object? sender, EventArgs e)
        {
            using FormThemKhoa formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string tenKhoaMoi = formThemKhoa.TenKhoaMoi!.Trim();
                    using var db = new QuanLySinhVienDbContext();

                    if (db.Khoas.Any(k => k.TenKhoa.ToLower() == tenKhoaMoi.ToLower()))
                    {
                        MessageBox.Show($"Khoa \"{tenKhoaMoi}\" đã tồn tại!", "Trùng dữ liệu",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    db.Khoas.Add(new Khoa { TenKhoa = tenKhoaMoi });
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

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraHopLe(out double? diemTB)) return;

            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            Khoa khoa = (Khoa)cboKhoa.SelectedItem!;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                if (db.SinhViens.Any(sv => sv.MaSV == maSV))
                {
                    MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaSV.Focus();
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
                db.SaveChanges();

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

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa trên danh sách!", "Chưa chọn sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraHopLe(out double? diemTB)) return;

            string hoTen = txtHoTen.Text.Trim();
            Khoa khoa = (Khoa)cboKhoa.SelectedItem!;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                var sv = db.SinhViens.Find(idDangSua.Value);
                if (sv == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên cần sửa trong cơ sở dữ liệu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LamMoiForm();
                    LayDanhSachSinhVien();
                    return;
                }

                sv.HoTen = hoTen;
                sv.NgaySinh = dtpNgaySinh.Value;
                sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                sv.KhoaId = khoa.Id;
                sv.DiemTB = diemTB;

                db.SaveChanges();

                MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trên danh sách!", "Chưa chọn sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{txtHoTen.Text.Trim()}\" (Mã SV: {txtMaSV.Text.Trim()})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                var sv = db.SinhViens.Find(idDangSua.Value);
                if (sv == null)
                {
                    MessageBox.Show("Sinh viên không còn tồn tại trong cơ sở dữ liệu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LamMoiForm();
                    LayDanhSachSinhVien();
                    return;
                }

                db.SinhViens.Remove(sv);
                db.SaveChanges();

                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
        }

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
            cboKhoa.SelectedValue = sv.KhoaId;
            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";
            idDangSua = sv.Id;
            txtMaSV.Enabled = false;
        }

        private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvSinhVien.Columns[e.ColumnIndex].Name;
            if (colName == "DiemTB" && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
            else if (colName == "NgaySinh" && e.Value is DateTime dt)
            {
                e.Value = dt.ToString("dd/MM/yyyy");
                e.FormattingApplied = true;
            }
        }

        private void quanLyKhoaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using FormQuanLyKhoa formQuanLyKhoa = new FormQuanLyKhoa();
            formQuanLyKhoa.ShowDialog(this);

            LayDanhSachKhoa();
            LayDanhSachSinhVien();
        }

        private void timKiemToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using FormTimKiemSinhVien formTimKiem = new FormTimKiemSinhVien();
            formTimKiem.ShowDialog(this);
        }

        private void thoatToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
