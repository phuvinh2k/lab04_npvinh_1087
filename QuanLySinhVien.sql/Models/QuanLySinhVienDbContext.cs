using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.sql.Models
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<SinhVien> SinhViens { get; set; } = null!;
        public DbSet<Khoa> Khoas { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;Database=Lab04_QuanLySV;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SinhVien>()
                .HasIndex(sv => sv.MaSV)
                .IsUnique();

            modelBuilder.Entity<Khoa>()
                .HasIndex(k => k.TenKhoa)
                .IsUnique();

            modelBuilder.Entity<SinhVien>()
                .HasOne(sv => sv.Khoa)
                .WithMany(k => k.SinhViens)
                .HasForeignKey(sv => sv.KhoaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}