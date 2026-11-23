namespace QuanTriService.Dtos.Permission
{
    public class SuaPermissionRequest
    {
        public Guid? Id { get; set; }
        public string? ChucNang { get; set; }
        public string? TenChucNang { get; set; }
        public bool HienThi { get; set; } = true;
        public bool SuDung { get; set; } = true;
        public required int CapDo { get; set; }
        public Guid? MaChucNangGoc { get; set; }
        public int? STTSapXep { get; set; }
        public Guid? MaHinhThucKT { get; set; }
        public Guid? MaLoaiHinhKT { get; set; }
        public string? TrangThai { get; set; }
    }
}
