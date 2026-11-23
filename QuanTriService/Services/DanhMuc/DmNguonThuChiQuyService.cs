using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities.DanhMuc;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;

namespace QuanTriService.Services.DanhMuc
{
    public class DmNguonThuChiQuyService(QuanTriDbContext context, IMapper mapper):IDmNguonThuChiQuyService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;
        public async Task<(IReadOnlyList<NguonThuChiQuyDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var baseQuery = _context.DmNguonThuChiQuies.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.TenNguon != null && x.TenNguon.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new NguonThuChiQuyDto
                {
                    Id = x.Id,
                    TenNguon = x.TenNguon,
                    MaDonVi = x.MaDonVi,
                    PhanLoai = x.PhanLoai,
                    PhanNhom = x.PhanNhom,
                    STT = x.STT
                }).ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                item.TenDonVi = parentNames.GetValueOrDefault(item.Id ?? Guid.Empty);
            }
            return (items, totalCount);
        }

        public async Task<NguonThuChiQuyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var item = await _context.DmNguonThuChiQuies.AsNoTracking().Where(x => x.Id == id).Select(x => new NguonThuChiQuyDto
            {
                Id = x.Id,
                TenNguon = x.TenNguon,
                MaDonVi = x.MaDonVi,
                PhanLoai = x.PhanLoai,
                PhanNhom = x.PhanNhom,
                STT = x.STT
            }).FirstOrDefaultAsync(cancellationToken);
            if (item != null) item.TenDonVi = parentNames.GetValueOrDefault(item.Id ?? Guid.Empty);
            return item;
        }
        public async Task<IReadOnlyList<NguonThuChiQuyDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var items = await _context.DmNguonThuChiQuies.AsNoTracking().OrderBy(x => x.NgayTao)
                .Select(x => new NguonThuChiQuyDto
                {
                    Id = x.Id,
                    TenNguon = x.TenNguon,
                    MaDonVi = x.MaDonVi,
                    PhanLoai = x.PhanLoai,
                    PhanNhom = x.PhanNhom,
                    STT = x.STT
                }).ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                item.TenDonVi = parentNames.GetValueOrDefault(item.Id ?? Guid.Empty);
            }
            return items;
        }

        public async Task<(bool IsSuccess, string Message, NguonThuChiQuyDto? Data)> SaveAsync(NguonThuChiQuyDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenNguon))
            {
                return (false, "Tên nguồn quỹ không được để trống.", null);
            }

            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DmNguonThuChiQuy entity;

            if (isUpdate)
            {
                entity = (await _context.DmNguonThuChiQuies
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken))!;

                if (entity == null)
                {
                    return (false, "Không tìm thấy danh mục cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
            }
            else
            {
                entity = _mapper.Map<DmNguonThuChiQuy>(request);
                _context.DmNguonThuChiQuies.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<NguonThuChiQuyDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.DmNguonThuChiQuies
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy đề tài sáng kiến");
                await _context.DmNguonThuChiQuies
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
