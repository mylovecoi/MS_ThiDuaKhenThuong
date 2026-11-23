using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities;
using QuanTriService.DataAccess.Entities.DanhMuc;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Dtos.DonVi;
using QuanTriService.Services.DanhMuc.Interfaces;

namespace QuanTriService.Services.DanhMuc
{
    public class DmDeTaiSangKienService(QuanTriDbContext context, IMapper mapper):IDmDeTaiSangKienService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;
        public async Task<(IReadOnlyList<DeTaiSangKienDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var baseQuery = _context.DmDeTaiSangKiens.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.TenDeTaiSangKien != null && x.TenDeTaiSangKien.Contains(search)) || (x.TenDoiTuong != null && x.TenDoiTuong.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new DeTaiSangKienDto
                {
                    Id = x.Id,
                    TenDeTaiSangKien = x.TenDeTaiSangKien,
                    TenDoiTuong = x.TenDoiTuong,
                    GhiChu = x.GhiChu,
                    NoiDung = x.NoiDung,
                    MaDonVi = x.MaDonVi
                }).ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                item.TenDonVi = parentNames.GetValueOrDefault(item.Id ?? Guid.Empty);
            }

            return (items, totalCount);
        }

        public async Task<DeTaiSangKienDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var item = await _context.DmDeTaiSangKiens.AsNoTracking().Where(x => x.Id == id).Select(x => new DeTaiSangKienDto
            {
                Id = x.Id,
                TenDeTaiSangKien = x.TenDeTaiSangKien,
                TenDoiTuong = x.TenDoiTuong,
                GhiChu = x.GhiChu,
                NoiDung = x.NoiDung,
                MaDonVi = x.MaDonVi
            }).FirstOrDefaultAsync(cancellationToken);

            if (item != null) item.TenDonVi = parentNames.GetValueOrDefault(item.Id ?? Guid.Empty);
            return item;
        }
        public async Task<IReadOnlyList<DeTaiSangKienDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var parentNames = await _context.DanhSachDonVis.AsNoTracking().Select(x => new { x.Id, x.TenDonVi }).ToDictionaryAsync(x => x.Id, x => x.TenDonVi, cancellationToken);
            var items = await _context.DmDeTaiSangKiens.AsNoTracking().OrderBy(x => x.NgayTao)
                .Select(x => new DeTaiSangKienDto
                {
                    Id = x.Id,
                    TenDeTaiSangKien = x.TenDeTaiSangKien,
                    TenDoiTuong = x.TenDoiTuong,
                    GhiChu = x.GhiChu,
                    NoiDung = x.NoiDung,
                    MaDonVi = x.MaDonVi
                }).ToListAsync(cancellationToken);

            foreach (var item in items)
            {
                item.TenDonVi = parentNames.GetValueOrDefault(item.Id ?? Guid.Empty);
            }

            return items;
        }

        public async Task<(bool IsSuccess, string Message, DeTaiSangKienDto? Data)> SaveAsync(DeTaiSangKienDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenDeTaiSangKien))
            {
                return (false, "Tên đề tài sáng kiến không được để trống.", null);
            }

            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DmDeTaiSangKien entity;

            if (isUpdate)
            {
                 entity = (await _context.DmDeTaiSangKiens
                   .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken))!;

                if (entity == null)
                {
                    return (false, "Không tìm thấy đề tài sáng kiến cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
            }
            else
            {
                entity = _mapper.Map<DmDeTaiSangKien>(request);
                _context.DmDeTaiSangKiens.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DeTaiSangKienDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.DmDeTaiSangKiens
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy đề tài sáng kiến");
                await _context.DmDeTaiSangKiens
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

