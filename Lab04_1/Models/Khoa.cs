namespace Lab04_1.Models
{
    public class Khoa
    {
        // Constructor không tham số: cần cho cú pháp new Khoa { TenKhoa = ... }
        public Khoa()
        {
        }

        public Khoa(int id, string tenKhoa)
        {
            Id = id;
            TenKhoa = tenKhoa;
        }

        public int Id { get; set; }
        public string TenKhoa { get; set; } = "";

        // Để ComboBox / DataGridView hiển thị tên khoa thay vì tên class
        public override string ToString()
        {
            return TenKhoa;
        }
    }
}
