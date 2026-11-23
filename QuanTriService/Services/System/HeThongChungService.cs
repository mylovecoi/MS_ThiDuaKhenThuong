using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities;
using QuanTriService.DataAccess.Entities.DanhMuc;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Dtos.System;
using QuanTriService.Services.System.Interfaces;

namespace QuanTriService.Services.System
{
    public class HeThongChungService(QuanTriDbContext context, IMapper mapper):IHeThongChungService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;
        public async Task<(IReadOnlyList<HeThongChungDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.HeThongChungs.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.TenDonVi != null && x.TenDonVi.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<HeThongChungDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<HeThongChungDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var item = await _context.DmNhomPhanLoais.AsNoTracking().Where(x => x.Id == id)
                .ProjectTo<HeThongChungDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return item;
        }
        public async Task<IReadOnlyList<HeThongChungDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.DmNhomPhanLoais.AsNoTracking().OrderBy(x => x.NgayTao)
                            .ProjectTo<HeThongChungDto>(_mapper.ConfigurationProvider)
                            .ToListAsync(cancellationToken);

            return items;
        }

        public async Task<(bool IsSuccess, string Message, HeThongChungDto? Data)> SaveAsync(HeThongChungDto request, CancellationToken cancellationToken = default)
        {

            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            HeThongChung entity;

            if (isUpdate)
            {
                entity = (await _context.HeThongChungs
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken))!;

                if (entity == null)
                {
                    return (false, "Không tìm thấy danh mục cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
            }
            else
            {
                entity = _mapper.Map<HeThongChung>(request);
                _context.HeThongChungs.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<HeThongChungDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.HeThongChungs
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy đề tài sáng kiến");
                await _context.HeThongChungs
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
