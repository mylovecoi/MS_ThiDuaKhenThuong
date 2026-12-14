namespace QLKhenThuongService.DataAccess.Entities
{
    public class DsPhongTraoThiDuaCumKhoi_TaiLieu:BaseEntity
    {
        public Guid? PhongTraoId { get; set; }
        public Guid? MaDonVi { get; set; }
        public string? NoiDung { get; set; }
        public string? TenTaiLieu { get; set; }
        public string? FilePath { get; set; }
        public string? PhanLoai { get; set; }
        public string? GiaiDoan { get; set; } //GD1: Phát động phong trào, DG2: Triển khai, GD3: Sơ kết, GD4: Tổng kết
        public string? SoKyHieu { get; set; }
        public DateOnly? NgayBanHanh { get; set; }
    }
}
