namespace QLKhenThuongService.Dtos.CumKhoi
{
    public class DsCumKhoiDto
    {
        public Guid Id { get; set; }
        public required string TenCumKhoi { get; set; }
        public DateTime? NgayThanhLap { get; set; }
        public string? CapDo { get; set; }
        public Guid? DonViQlId { get; set; }
        public Guid? DonViXdId { get; set; }
        public Guid? DonViKtId { get; set; }
        public Guid? MaQdPhanCumKhoi { get; set; }
    }
}
