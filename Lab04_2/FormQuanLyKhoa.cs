using Lab04_2.Models;

namespace Lab04_2
{
    public partial class FormQuanLyKhoa : Form
    {
        // Id của khoa đang được chọn để sửa/xóa (null = chế độ thêm mới)
        private int? idDangSua = null;

        public FormQuanLyKhoa()
        {
            InitializeComponent();
        }

        private void FormQuanLyKhoa_Load(object? sender, EventArgs e)
        {
            LamMoiForm();
            LayDanhSachKhoa();
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();

                dgvKhoa.DataSource = listKhoa;
                if (dgvKhoa.Columns["Id"] != null)
                {
                    dgvKhoa.Columns["Id"]!.Visible = false;
                }

                lblTongSo.Text = $"Tổng số Khoa: {listKhoa.Count}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách Khoa:\n{ex.Message}\n\n" +
                    "Kiểm tra: đã chạy Update-Database chưa?",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
        }

        private void LamMoiForm()
        {
            txtTenKhoa.Clear();
            chkChuaRoNam.Checked = true;
            numNamThanhLap.Value = 1900;
            numNamThanhLap.Enabled = false;

            chkChuaRoGV.Checked = true;
            numTongSoGiangVien.Value = 0;
            numTongSoGiangVien.Enabled = false;

            idDangSua = null;
            dgvKhoa.ClearSelection();
            txtTenKhoa.Focus();
        }

        private bool KiemTraHopLe(out string tenKhoa, out int? namThanhLap, out int? tongSoGiangVien)
        {
            tenKhoa = txtTenKhoa.Text.Trim();
            namThanhLap = null;
            tongSoGiangVien = null;

            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                MessageBox.Show("Vui lòng nhập Tên Khoa!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return false;
            }

            if (!chkChuaRoNam.Checked)
            {
                int nam = (int)numNamThanhLap.Value;
                int namHienTai = DateTime.Now.Year;
                if (nam < 1900 || nam > namHienTai)
                {
                    MessageBox.Show($"Năm thành lập phải nằm trong khoảng 1900 – {namHienTai}!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numNamThanhLap.Focus();
                    return false;
                }
                namThanhLap = nam;
            }

            if (!chkChuaRoGV.Checked)
            {
                int soGV = (int)numTongSoGiangVien.Value;
                if (soGV < 0)
                {
                    MessageBox.Show("Tổng số Giảng viên không được là số âm!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numTongSoGiangVien.Focus();
                    return false;
                }
                tongSoGiangVien = soGV;
            }

            return true;
        }

        private void chkChuaRoNam_CheckedChanged(object? sender, EventArgs e)
        {
            numNamThanhLap.Enabled = !chkChuaRoNam.Checked;
        }

        private void chkChuaRoGV_CheckedChanged(object? sender, EventArgs e)
        {
            numTongSoGiangVien.Enabled = !chkChuaRoGV.Checked;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraHopLe(out string tenKhoa, out int? namThanhLap, out int? tongSoGiangVien))
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                if (db.Khoas.Any(k => k.TenKhoa.ToLower() == tenKhoa.ToLower()))
                {
                    MessageBox.Show($"Khoa \"{tenKhoa}\" đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKhoa.Focus();
                    return;
                }

                db.Khoas.Add(new Khoa
                {
                    TenKhoa = tenKhoa,
                    NamThanhLap = namThanhLap,
                    TongSoGiangVien = tongSoGiangVien
                });
                db.SaveChanges();

                MessageBox.Show("Thêm Khoa mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Thêm Khoa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa cần sửa trên danh sách!", "Chưa chọn Khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraHopLe(out string tenKhoa, out int? namThanhLap, out int? tongSoGiangVien))
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                if (db.Khoas.Any(k => k.TenKhoa.ToLower() == tenKhoa.ToLower() && k.Id != idDangSua.Value))
                {
                    MessageBox.Show($"Tên Khoa \"{tenKhoa}\" đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKhoa.Focus();
                    return;
                }

                var khoa = db.Khoas.Find(idDangSua.Value);
                if (khoa == null)
                {
                    MessageBox.Show("Không tìm thấy Khoa cần sửa trong cơ sở dữ liệu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LamMoiForm();
                    LayDanhSachKhoa();
                    return;
                }

                khoa.TenKhoa = tenKhoa;
                khoa.NamThanhLap = namThanhLap;
                khoa.TongSoGiangVien = tongSoGiangVien;
                db.SaveChanges();

                MessageBox.Show("Cập nhật Khoa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật Khoa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa cần xóa trên danh sách!", "Chưa chọn Khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new QuanLySinhVienDbContext();

                // Kiểm tra ràng buộc khóa ngoại: không cho xóa Khoa đang có sinh viên
                int soSinhVien = db.SinhViens.Count(sv => sv.KhoaId == idDangSua.Value);
                if (soSinhVien > 0)
                {
                    MessageBox.Show(
                        $"Không thể xóa Khoa \"{txtTenKhoa.Text.Trim()}\" vì hiện vẫn còn {soSinhVien} sinh viên thuộc Khoa này!\n" +
                        "Vui lòng chuyển hoặc xóa các sinh viên thuộc Khoa này trước khi xóa Khoa.",
                        "Không thể xóa Khoa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var xacNhan = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa Khoa \"{txtTenKhoa.Text.Trim()}\"?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes) return;

                var khoa = db.Khoas.Find(idDangSua.Value);
                if (khoa == null)
                {
                    MessageBox.Show("Khoa không còn tồn tại trong cơ sở dữ liệu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LamMoiForm();
                    LayDanhSachKhoa();
                    return;
                }

                db.Khoas.Remove(khoa);
                db.SaveChanges();

                MessageBox.Show("Xóa Khoa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa Khoa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvKhoa_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Khoa? khoa = dgvKhoa.Rows[e.RowIndex].DataBoundItem as Khoa;
            if (khoa == null) return;

            idDangSua = khoa.Id;
            txtTenKhoa.Text = khoa.TenKhoa;

            if (khoa.NamThanhLap.HasValue)
            {
                chkChuaRoNam.Checked = false;
                decimal nam = Math.Clamp(khoa.NamThanhLap.Value, (int)numNamThanhLap.Minimum, (int)numNamThanhLap.Maximum);
                numNamThanhLap.Value = nam;
            }
            else
            {
                chkChuaRoNam.Checked = true;
                numNamThanhLap.Value = 1900;
            }

            if (khoa.TongSoGiangVien.HasValue)
            {
                chkChuaRoGV.Checked = false;
                decimal soGV = Math.Clamp(khoa.TongSoGiangVien.Value, (int)numTongSoGiangVien.Minimum, (int)numTongSoGiangVien.Maximum);
                numTongSoGiangVien.Value = soGV;
            }
            else
            {
                chkChuaRoGV.Checked = true;
                numTongSoGiangVien.Value = 0;
            }
        }

        private void dgvKhoa_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvKhoa.Columns[e.ColumnIndex].Name;
            if ((colName == "NamThanhLap" || colName == "TongSoGiangVien") && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }
    }
}
