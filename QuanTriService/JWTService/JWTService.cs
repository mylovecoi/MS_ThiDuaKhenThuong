using Microsoft.IdentityModel.Tokens;
using QuanTriService.DataAccess.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace QuanTriService.Security
{
    public class JWTService
    {
        private readonly IConfiguration _configuration;
        public JWTService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateToken(DanhSachTaiKhoan taiKhoan)
        {
            var keyString = _configuration["Appsettings:Key"];
            if (string.IsNullOrEmpty(keyString))
            {
                throw new Exception("JWT Key is missing in appsettings.json");
            }

            var key = Encoding.UTF8.GetBytes(keyString);
            var issuer = _configuration["Appsettings:Issuer"];
            var audience = _configuration["Appsettings:Audience"];

            // Nạp đầy đủ Claims chuẩn với thông tin từ đối tượng taiKhoan
            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(ClaimTypes.NameIdentifier, taiKhoan.Id.ToString()),
        new Claim("UserId", taiKhoan.Id.ToString()),
        new Claim(ClaimTypes.Name, taiKhoan.TenTaiKhoan ?? string.Empty),
        new Claim("DonViId", taiKhoan.MaDonVi?.ToString() ?? string.Empty),
        new Claim("GroupPermissionId", taiKhoan.MaNhomChucNang?.ToString() ?? string.Empty),
        new Claim("IsSSA", string.Equals(taiKhoan.Sadmin, "SSA", StringComparison.OrdinalIgnoreCase).ToString().ToLower()),
        new Claim("IsSoNoiVu", string.Equals(taiKhoan.Sadmin, "SNV", StringComparison.OrdinalIgnoreCase).ToString().ToLower())
    };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

