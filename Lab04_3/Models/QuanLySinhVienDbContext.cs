using Microsoft.EntityFrameworkCore;

namespace Lab04_3.Models
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<SinhVien> SinhViens { get; set; } = null!;
        public DbSet<Khoa> Khoas { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // LocalDB đi kèm Visual Studio
            // Database tự động được tạo/cập nhật khi chạy Update-Database
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=QuanLySinhVienDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
