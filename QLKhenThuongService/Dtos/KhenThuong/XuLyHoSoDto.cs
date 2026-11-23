namespace QLKhenThuongService.Dtos.KhenThuong
{
    public class XuLyHoSoDto
    {
        public Guid Id { get; set; }
        public Guid TaiKhoanTnId { get; set; }
        public Guid TaiKhoanXlId { get; set; }
        public required string TrangThaiXl { get; set; }
        public string? NoiDung { get; set; }
    }
}
