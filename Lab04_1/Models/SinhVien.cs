using System.ComponentModel;

namespace Lab04_1.Models
{
    public class SinhVien
    {
        // Constructor không tham số: cần cho cú pháp new SinhVien { ... }
        public SinhVien()
        {
        }

        public SinhVien(int id, string maSV, string hoTen, DateTime ngaySinh, string gioiTinh, double? diemTB, int khoaId)
        {
            Id = id;
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            DiemTB = diemTB;
            KhoaId = khoaId;
        }

        [DisplayName("Id")]
        public int Id { get; set; }

        [DisplayName("Mã SV")]
        public string MaSV { get; set; } = "";

        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = "";

        [DisplayName("Ngày sinh")]
        public DateTime NgaySinh { get; set; }

        [DisplayName("Giới tính")]
        public string GioiTinh { get; set; } = "";

        [DisplayName("Điểm TB")]
        public double? DiemTB { get; set; }

        // ===== Khóa ngoại (Foreign Key) trỏ tới Khoa =====
        [Browsable(false)]   // ẨN hẳn khỏi DataGridView khi AutoGenerateColumns
        public int KhoaId { get; set; }   // cột lưu Id của Khoa

        [DisplayName("Khoa")]
        public Khoa? Khoa { get; set; }   // navigation property
    }
}
