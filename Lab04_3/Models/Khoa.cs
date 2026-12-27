using System.ComponentModel;

namespace Lab04_3.Models
{
    public class Khoa
    {
        public Khoa()
        {
        }

        public Khoa(int id, string tenKhoa, int? namThanhLap = null, int? tongSoGiangVien = null)
        {
            Id = id;
            TenKhoa = tenKhoa;
            NamThanhLap = namThanhLap;
            TongSoGiangVien = tongSoGiangVien;
        }

        [DisplayName("Id")]
        public int Id { get; set; }

        [DisplayName("Tên Khoa")]
        public string TenKhoa { get; set; } = "";

        [DisplayName("Năm thành lập")]
        public int? NamThanhLap { get; set; }

        [DisplayName("Tổng số Giảng viên")]
        public int? TongSoGiangVien { get; set; }

        // Để ComboBox / DataGridView hiển thị tên khoa thay vì tên class
        public override string ToString()
        {
            return TenKhoa;
        }
    }
}
