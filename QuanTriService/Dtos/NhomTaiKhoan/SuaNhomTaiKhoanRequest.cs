namespace QuanTriService.Dtos.NhomTaiKhoan
{
    public class SuaNhomTaiKhoanRequest
    {
        public Guid? Id { get; set; }
        public int? STT { get; set; }
        public string? TenNhomChucNang { get; set; }
        public string? GhiChu { get; set; }
    }
}
