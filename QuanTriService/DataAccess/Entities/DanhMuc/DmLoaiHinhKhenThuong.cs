namespace QuanTriService.DataAccess.Entities.DanhMuc
{
    public class DmLoaiHinhKhenThuong:BaseEntity
    {
        public int STT { get; set; } = 1;
        public string? TenLoaiHinhKT { get; set; }
        public string? GhiChu { get; set; }
    }
}
