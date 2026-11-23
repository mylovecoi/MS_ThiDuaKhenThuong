namespace QuanTriService.Dtos.DanhMuc
{
    public class LoaiHinhKhenThuongDto
    {
        public Guid? Id { get; set; }
        public int STT { get; set; } = 1;
        public string? TenLoaiHinhKT { get; set; }
        public string? GhiChu { get; set; }
    }
}
