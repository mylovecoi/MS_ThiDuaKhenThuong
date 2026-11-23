namespace QLKhenThuongService.DataAccess.Entities
{
    public class DsHoSoKhenThuong_TaiLieu:BaseEntity
    {
        public Guid? HoSoKtId { get; set; }
        public string? PhanLoai { get; set; }
        public Guid? DonViId { get; set; }
        public string? TenTaiLieu { get; set; }
        public string? FilePath { get; set; }
        public string? NoiDung { get; set; }
        public string? Base64 { get; set; }
    }
}
