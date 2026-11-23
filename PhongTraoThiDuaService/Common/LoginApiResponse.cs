namespace PhongTraoThiDuaService.Common
{
    public class LoginApiResponse
    {
        public Guid UserId { get; set; }
        public string TenTaiKhoan { get; set; } = string.Empty;
        public string? TenDangNhap { get; set; }
        public Guid? MaDonVi { get; set; }
        public Guid? MaNhomChucNang { get; set; }
        public bool IsSSA { get; set; }
        public bool FirstLogin { get; set; }
        public bool MustChangePassword { get; set; }
        public required string AccessToken { get; set; }
    }
}
