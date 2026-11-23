namespace QuanTriService.Dtos.DanhMuc
{
    public class NhomPhanLoaiDto
    {
        public Guid? Id { get; set; }
        public int STT { get; set; } = 1;
        public string? TenNhomPhanLoai { get; set; }
        public string? GhiChu { get; set; }
    }
}
