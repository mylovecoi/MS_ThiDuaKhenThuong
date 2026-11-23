namespace QLKhenThuongService.Dtos.KhenThuong
{
    public class DsHoSoKhenThuong_XuLyDto
    {
        public Guid? id { get; set; }
        public Guid HoSoKtId { get; set; }
        public required string TrangThai_Xl { get; set; }
        public Guid? TenDangNhap_Xl { get; set; }
        public Guid? TenDangNhap_Tn { get; set; }
        public string? NoiDung_Xl { get; set; }
        public DateTime NgayThang_Xl { get; set; }
        public string? TenDangNhapXl { get; internal set; }
        public string? TenDangNhapTn { get; internal set; }
    }
}
