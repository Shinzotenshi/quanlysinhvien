using Microsoft.EntityFrameworkCore;
using quanlysinhvien.Models;

namespace quanlysinhvien.data
{
    public class UngDungDbContext : DbContext
    {
        public UngDungDbContext(DbContextOptions<UngDungDbContext> options)
            : base(options)
        {
        }

        public DbSet<SinhVien> SinhViens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SinhVien>(entity =>
            {
                entity.HasKey(e => e.MaSinhVien);
                entity.Property(e => e.MaSinhVien).HasMaxLength(20).IsRequired();
                entity.Property(e => e.HoTen).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
                entity.Property(e => e.SoDienThoai).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Lop).HasMaxLength(50).IsRequired();
                entity.Property(e => e.NgaySinh).HasColumnType("date");
                entity.ToTable("SinhVien");
            });
        }
    }
}