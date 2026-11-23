namespace QuanTriService.DataAccess.Entities
{
    public class NhomTaiKhoan:BaseEntity
    {
        public int STT { get; set; } = 1;
        public string? TenNhomChucNang { get; set; }
        public string? GhiChu { get; set; }
    }
}
