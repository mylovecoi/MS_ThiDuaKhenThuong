namespace QLKhenThuongService.DataAccess.Entities
{
    public class DsHoSoKhenThuong_XyLy:BaseEntity
    {
        public Guid HoSoKtId { get; set; }
        public required string TrangThai_Xl { get; set; }
        public  Guid? TenDangNhap_Xl { get; set; }
        public  Guid? TenDangNhap_Tn { get; set; }
        public string? NoiDung_Xl { get; set; }
        public DateTime NgayThang_Xl { get; set; }
    }
}
