using QuanTriService.Dtos.DonVi;

namespace QuanTriService.Dtos.DanhMuc
{
    public class DeTaiSangKienDto
    {
        public Guid? Id { get; set; }
        public Guid? MaDonVi { get; set; }
        public string? TenDeTaiSangKien { get; set; }
        public string? GhiChu { get; set; }
        public string? TenDoiTuong { get; set; }
        public string? NoiDung { get; set; }
        public string? TenDonVi { get; set; }
    }
}
