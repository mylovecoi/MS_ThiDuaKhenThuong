using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.DonVi;
using QuanTriService.Dtos.Permission;

namespace QuanTriService.Services.Permissions
{
    public class PermissionService(QuanTriDbContext context, IMapper mapper):IPermissionService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;

        public async Task<(IReadOnlyList<PermissionDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.Permissions.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x =>x.TenChucNang != null && x.TenChucNang.Contains(search));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var parentNames = await _context.Permissions.AsNoTracking().Select(x => new { x.Id, x.TenChucNang }).ToDictionaryAsync(x => x.Id, x => x.TenChucNang, cancellationToken);
            var items = await baseQuery.OrderBy(x => x.STTSapXep)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new PermissionDto
                {
                    Id = x.Id,
                    TenChucNang = x.TenChucNang,
                    MaChucNangGoc = x.MaChucNangGoc,
                    ChucNang = x.ChucNang,
                    CapDo = x.CapDo,
                    STTSapXep = x.STTSapXep,
                    HienThi = x.HienThi,
                    SuDung = x.SuDung,
                    TrangThai = x.TrangThai
                }).ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<PermissionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.Permissions.AsNoTracking().Select(x => new { x.Id, x.TenChucNang }).ToDictionaryAsync(x => x.Id, x => x.TenChucNang, cancellationToken);
            var item = await _context.Permissions.AsNoTracking().Where(x => x.Id == id).Select(x => new PermissionDto
            {
                Id = x.Id,
                TenChucNang = x.TenChucNang,
                MaChucNangGoc = x.MaChucNangGoc,
                ChucNang = x.ChucNang,
                CapDo = x.CapDo,
                STTSapXep = x.STTSapXep,
                HienThi = x.HienThi,
                SuDung = x.SuDung,
                TrangThai = x.TrangThai
            }).FirstOrDefaultAsync(cancellationToken);

            return item;
        }
        public async Task<IReadOnlyList<PermissionDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.Permissions.AsNoTracking().Select(x => new { x.Id, x.TenChucNang }).ToDictionaryAsync(x => x.Id, x => x.TenChucNang, cancellationToken);
            var items = await _context.Permissions.AsNoTracking().OrderBy(x => x.STTSapXep)
                .Select(x => new PermissionDto
                {
                    Id = x.Id,
                    TenChucNang = x.TenChucNang,
                    MaChucNangGoc = x.MaChucNangGoc,
                    ChucNang = x.ChucNang,
                    CapDo = x.CapDo,
                    STTSapXep = x.STTSapXep,
                    HienThi = x.HienThi,
                    SuDung = x.SuDung,
                    TrangThai = x.TrangThai
                }).ToListAsync(cancellationToken);

            return items;
        }

        public async Task<(bool IsSuccess, string Message, PermissionDto? Data)> CreateAsync(ThemPermissionRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenChucNang))
            {
                return (false, "Tên chức năng không được để trống.", null);
            }
            var entity = _mapper.Map<Permission>(request);
            _context.Permissions.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<PermissionDto>(entity);

            return (true, "Thêm mới đơn vị thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message, PermissionDto? Data)> UpdateAsync(SuaPermissionRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenChucNang))
            {
                return (false, "Tên chức năng không được để trống.", null);
            }
            var entity = await _context.Permissions
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return (false, "Không tìm thấy chức năng.", null);
            }

            _mapper.Map(request, entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<PermissionDto>(entity);

            return (true, "Cập nhật đơn vị thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.Permissions
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy chức năng");

                await _context.Permissions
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
    }
}
