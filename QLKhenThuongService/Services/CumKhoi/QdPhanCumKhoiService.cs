using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using QLKhenThuongService.DataAccess;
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
        ):IQdPhanCumKhoiService
    {
        private readonly KhenThuongDbContext _context = context;
        public IMapper _mapper = mapper;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        public async Task<(IReadOnlyList<QdPhanCumKhoiDto> Items, int TotalCount)> GetPagedAsync( string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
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
            return (items, totalCount);
        }
    }
}
