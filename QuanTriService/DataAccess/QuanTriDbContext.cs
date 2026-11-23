using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess.Entities;
using QuanTriService.DataAccess.Entities.DanhMuc;


namespace QuanTriService.DataAccess
{
    public class QuanTriDbContext(DbContextOptions<QuanTriDbContext> options): DbContext(options)
    {
        public DbSet<DanhSachDiaBan> DanhSachDiaBans { get; set; }
        public DbSet<DanhSachDonVi> DanhSachDonVis { get; set; }
        public DbSet<DanhSachTaiKhoan> DanhSachTaiKhoans { get; set; }
        public DbSet<NhomTaiKhoan> NhomTaiKhoans { get; set; }
        public DbSet<HeThongChung> HeThongChungs { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<NhomTaiKhoan_PhanQuyen> NhomTaiKhoan_PhanQuyens { get; set; }
        public DbSet<DmDeTaiSangKien> DmDeTaiSangKiens { get; set; }
        public DbSet<DmHinhThucKhenThuong> DmHinhThucKhenThuongs { get; set; }
        public DbSet<DmHinhThucThiDua> DmHinhThucThiDuas { get; set; }
        public DbSet<DmLoaiHinhKhenThuong> DmLoaiHinhKhenThuongs { get; set; }
        public DbSet<DmNguonThuChiQuy> DmNguonThuChiQuies { get; set; }
        public DbSet<DmNhomPhanLoai> DmNhomPhanLoais { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasOne(d => d.PermissionGoc)
                      .WithMany(p => p.PermissionCons)
                      .HasForeignKey(d => d.MaChucNangGoc)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<NhomTaiKhoan_PhanQuyen>(entity =>
            {
                // Mối quan hệ với NhomTaiKhoan
                entity.HasOne(d => d.NhomTaiKhoan)
                      .WithMany()
                      .HasForeignKey(d => d.NhomTaiKhoanID)
                      .OnDelete(DeleteBehavior.Cascade); // Xóa nhóm thì tự xóa dòng phân quyền tương ứng

                // Mối quan hệ với Permission
                entity.HasOne(d => d.Permission)
                      .WithMany()
                      .HasForeignKey(d => d.PermissionID)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
