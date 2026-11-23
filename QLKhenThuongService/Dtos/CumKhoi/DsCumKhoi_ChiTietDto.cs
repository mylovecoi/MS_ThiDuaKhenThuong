namespace QLKhenThuongService.Dtos.CumKhoi
{
    public class DsCumKhoi_ChiTietDto
    {
        public Guid Id { get; set; }
        public Guid CumKhoiId { get; set; }
        public Guid DonViId { get; set; }
        public string? PhanLoai { get; set; }
        public string? GhiChu { get; set; }
    }
}
