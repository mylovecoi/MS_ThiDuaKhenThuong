namespace QuanTriService.DataAccess.Entities
{
    public class Permission : BaseEntity
    {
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

        public virtual Permission? PermissionGoc { get; set; }
        public virtual ICollection<Permission>? PermissionCons { get; set; }

    }
}
