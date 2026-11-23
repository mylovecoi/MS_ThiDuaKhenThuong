using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess.Entities;
using QuanTriService.DataAccess;
using QuanTriService.Dtos.DiaBan;
using QuanTriService.Services.DonVi.Interfaces;
using QuanTriService.Dtos.DonVi;
using System.Security.Claims;

namespace QuanTriService.Services.DonVi
{
    public class DonViService(QuanTriDbContext context, IMapper mapper,IHttpContextAccessor httpContextAccessor): IDonViService
    {
        private readonly QuanTriDbContext _context = context;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        public IMapper _mapper = mapper;

        public async Task<(IReadOnlyList<DonViDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.DanhSachDonVis.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => x.TenDonVi.Contains(search) || (x.DiaChi != null && x.DiaChi.Contains(search)) || (x.PhanLoai != null && x.PhanLoai.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var items = await baseQuery.OrderBy(x => x.CapDonVi).ThenBy(x => x.TenDonVi)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new DonViDto
                {
                    Id = x.Id,
                    TenDonVi = x.TenDonVi,
                    MaDiaBan = x.MaDiaBan,
                    CapDonVi = x.CapDonVi,
                    MaDonViQL = x.MaDonViQL,
                    DiaChi = x.DiaChi,
                    SoDienThoai = x.SoDienThoai,
                    CdLanhDao = x.CdLanhDao,
                    LanhDao = x.LanhDao,
                    PhanLoai = x.PhanLoai
                }).ToListAsync(cancellationToken);

            foreach (var item in items)
            {
                item.TenDonViQL = parentNames.GetValueOrDefault(item.MaDonViQL ?? Guid.Empty);
            }

            return (items, totalCount);
        }

        public async Task<DonViDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var item = await _context.DanhSachDonVis.AsNoTracking().Where(x => x.Id == id).Select(x => new DonViDto
            {
                Id = x.Id,
                TenDonVi = x.TenDonVi,
                CapDonVi = x.CapDonVi,
                MaDonViQL = x.MaDonViQL,
                DiaChi = x.DiaChi,
                SoDienThoai = x.SoDienThoai,
                CdLanhDao = x.CdLanhDao,
                LanhDao = x.LanhDao,
                PhanLoai = x.PhanLoai,
                TaiKhoanTiepNhan = x.TaiKhoanTiepNhan
            }).FirstOrDefaultAsync(cancellationToken);

            if (item != null) item.TenDonViQL = parentNames.GetValueOrDefault(item.MaDonViQL ?? Guid.Empty);
            return item;
        }
        public async Task<IReadOnlyList<DonViDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var items = await _context.DanhSachDonVis.AsNoTracking().OrderBy(x => x.CapDonVi).ThenBy(x => x.TenDonVi)
                .Select(x => new DonViDto
                {
                    Id = x.Id,
                    TenDonVi = x.TenDonVi,
                    CapDonVi = x.CapDonVi,
                    MaDonViQL = x.MaDonViQL,
                    DiaChi = x.DiaChi,
                    SoDienThoai = x.SoDienThoai,
                    CdLanhDao = x.CdLanhDao,
                    LanhDao = x.LanhDao,
                    PhanLoai = x.PhanLoai
                }).ToListAsync(cancellationToken);

            foreach (var item in items)
            {
                item.TenDonViQL = parentNames.GetValueOrDefault(item.MaDonViQL ?? Guid.Empty);
            }

            return items;
        }

        public async Task<(bool IsSuccess, string Message, DonViDto? Data)> CreateAsync(ThemDonViRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenDonVi))
            {
                return (false, "Tên đơn vị không được để trống.", null);
            }
            var entity = _mapper.Map<DanhSachDonVi>(request);
            _context.DanhSachDonVis.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DonViDto>(entity);

            return (true, "Thêm mới đơn vị thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message, DonViDto? Data)> UpdateAsync(SuaDonViRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenDonVi))
            {
                return (false, "Tên đơn vị không được để trống.", null);
            }
            var entity = await _context.DanhSachDonVis
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return (false, "Không tìm thấy đơn vị.", null);
            }

            _mapper.Map(request, entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DonViDto>(entity);

            return (true, "Cập nhật đơn vị thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.DanhSachDonVis
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy đơn vị");
                await _context.DanhSachTaiKhoans
                    .Where(x => x.MaDonVi == id)
                    .ExecuteDeleteAsync(cancellationToken);
                await _context.DanhSachDonVis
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
        public async Task<IReadOnlyList<DonViDto>> GetDonViAsync(
            string? chucNang = null,
            CancellationToken cancellationToken = default)
        {
            // 1. Lấy thông tin tài khoản hiện tại
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");

            bool.TryParse(user.FindFirstValue("IsSSA"), out bool isSSA);
            bool.TryParse(user.FindFirstValue("IsSoNoiVu"), out bool isSoNoiVu);
            //bool isSSA = true;
            //bool isSoNoiVu = true;
            // 2. Khởi tạo truy vấn đơn vị
            var query = _context.DanhSachDonVis
                .AsNoTracking()
                .AsQueryable();

            if (isSSA || isSoNoiVu)
            {
                // SSA và ADMIN: Lấy tất cả đơn vị hợp lệ
                query = query.Where(x =>
                    x.TrangThai == null || x.TrangThai != "TD");
            }
            else
            {
                // Tài khoản thường: Chỉ lấy đơn vị của tài khoản đăng nhập
                var maDonViStr = user.FindFirstValue("MaDonVi");

                if (!Guid.TryParse(maDonViStr, out var maDonVi))
                    return Array.Empty<DonViDto>();

                query = query.Where(x => x.Id == maDonVi);
            }

            // 3. Nếu có mã chức năng thì lọc đơn vị theo phân quyền
            if (!string.IsNullOrWhiteSpace(chucNang))
            {
                var donViDuocPhanQuyen =
                    from tk in _context.DanhSachTaiKhoans.AsNoTracking()
                    join pq in _context.NhomTaiKhoan_PhanQuyens.AsNoTracking()
                        on tk.MaNhomChucNang equals pq.NhomTaiKhoanID
                    join p in _context.Permissions.AsNoTracking()
                        on pq.PermissionID equals p.Id
                    where p.ChucNang == chucNang
                          && p.SuDung
                    select tk.MaDonVi;

                query = query.Where(dv =>
                    donViDuocPhanQuyen.Contains(dv.Id));
            }

            // 4. Lấy danh sách đơn vị
            var result = await query
                .Select(x => new DonViDto
                {
                    Id = x.Id,
                    TenDonVi=x.TenDonVi
                })
                .ToListAsync(cancellationToken);

            // 5. Không có đơn vị được phân quyền
            if (result.Count == 0)
            {
                throw new UnauthorizedAccessException(
                    "Chưa có đơn vị nào được phân quyền chức năng này trong hệ thống.");
            }

            return result;
        }
    }
}

