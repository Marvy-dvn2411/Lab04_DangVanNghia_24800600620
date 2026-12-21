using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab04_1.Models
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<SinhVien> SinhViens { get; set; } = null!;
        public DbSet<Khoa> Khoas { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // LocalDB đi kèm Visual Studio
            // Database tự động được tạo khi chạy Update-Database
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=QuanLySinhVienDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
