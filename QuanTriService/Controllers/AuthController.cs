using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuanTriService.Common;
using QuanTriService.DataAccess;
using QuanTriService.Dtos.Auth;
using QuanTriService.Security;

namespace QuanTriService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(QuanTriDbContext context, JWTService jWTService) : ControllerBase
    {
        private readonly QuanTriDbContext _context = context;
        private readonly JWTService _jwtService = jWTService;
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginApiResponse>>> Login(
                        [FromBody] LoginApiRequest request,CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TenTaiKhoan) || string.IsNullOrWhiteSpace(request.MatKhau))
                {
                    return BadRequest(new ApiResponse<LoginApiResponse>
                    {
                        IsSuccess = false,
                        Message = "Tên đăng nhập và mật khẩu không được để trống."
                    });
                }

                var systemInfo = await _context.HeThongChungs
                .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);
                var loginLimit = systemInfo?.SoLanDN ?? 5;

                var user = await _context.DanhSachTaiKhoans
                    .FirstOrDefaultAsync(x => x.TenTaiKhoan == request.TenTaiKhoan || x.Email == request.TenTaiKhoan, cancellationToken);

                if (user == null)
                {
                    return BadRequest(new ApiResponse<LoginApiResponse>
                    {
                        IsSuccess = false,
                        Message = "Tài khoản hoặc mật khẩu không đúng."
                    });
                }
                if (user.TrangThai == 0)
                {
                    return BadRequest(new ApiResponse<LoginApiResponse>
                    {
                        IsSuccess = false,
                        Message = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên."
                    });
                }


                if (!global::BCrypt.Net.BCrypt.Verify(request.MatKhau, user.MatKhau))
                {
                    user.SoLanDn++;
                    if (user.SoLanDn >= loginLimit)
                    {
                        user.TrangThai = 0;
                    }

                    await _context.SaveChangesAsync(cancellationToken);

                    return BadRequest(new ApiResponse<LoginApiResponse>
                    {
                        IsSuccess = false,
                        Message = user.TrangThai == 0
                            ? "Tài khoản của bạn đã bị khóa do đăng nhập sai quá số lần cho phép."
                            : "Tài khoản hoặc mật khẩu không đúng."
                    });
                }

                var wasFirstLogin = user.FirstLogin;
                user.SoLanDn = 0;
                user.FirstLogin = false;
                await _context.SaveChangesAsync(cancellationToken);


                var accessToken = _jwtService.GenerateToken(user);

                return Ok(new ApiResponse<LoginApiResponse>
                {
                    IsSuccess = true,
                    Message = "Đăng nhập thành công.",
                    Data = new LoginApiResponse
                    {
                        AccessToken = accessToken,
                        UserId = user.Id,
                        TenTaiKhoan = user.TenTaiKhoan,
                        TenDangNhap = user.TenDangNhap,
                        MaDonVi = user.MaDonVi,
                        MaNhomChucNang = user.MaNhomChucNang,
                        IsSSA = string.Equals(user.Sadmin, "SSA", StringComparison.OrdinalIgnoreCase),
                        FirstLogin = wasFirstLogin,
                        MustChangePassword = string.Equals(request.MatKhau, "Life@2012!", StringComparison.Ordinal)
                    }
                });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return StatusCode(StatusCodes.Status408RequestTimeout, new ApiResponse<LoginApiResponse>
                {
                    IsSuccess = false,
                    Message = "Yêu cầu đăng nhập đã bị hủy trong quá trình xử lý."
                });
            }
        }
    }
}
