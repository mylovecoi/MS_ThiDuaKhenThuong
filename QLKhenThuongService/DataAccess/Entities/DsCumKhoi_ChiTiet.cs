namespace QLKhenThuongService.DataAccess.Entities
{
    public class DsCumKhoi_ChiTiet:BaseEntity
    {
        public Guid? CumKhoiId { get; set; }
        public Guid? DonViId { get; set; }
        public string? PhanLoai { get; set; }
        public string? GhiChu { get; set; }
    }
}
