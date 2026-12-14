using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using QLKhenThuongService.DataAccess;
using QLKhenThuongService.DataAccess.Entities;
using QLKhenThuongService.Dtos.CumKhoi;
using QLKhenThuongService.Services.CumKhoi.Interfaces;
using ThiDuaKhenThuong.Shared.Clients;

namespace QLKhenThuongService.Services.CumKhoi
{
    public class QdPhanCumKhoiService
        (
        KhenThuongDbContext context,
        IMapper mapper,
        IQuanTriApi quanTriApi,
        IHttpContextAccessor httpContextAccessor
        ) : IQdPhanCumKhoiService
    {
        private readonly KhenThuongDbContext _context = context;
        public IMapper _mapper = mapper;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        public async Task<(IReadOnlyList<QdPhanCumKhoiDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            var baseQuery = _context.qdPhanCumKhois.AsQueryable();


            if (!string.IsNullOrWhiteSpace(search))
            {

                baseQuery = baseQuery.Where(x =>
                    (x.NoiDung != null && x.NoiDung.Contains(search)) ||
                    (x.SoQd != null && x.SoQd.Contains(search))
                );
            }

            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<QdPhanCumKhoiDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViBanHanhId.HasValue && donViDict.TryGetValue(item.DonViBanHanhId.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
            }
            return (items, totalCount);
        }
        public async Task<IReadOnlyList<QdPhanCumKhoiDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            var baseQuery = _context.qdPhanCumKhois.AsQueryable();




            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .ProjectTo<QdPhanCumKhoiDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViBanHanhId.HasValue && donViDict.TryGetValue(item.DonViBanHanhId.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
            }
            return (items);
        }
        public async Task<QdPhanCumKhoiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var item = await _context.qdPhanCumKhois.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<QdPhanCumKhoiDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.DonViBanHanhId.HasValue) item.TenDonVi = donViDict.GetValueOrDefault(item.DonViBanHanhId.Value);
            return item;
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedRows = await _context.qdPhanCumKhois
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);


                if (deletedRows == 0)
                    return (false, "Không tìm thấy quyết định");

                return (true, "Xóa thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(bool IsSuccess, string Message, QdPhanCumKhoiDto? Data)> SaveAsync(QdPhanCumKhoiDto request, CancellationToken cancellationToken = default)
        {
            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            QdPhanCumKhoi? entity;

            if (isUpdate)
            {
                entity = await _context.qdPhanCumKhois
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (entity == null)
                {
                    return (false, "Không tìm thấy quyết định cập nhật.", null);
                }
                entity.NoiDung = request.NoiDung;
                entity.SoQd = request.SoQd;
                entity.NgayQd = request.NgayQd;
                entity.NgayApDung = request.NgayApDung;
                entity.TinhTrang = request.TinhTrang;
            }
            else
            {
                entity = _mapper.Map<QdPhanCumKhoi>(request);
                _context.qdPhanCumKhois.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<QdPhanCumKhoiDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }
    }
}
