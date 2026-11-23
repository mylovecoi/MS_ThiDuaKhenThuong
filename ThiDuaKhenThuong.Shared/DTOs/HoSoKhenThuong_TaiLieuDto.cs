

using Microsoft.AspNetCore.Http;

namespace ThiDuaKhenThuong.Shared.DTOs
{
    public class HoSoKhenThuong_TaiLieuDto
    {
        public Guid? Id { get; set; }
        public Guid? HoSoKtId { get; set; }
        public string? PhanLoai { get; set; }
        public Guid? DonViId { get; set; }
        public string? TenTaiLieu { get; set; }
        public string? NoiDung { get; set; }
        public string? Base64 { get; set; }
        public string? TenDonVi { get; set; }
        public IFormFile? File { get; set; }
    }
}
