using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities.DanhMuc;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;

namespace QuanTriService.Services.DanhMuc
{
    public class DmHinhThucThiDuaService(QuanTriDbContext context, IMapper mapper):IDmHinhThucThiDuaService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;
        public async Task<(IReadOnlyList<HinhThucThiDuaDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.DmHinhThucThiDuas.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.TenHinhThucThiDua != null && x.TenHinhThucThiDua.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new HinhThucThiDuaDto
                {
                    Id = x.Id,
                    TenHinhThucThiDua = x.TenHinhThucThiDua,
                    GhiChu = x.GhiChu,
                    STT = x.STT
                }).ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<HinhThucThiDuaDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var item = await _context.DmHinhThucThiDuas.AsNoTracking().Where(x => x.Id == id).Select(x => new HinhThucThiDuaDto
            {
                Id = x.Id,
                TenHinhThucThiDua = x.TenHinhThucThiDua,
                GhiChu = x.GhiChu,
                STT = x.STT
            }).FirstOrDefaultAsync(cancellationToken);

            return item;
        }
        public async Task<IReadOnlyList<HinhThucThiDuaDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.DmHinhThucThiDuas.AsNoTracking().OrderBy(x => x.NgayTao)
                .Select(x => new HinhThucThiDuaDto
                {
                    Id = x.Id,
                    TenHinhThucThiDua = x.TenHinhThucThiDua,
                    GhiChu = x.GhiChu,
                    STT = x.STT
                }).ToListAsync(cancellationToken);

            return items;
        }

        public async Task<(bool IsSuccess, string Message, HinhThucThiDuaDto? Data)> SaveAsync(HinhThucThiDuaDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenHinhThucThiDua))
            {
                return (false, "Tên hình thức thi đua không được để trống.", null);
            }

            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DmHinhThucThiDua entity;

            if (isUpdate)
            {
                entity = (await _context.DmHinhThucThiDuas
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken))!;

                if (entity == null)
                {
                    return (false, "Không tìm thấy danh mục cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
            }
            else
            {
                entity = _mapper.Map<DmHinhThucThiDua>(request);
                _context.DmHinhThucThiDuas.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<HinhThucThiDuaDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.DmHinhThucThiDuas
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy đề tài sáng kiến");
                await _context.DmHinhThucThiDuas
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
