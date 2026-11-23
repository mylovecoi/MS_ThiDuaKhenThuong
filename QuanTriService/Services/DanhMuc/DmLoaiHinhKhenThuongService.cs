using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities.DanhMuc;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;

namespace QuanTriService.Services.DanhMuc
{
    public class DmLoaiHinhKhenThuongService(QuanTriDbContext context, IMapper mapper):IDmLoaiHinhKhenThuongService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;
        public async Task<(IReadOnlyList<LoaiHinhKhenThuongDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.DmLoaiHinhKhenThuongs.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.TenLoaiHinhKT != null && x.TenLoaiHinhKT.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new LoaiHinhKhenThuongDto
                {
                    Id = x.Id,
                    TenLoaiHinhKT = x.TenLoaiHinhKT,
                    GhiChu = x.GhiChu,
                    STT = x.STT
                }).ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<LoaiHinhKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var item = await _context.DmLoaiHinhKhenThuongs.AsNoTracking().Where(x => x.Id == id).Select(x => new LoaiHinhKhenThuongDto
            {
                Id = x.Id,
                TenLoaiHinhKT = x.TenLoaiHinhKT,
                GhiChu = x.GhiChu,
                STT = x.STT
            }).FirstOrDefaultAsync(cancellationToken);

            return item;
        }
        public async Task<IReadOnlyList<LoaiHinhKhenThuongDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.DmLoaiHinhKhenThuongs.AsNoTracking().OrderBy(x => x.NgayTao)
                .Select(x => new LoaiHinhKhenThuongDto
                {
                    Id = x.Id,
                    TenLoaiHinhKT = x.TenLoaiHinhKT,
                    GhiChu = x.GhiChu,
                    STT = x.STT
                }).ToListAsync(cancellationToken);

            return items;
        }

        public async Task<(bool IsSuccess, string Message, LoaiHinhKhenThuongDto? Data)> SaveAsync(LoaiHinhKhenThuongDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenLoaiHinhKT))
            {
                return (false, "Tên loại hình khen thưởng không được để trống.", null);
            }

            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DmLoaiHinhKhenThuong entity;

            if (isUpdate)
            {
                entity = (await _context.DmLoaiHinhKhenThuongs
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken))!;

                if (entity == null)
                {
                    return (false, "Không tìm thấy danh mục cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
            }
            else
            {
                entity = _mapper.Map<DmLoaiHinhKhenThuong>(request);
                _context.DmLoaiHinhKhenThuongs.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<LoaiHinhKhenThuongDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.DmLoaiHinhKhenThuongs
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy đề tài sáng kiến");
                await _context.DmLoaiHinhKhenThuongs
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
