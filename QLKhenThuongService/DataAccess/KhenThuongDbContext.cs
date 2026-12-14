using Microsoft.EntityFrameworkCore;
using QLKhenThuongService.DataAccess.Entities;

namespace QLKhenThuongService.DataAccess
{
    public class KhenThuongDbContext(DbContextOptions<KhenThuongDbContext>options): DbContext(options)
    {
        public DbSet<DsHoSoKhenThuong> DsHoSoKhenThuongs { get; set; }
        public DbSet<DsHoSoKhenThuong_CaNhan> DsHoSoKhenThuong_CaNhans { get; set; }
        public DbSet<DsHoSoKhenThuong_TapThe> DsHoSoKhenThuong_TapThes { get; set; }
        public DbSet<DsHoSoKhenThuong_TaiLieu> DsHoSoKhenThuong_TaiLieus { get; set; }
        public DbSet<DsHoSoKhenThuong_XyLy> DsHoSoKhenThuong_XyLies { get; set; }
        public DbSet<DsCumKhoi> DsCumKhois { get; set; }
        public DbSet<DsCumKhoi_ChiTiet> DsCumKhoi_ChiTiets { get; set; }
        public DbSet<QdPhanCumKhoi> QdPhanCumKhois { get; set; }
        public DbSet<DsPhongTraoThiDuaCumKhoi> DsPhongTraoThiDuaCumKhois { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình Cascade Delete cho bảng Cá nhân
            modelBuilder.Entity<DsHoSoKhenThuong_CaNhan>()
                .HasOne<DsHoSoKhenThuong>() // Hoặc trỏ trực tiếp đến Navigation property nếu entity của bạn có
                .WithMany()
                .HasForeignKey(x => x.HoSoKtId) // Tên cột khóa ngoại trong bảng cá nhân
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình Cascade Delete cho bảng Tập thể
            modelBuilder.Entity<DsHoSoKhenThuong_TapThe>()
                .HasOne<DsHoSoKhenThuong>()
                .WithMany()
                .HasForeignKey(x => x.HoSoKtId) // Tên cột khóa ngoại trong bảng tập thể
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình Cascade Delete cho bảng Tài liệu (nếu có quan hệ với hồ sơ)
            modelBuilder.Entity<DsHoSoKhenThuong_TaiLieu>()
                .HasOne<DsHoSoKhenThuong>()
                .WithMany()
                .HasForeignKey(x => x.HoSoKtId) // Tên cột khóa ngoại trong bảng tài liệu
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình Cascade Delete cho bảng dscumkhoi_chitiet
            modelBuilder.Entity<DsCumKhoi_ChiTiet>()
                .HasOne<DsCumKhoi>() // Hoặc trỏ trực tiếp đến Navigation property nếu entity của bạn có
                .WithMany()
                .HasForeignKey(x => x.CumKhoiId) // Tên cột khóa ngoại trong bảng dscumkhoi
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
