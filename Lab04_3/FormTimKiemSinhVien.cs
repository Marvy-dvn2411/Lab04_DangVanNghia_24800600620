using Lab04_3.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab04_3
{
    public partial class FormTimKiemSinhVien : Form
    {
        // Cờ tạm chặn tìm kiếm liên tục khi đang khởi tạo hoặc nhấn Xóa bộ lọc
        private bool dangCapNhatBoLoc = false;

        public FormTimKiemSinhVien()
        {
            InitializeComponent();
        }

        private void FormTimKiemSinhVien_Load(object? sender, EventArgs e)
        {
            TaiDanhSachKhoa();
            ThucHienTimKiem();
        }

        private void TaiDanhSachKhoa()
        {
            dangCapNhatBoLoc = true;
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();

                // Thêm mục mặc định "-- Tất cả Khoa --" có Id = 0
                listKhoa.Insert(0, new Khoa { Id = 0, TenKhoa = "-- Tất cả Khoa --" });

                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
                cboKhoa.DataSource = listKhoa;
                cboKhoa.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách Khoa:\n{ex.Message}",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                dangCapNhatBoLoc = false;
            }
        }

        private void ThucHienTimKiem()
        {
            if (dangCapNhatBoLoc) return;

            double diemTu = (double)numDiemTu.Value;
            double diemDen = (double)numDiemDen.Value;

            if (diemTu > diemDen)
            {
                dgvKetQua.DataSource = new List<SinhVien>();
                lblKetQua.Text = "Khoảng điểm không hợp lệ (Điểm từ phải ≤ Điểm đến)";
                return;
            }

            try
            {
                using var db = new QuanLySinhVienDbContext();
                IQueryable<SinhVien> truyVan = db.SinhViens.Include(sv => sv.Khoa).AsQueryable();

                // Lọc theo Mã SV hoặc Họ tên (không phân biệt hoa/thường)
                string tuKhoa = txtTuKhoa.Text.Trim();
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    string tuKhoaLower = tuKhoa.ToLower();
                    truyVan = truyVan.Where(sv =>
                        sv.MaSV.ToLower().Contains(tuKhoaLower) ||
                        sv.HoTen.ToLower().Contains(tuKhoaLower));
                }

                // Lọc theo Khoa nếu có chọn Khoa cụ thể (Id > 0)
                if (cboKhoa.SelectedItem is Khoa khoaChon && khoaChon.Id > 0)
                {
                    truyVan = truyVan.Where(sv => sv.KhoaId == khoaChon.Id);
                }

                // Tải ra bộ nhớ để xử lý chính xác điều kiện Điểm TB nullable
                bool baoGomChuaCoDiem = chkBaoGomChuaCoDiem.Checked;
                var ketQua = truyVan
                    .ToList()
                    .Where(sv => sv.DiemTB.HasValue
                        ? (sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen)
                        : baoGomChuaCoDiem)
                    .ToList();

                dgvKetQua.DataSource = ketQua;
                lblKetQua.Text = $"Tìm thấy: {ketQua.Count} sinh viên";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể thực hiện tìm kiếm:\n{ex.Message}\n\n" +
                    "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblKetQua.Text = "Tìm thấy: 0 sinh viên";
            }
        }

        private void BoLoc_Changed(object? sender, EventArgs e)
        {
            ThucHienTimKiem();
        }

        private void btnXoaBoLoc_Click(object? sender, EventArgs e)
        {
            dangCapNhatBoLoc = true;
            try
            {
                txtTuKhoa.Clear();
                if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
                numDiemTu.Value = 0.0m;
                numDiemDen.Value = 10.0m;
                chkBaoGomChuaCoDiem.Checked = true;
            }
            finally
            {
                dangCapNhatBoLoc = false;
            }

            ThucHienTimKiem();
            txtTuKhoa.Focus();
        }

        private void dgvKetQua_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvKetQua.Columns[e.ColumnIndex].Name;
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
    }
}
