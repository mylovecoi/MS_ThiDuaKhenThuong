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
    public class DsCumKhoiService
        (
        KhenThuongDbContext context,
        IMapper mapper,
        IQuanTriApi quanTriApi,
        IHttpContextAccessor httpContextAccessor
        ) : IDsCumKhoiService
    {
        private readonly KhenThuongDbContext _context = context;
        public IMapper _mapper = mapper;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        public async Task<(IReadOnlyList<DsCumKhoiDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            var baseQuery = _context.DsCumKhois.AsQueryable();


            if (!string.IsNullOrWhiteSpace(search))
            {

                baseQuery = baseQuery.Where(x =>
                    (x.TenCumKhoi != null && x.TenCumKhoi.Contains(search))
                );
            }

            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsCumKhoiDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViQlId.HasValue && donViDict.TryGetValue(item.DonViQlId.Value, out var tenDonVi))
                {
                    item.TenDonViQl = tenDonVi;
                }
                if (item.DonViXdId.HasValue && donViDict.TryGetValue(item.DonViXdId.Value, out var tenDonViXd))
                {
                    item.TenDonViXd = tenDonViXd;
                }
                if (item.DonViKtId.HasValue && donViDict.TryGetValue(item.DonViKtId.Value, out var tenDonViKt))
                {
                    item.TenDonViKt = tenDonViKt;
                }
            }
            return (items, totalCount);
        }
        public async Task<IReadOnlyList<DsCumKhoiDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            var baseQuery = _context.DsCumKhois.AsQueryable();




            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .ProjectTo<DsCumKhoiDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViQlId.HasValue && donViDict.TryGetValue(item.DonViQlId.Value, out var tenDonVi))
                {
                    item.TenDonViQl = tenDonVi;
                }
                if (item.DonViXdId.HasValue && donViDict.TryGetValue(item.DonViXdId.Value, out var tenDonViXd))
                {
                    item.TenDonViXd = tenDonViXd;
                }
                if (item.DonViKtId.HasValue && donViDict.TryGetValue(item.DonViKtId.Value, out var tenDonViKt))
                {
                    item.TenDonViKt = tenDonViKt;
                }
            }
            return (items);
        }
        public async Task<DsCumKhoiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var item = await _context.DsCumKhois.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<DsCumKhoiDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.DonViQlId.HasValue) item.TenDonViQl = donViDict.GetValueOrDefault(item.DonViQlId.Value);
            if (item != null && item.DonViXdId.HasValue) item.TenDonViXd = donViDict.GetValueOrDefault(item.DonViXdId.Value);
            if (item != null && item.DonViKtId.HasValue) item.TenDonViKt = donViDict.GetValueOrDefault(item.DonViKtId.Value);
            return item;
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedRows = await _context.DsCumKhois
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);


                if (deletedRows == 0)
                    return (false, "Không tìm thấy cụm khối");

                return (true, "Xóa thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(bool IsSuccess, string Message, DsCumKhoiDto? Data)> SaveAsync(DsCumKhoiDto request, CancellationToken cancellationToken = default)
        {
            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DsCumKhoi? entity;

            if (isUpdate)
            {
                entity = await _context.DsCumKhois
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (entity == null)
                {
                    return (false, "Không tìm thấy cụm khối cập nhật.", null);
                }
                entity.TenCumKhoi = request.TenCumKhoi;
                entity.NgayThanhLap = request.NgayThanhLap;
                entity.CapDo = request.CapDo;
                entity.MaQdPhanCumKhoi = request.MaQdPhanCumKhoi;
                entity.DonViQlId = request.DonViQlId;
                entity.DonViXdId = request.DonViXdId;
                entity.DonViKtId = request.DonViKtId;
            }
            else
            {
                entity = _mapper.Map<DsCumKhoi>(request);
                _context.DsCumKhois.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DsCumKhoiDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }
        public async Task<(IReadOnlyList<DsCumKhoi_ChiTietDto> Items, int TotalCount)> GetPagedDonViCumKhoiAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var cumKhoiDict = await _context.DsCumKhois
                .AsNoTracking()
                .ToDictionaryAsync(d => d.Id, d => d.TenCumKhoi, cancellationToken);

            var baseQuery = _context.DsCumKhoi_ChiTiets.AsQueryable();



            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .ProjectTo<DsCumKhoi_ChiTietDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViId.HasValue && donViDict.TryGetValue(item.DonViId.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
                if (item.CumKhoiId.HasValue && cumKhoiDict.TryGetValue(item.CumKhoiId.Value, out var tenCumKhoi))
                {
                    item.TenCumKhoi = tenCumKhoi;
                }
            }
            IEnumerable<DsCumKhoi_ChiTietDto> filtered = items;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();
                filtered = filtered.Where(x =>
                    (!string.IsNullOrEmpty(x.TenDonVi) && x.TenDonVi.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(x.TenCumKhoi) && x.TenCumKhoi.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
            }

            var filteredList = filtered.ToList();
            var totalCount = filteredList.Count;

            var pagedItems = filteredList
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return (pagedItems, totalCount);
        }
        public async Task<IReadOnlyList<DsCumKhoi_ChiTietDto>> GetAllDonViCumKhoiAsync(CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            var cumKhoiDict = await _context.DsCumKhois
                .AsNoTracking()
                .ToDictionaryAsync(d => d.Id, d => d.TenCumKhoi, cancellationToken);

            var baseQuery = _context.DsCumKhoi_ChiTiets.AsQueryable();




            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .ProjectTo<DsCumKhoi_ChiTietDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViId.HasValue && donViDict.TryGetValue(item.DonViId.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
                if (item.CumKhoiId.HasValue && cumKhoiDict.TryGetValue(item.CumKhoiId.Value, out var tenCumKhoi))
                {
                    item.TenCumKhoi = tenCumKhoi;
                }
            }
            return (items);
        }
        public async Task<DsCumKhoi_ChiTietDto?> GetDonViCumKhoiByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var cumKhoiDict = await _context.DsCumKhois
                                        .AsNoTracking()
                                        .ToDictionaryAsync(d => d.Id, d => d.TenCumKhoi, cancellationToken);
            var item = await _context.DsCumKhoi_ChiTiets.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<DsCumKhoi_ChiTietDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.DonViId.HasValue) item.TenDonVi = donViDict.GetValueOrDefault(item.DonViId.Value);
            if (item != null && item.CumKhoiId.HasValue) item.TenCumKhoi = cumKhoiDict.GetValueOrDefault(item.CumKhoiId.Value);
            return item;
        }
        public async Task<(bool IsSuccess, string Message)> DeleteDonViAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedRows = await _context.DsCumKhoi_ChiTiets
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);


                if (deletedRows == 0)
                    return (false, "Không tìm thấy đơn vị");

                return (true, "Xóa thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(bool IsSuccess, string Message, DsCumKhoi_ChiTietDto? Data)> SaveDonViCUmKhoiAsync(DsCumKhoi_ChiTietDto request, CancellationToken cancellationToken = default)
        {
            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DsCumKhoi_ChiTiet? entity;

            if (isUpdate)
            {
                entity = await _context.DsCumKhoi_ChiTiets
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (entity == null)
                {
                    return (false, "Không tìm thấy đơn vị cập nhật.", null);
                }
                entity.DonViId = request.DonViId;
                entity.CumKhoiId = request.CumKhoiId; 
                entity.PhanLoai = request.PhanLoai;
                entity.GhiChu = request.GhiChu;
            }
            else
            {
                entity = _mapper.Map<DsCumKhoi_ChiTiet>(request);
                _context.DsCumKhoi_ChiTiets.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DsCumKhoi_ChiTietDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }
    }
}
