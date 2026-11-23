using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities.DanhMuc;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;

namespace QuanTriService.Services.DanhMuc
{
    public class DmHinhThucKhenThuongService(QuanTriDbContext context, IMapper mapper):IDmHinhThucKhenThuongService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;
        public async Task<(IReadOnlyList<HinhThucKhenThuongDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.DmHinhThucKhenThuongs.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.TenHinhThucKT != null && x.TenHinhThucKT.Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new HinhThucKhenThuongDto
                {
                    Id = x.Id,
                    TenHinhThucKT = x.TenHinhThucKT,
                    PhanLoai = x.PhanLoai,
                    GhiChu = x.GhiChu,
                    PhamViApDung = x.PhamViApDung,
                    DoiTuongApDung = x.DoiTuongApDung,
                    MucKhenCaNhan = x.MucKhenCaNhan,
                    MucKhenTapThe = x.MucKhenTapThe,
                    STT = x.STT
                }).ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<HinhThucKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var item = await _context.DmHinhThucKhenThuongs.AsNoTracking().Where(x => x.Id == id).Select(x => new HinhThucKhenThuongDto
            {
                Id = x.Id,
                TenHinhThucKT = x.TenHinhThucKT,
                PhanLoai = x.PhanLoai,
                GhiChu = x.GhiChu,
                PhamViApDung = x.PhamViApDung,
                DoiTuongApDung = x.DoiTuongApDung,
                MucKhenCaNhan = x.MucKhenCaNhan,
                MucKhenTapThe = x.MucKhenTapThe,
                STT = x.STT
            }).FirstOrDefaultAsync(cancellationToken);

            return item;
        }
        public async Task<IReadOnlyList<HinhThucKhenThuongDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.DmHinhThucKhenThuongs.AsNoTracking().OrderBy(x => x.NgayTao)
                .Select(x => new HinhThucKhenThuongDto
                {
                    Id = x.Id,
                    TenHinhThucKT = x.TenHinhThucKT,
                    PhanLoai = x.PhanLoai,
                    GhiChu = x.GhiChu,
                    PhamViApDung = x.PhamViApDung,
                    DoiTuongApDung = x.DoiTuongApDung,
                    MucKhenCaNhan = x.MucKhenCaNhan,
                    MucKhenTapThe = x.MucKhenTapThe,
                    STT = x.STT
                }).ToListAsync(cancellationToken);

            return items;
        }

        public async Task<(bool IsSuccess, string Message, HinhThucKhenThuongDto? Data)> SaveAsync(HinhThucKhenThuongDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenHinhThucKT))
            {
                return (false, "Tên hình thức khen thưởng không được để trống.", null);
            }

            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DmHinhThucKhenThuong entity;

            if (isUpdate)
            {
                entity = (await _context.DmHinhThucKhenThuongs
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken))!;

                if (entity == null)
                {
                    return (false, "Không tìm thấy danh mục cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
            }
            else
            {
                entity = _mapper.Map<DmHinhThucKhenThuong>(request);
                _context.DmHinhThucKhenThuongs.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<HinhThucKhenThuongDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.DmHinhThucKhenThuongs
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy đề tài sáng kiến");
                await _context.DmHinhThucKhenThuongs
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
