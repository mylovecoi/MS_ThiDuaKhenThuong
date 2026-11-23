namespace QuanTriService.DataAccess.Entities.DanhMuc
{
    public class DmNhomPhanLoai:BaseEntity
    {
        public int STT { get; set; } = 1;
        public string? TenNhomPhanLoai { get; set; }
        public string? GhiChu { get; set; }
    }
}
