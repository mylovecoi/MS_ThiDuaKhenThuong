using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.TaiKhoan;
using QuanTriService.Services.DonVi.Interfaces;
using QuanTriService.Services.TaiKhoan.Interfaces;
using System.Security.Claims;

namespace QuanTriService.Services.TaiKhoan
{
    public class TaiKhoanService(
        QuanTriDbContext context,
        IMapper mapper,
        IDonViService donViService,
        IHttpContextAccessor httpContextAccessor):ITaiKhoanService
    {
        private readonly QuanTriDbContext _context = context;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        public IMapper _mapper = mapper;
        private readonly IDonViService _donViService = donViService;

        public async Task<(IReadOnlyList<TaiKhoanDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)

        {
            var baseQuery = _context.DanhSachTaiKhoans.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => x.TenTaiKhoan.Contains(search) || (x.TenDangNhap != null && x.TenDangNhap.Contains(search)) || (x.PhanLoai != null && x.PhanLoai.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var parentNames = await _context.DanhSachTaiKhoans.AsNoTracking().Select(x => new { x.Id, x.TenTaiKhoan }).ToDictionaryAsync(x => x.Id, x => x.TenTaiKhoan, cancellationToken);
            var items = await baseQuery
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new TaiKhoanDto
                {
                    Id = x.Id,
                    TenTaiKhoan = x.TenTaiKhoan,
                    TenDangNhap = x.TenDangNhap,
                    MatKhau = x.MatKhau,
                    MaDonVi = x.MaDonVi,
                    SoDienThoai = x.SoDienThoai,
                    Email = x.Email,
                    TrangThai = x.TrangThai,
                    PhanLoai = x.PhanLoai
                }).ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<TaiKhoanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var item = await _context.DanhSachTaiKhoans.AsNoTracking().Where(x => x.Id == id).Select(x => new TaiKhoanDto
            {
                Id = x.Id,
                TenTaiKhoan = x.TenTaiKhoan,
                TenDangNhap = x.TenDangNhap,
                MatKhau = x.MatKhau,
                MaDonVi = x.MaDonVi,
                SoDienThoai = x.SoDienThoai,
                Email = x.Email,
                TrangThai = x.TrangThai,
                PhanLoai = x.PhanLoai
            }).FirstOrDefaultAsync(cancellationToken);

            return item;
        }
        public async Task<IReadOnlyList<TaiKhoanDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.DanhSachTaiKhoans.AsNoTracking()
                .Select(x => new TaiKhoanDto
                {
                    Id = x.Id,
                    TenTaiKhoan = x.TenTaiKhoan,
                    TenDangNhap = x.TenDangNhap,
                    MatKhau = x.MatKhau,
                    MaDonVi = x.MaDonVi,
                    SoDienThoai = x.SoDienThoai,
                    Email = x.Email,
                    TrangThai = x.TrangThai,
                    PhanLoai = x.PhanLoai
                }).ToListAsync(cancellationToken);


            return items;
        }

        public async Task<(bool IsSuccess, string Message, TaiKhoanDto? Data)> CreateAsync(ThemTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenDangNhap))
            {
                return (false, "Tên tài khoản không được để trống.", null);
            }
            var entity = _mapper.Map<DanhSachTaiKhoan>(request);
            entity.MatKhau = BCrypt.Net.BCrypt.HashPassword(request.MatKhau);
            _context.DanhSachTaiKhoans.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<TaiKhoanDto>(entity);

            return (true, "Thêm mới tài khoản thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message, TaiKhoanDto? Data)> UpdateAsync(SuaTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenDangNhap))
            {
                return (false, "Tên tài khoản không được để trống.", null);
            }
            var entity = await _context.DanhSachTaiKhoans
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return (false, "Không tìm thấy tài khoản.", null);
            }
            if (!string.IsNullOrWhiteSpace(request.MatKhau))
            {
                entity.MatKhau = BCrypt.Net.BCrypt.HashPassword(request.MatKhau);
            }
            _mapper.Map(request, entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<TaiKhoanDto>(entity);

            return (true, "Cập nhật tài khoản thành công!", dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.DanhSachTaiKhoans
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy tài khoản");
                await _context.DanhSachTaiKhoans
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return (true, "Xóa thành công");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(bool IsSuccess, string Message)> IsTiepNhan( Guid MaDonVi, CancellationToken cancellationToken = default)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.User?.Identity?.IsAuthenticated != true)
            {
                return (false, "Người dùng chưa đăng nhập hoặc token không hợp lệ.");
            }
            var currentUserIdStr = httpContext.User.FindFirstValue("UserId")
                          ?? httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserIdStr) || !Guid.TryParse(currentUserIdStr, out Guid currentUserId))
            {
                return (false, "Không tìm thấy thông tin định danh tài khoản trong token.");
            }
            //Đây muốn kiểm tra xem cái nào là tài khoản tiếp nhận không
            var donVi = await _donViService.GetByIdAsync(MaDonVi, cancellationToken);
            if (donVi == null)
            {
                return (false, "Không tìm thấy đơn vị.");
            }
            Guid? taiKhoanTiepNhan = donVi.TaiKhoanTiepNhan;
            if (taiKhoanTiepNhan.HasValue && taiKhoanTiepNhan.Value == currentUserId)
            {
                return (true, "Tài khoản hiện tại chính là tài khoản tiếp nhận.");
            }
            else
            {
                return (false, "Tài khoản hiện tại không có quyền tiếp nhận của đơn vị này.");
            }
        }
    }
}
