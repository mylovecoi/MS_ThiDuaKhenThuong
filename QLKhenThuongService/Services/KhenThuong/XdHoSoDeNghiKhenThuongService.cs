using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using QLKhenThuongService.DataAccess;
using QLKhenThuongService.Dtos.KhenThuong;
using QLKhenThuongService.Services.KhenThuong.Interfaces;
using System.Security.Claims;
using ThiDuaKhenThuong.Shared.Clients;

namespace QLKhenThuongService.Services.KhenThuong
{
    public class XdHoSoDeNghiKhenThuongService
        (
        KhenThuongDbContext context,
        IMapper mapper,
        IQuanTriApi quanTriApi,
        IHttpContextAccessor httpContextAccessor
        ):IXdHoSoDeNghiKhenThuongService
    {
        private readonly KhenThuongDbContext _context = context;
        public IMapper _mapper = mapper;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task<(IReadOnlyList<DsHoSoKhenThuongDto> Items, int TotalCount)> GetPagedAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");

            var userIdStr = user.FindFirstValue("UserId") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid currentUserId = Guid.TryParse(userIdStr, out var parsedGuid) ? parsedGuid : Guid.Empty;
            var dsDonVis = await _quanTriApi.GetDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            Nam = Nam ?? "ALL";
            LoaiHinhKtId = LoaiHinhKtId != Guid.Empty ? LoaiHinhKtId : Guid.Empty;
            MaDonVi = MaDonVi != Guid.Empty
                ? MaDonVi
                : dsDonVis.FirstOrDefault()?.Id ?? Guid.Empty;

            var donVi = await _quanTriApi.GetDonViByIdAsync(MaDonVi);
            //var baseQuery = _context.DsHoSoKhenThuongs
            //    .Where(x =>
            //        x.DonViXdId == MaDonVi &&
            //        x.LoaiHinhKtId == LoaiHinhKtId &&
            //        new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
            //         new[] { "DD", "CXKT", "DKT", "BTLXD" }.Contains(x.TrangThaiXd)
            //    );
            var baseQuery = _context.DsHoSoKhenThuongs
                                    .Where(x => x.LoaiHinhKtId == LoaiHinhKtId);
            if (isCumKhoi)
            {
                baseQuery = baseQuery.Where(x => x.MaCumKhoi != null);

                if (maCumKhoi.HasValue && maCumKhoi.Value != Guid.Empty)
                {
                    var cumKhoiId = maCumKhoi.Value;
                    baseQuery = baseQuery.Where(x => x.MaCumKhoi == cumKhoiId);
                }

                baseQuery = baseQuery.Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
                   new[] { "DD", "CXKT", "DKT", "BTLXD" }.Contains(x.TrangThaiXd));
            }
            else
            {
                baseQuery = baseQuery
                    .Where(x => x.MaDonVi == MaDonVi)
                    .Where(x => x.MaCumKhoi == null)
                    .Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
                     new[] { "DD", "CXKT", "DKT", "BTLXD" }.Contains(x.TrangThaiXd));
            }
            if (!string.IsNullOrEmpty(Nam) && Nam != "ALL" && int.TryParse(Nam, out int namInt))
            {
                baseQuery = baseQuery.Where(x => x.NgayHoSo.HasValue && x.NgayHoSo.Value.Year == namInt);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {

                baseQuery = baseQuery.Where(x =>
                    (x.NoiDung != null && x.NoiDung.Contains(search)) ||
                    (x.TrangThai != null && x.TrangThai.Contains(search))
                );
            }


            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayHoSo)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsHoSoKhenThuongDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            if (items.Any())
            {
                var hosoIds = items.Select(x => x.Id).ToList();
                var countCaNhanDict = await _context.DsHoSoKhenThuong_CaNhans
                    .Where(x => hosoIds.Contains(x.HoSoKtId))
                    .GroupBy(x => x.HoSoKtId.GetValueOrDefault())
                    .Select(g => new { HoSoKtId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.HoSoKtId, x => x.Count, cancellationToken);

                var countTapTheDict = await _context.DsHoSoKhenThuong_TapThes
                    .Where(x => hosoIds.Contains(x.HoSoKtId))
                    .GroupBy(x => x.HoSoKtId.GetValueOrDefault())
                    .Select(g => new { HoSoKtId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.HoSoKtId, x => x.Count, cancellationToken);
                foreach (var hoso in items)
                {
                    if (hoso.MaDonVi.HasValue && donViDict.TryGetValue(hoso.MaDonVi.Value, out var tenDonVi))
                    {
                        hoso.TenDonVi = tenDonVi;
                    }
                    int slCaNhan = 0;
                    int slTapThe = 0;
                    if (hoso.Id.HasValue)
                    {
                        var key = hoso.Id.Value;
                        slCaNhan = countCaNhanDict.TryGetValue(key, out var cn) ? cn : 0;
                        slTapThe = countTapTheDict.TryGetValue(key, out var tt) ? tt : 0;
                    }
                    hoso.SoLuongKhenThuong = slCaNhan + slTapThe;
                }
            }

            return (items, totalCount);
        }
        public async Task<IReadOnlyList<DsHoSoKhenThuongDto>> GetAllAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");

            var userIdStr = user.FindFirstValue("UserId") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid currentUserId = Guid.TryParse(userIdStr, out var parsedGuid) ? parsedGuid : Guid.Empty;
            var dsDonVis = await _quanTriApi.GetDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            Nam = Nam ?? "ALL";
            LoaiHinhKtId = LoaiHinhKtId != Guid.Empty ? LoaiHinhKtId : Guid.Empty;
            MaDonVi = MaDonVi != Guid.Empty
                ? MaDonVi
                : dsDonVis.FirstOrDefault()?.Id ?? Guid.Empty;

            var donVi = await _quanTriApi.GetDonViByIdAsync(MaDonVi);

            //var baseQuery = _context.DsHoSoKhenThuongs
            //    .Where(x =>
            //        x.DonViXdId == MaDonVi &&
            //        x.LoaiHinhKtId == LoaiHinhKtId &&
            //        new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
            //         new[] { "DD", "CXKT", "DKT", "BTLXD" }.Contains(x.TrangThaiXd)
            //    );

            var baseQuery = _context.DsHoSoKhenThuongs
                        .Where(x => x.LoaiHinhKtId == LoaiHinhKtId);
            if (isCumKhoi)
            {
                baseQuery = baseQuery.Where(x => x.MaCumKhoi != null);

                if (maCumKhoi.HasValue && maCumKhoi.Value != Guid.Empty)
                {
                    var cumKhoiId = maCumKhoi.Value;
                    baseQuery = baseQuery.Where(x => x.MaCumKhoi == cumKhoiId);
                }

                baseQuery = baseQuery.Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
                   new[] { "DD", "CXKT", "DKT", "BTLXD" }.Contains(x.TrangThaiXd));
            }
            else
            {
                baseQuery = baseQuery
                    .Where(x => x.MaDonVi == MaDonVi)
                    .Where(x => x.MaCumKhoi == null)
                    .Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
                     new[] { "DD", "CXKT", "DKT", "BTLXD" }.Contains(x.TrangThaiXd));
            }
            if (!string.IsNullOrEmpty(Nam) && Nam != "ALL" && int.TryParse(Nam, out int namInt))
            {
                baseQuery = baseQuery.Where(x => x.NgayHoSo.HasValue && x.NgayHoSo.Value.Year == namInt);
            }

            var items = await baseQuery.OrderBy(x => x.NgayHoSo)
                                        .ProjectTo<DsHoSoKhenThuongDto>(_mapper.ConfigurationProvider)
                                         .AsNoTracking()
                                         .ToListAsync(cancellationToken);
            var hosoIds = items.Select(x => x.Id).ToList();
            var countCaNhanDict = await _context.DsHoSoKhenThuong_CaNhans
                .Where(x => hosoIds.Contains(x.HoSoKtId))
                .GroupBy(x => x.HoSoKtId.GetValueOrDefault())
                .Select(g => new { HoSoKtId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.HoSoKtId, x => x.Count, cancellationToken);

            var countTapTheDict = await _context.DsHoSoKhenThuong_TapThes
                .Where(x => hosoIds.Contains(x.HoSoKtId))
                .GroupBy(x => x.HoSoKtId.GetValueOrDefault())
                .Select(g => new { HoSoKtId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.HoSoKtId, x => x.Count, cancellationToken);
            foreach (var item in items)
            {
                if (item.MaDonVi.HasValue && donViDict.TryGetValue(item.MaDonVi.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
                int slCaNhan = 0;
                int slTapThe = 0;
                if (item.Id.HasValue)
                {
                    var key = item.Id.Value;
                    slCaNhan = countCaNhanDict.TryGetValue(key, out var cn) ? cn : 0;
                    slTapThe = countTapTheDict.TryGetValue(key, out var tt) ? tt : 0;
                }
                item.SoLuongKhenThuong = slCaNhan + slTapThe;
            }
            return items;
        }
        public async Task<DsHoSoKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var item = await _context.DsHoSoKhenThuongs.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<DsHoSoKhenThuongDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.MaDonVi.HasValue) item.TenDonVi = donViDict.GetValueOrDefault(item.MaDonVi.Value);
            return item;
        }
        public async Task<(bool IsSuccess, string Message)> TraHoSoAsync(Guid Id, string? LyDo, CancellationToken cancellationToken = default)
        {
            var hoSo = await _context.DsHoSoKhenThuongs
                            .FirstOrDefaultAsync(x => x.Id == Id, cancellationToken);
            if (hoSo == null)
            {
                return (false, "Không tìm thấy hồ sơ.");
            }
            hoSo.TrangThaiXd = "BTLTN";
            hoSo.ThoiGian = DateTime.UtcNow.AddHours(7);
            hoSo.ThoiGianXd = DateTime.UtcNow.AddHours(7);
            hoSo.LyDo = LyDo;
            hoSo.NgayCapNhat = DateTime.UtcNow.AddHours(7);
            await _context.SaveChangesAsync(cancellationToken);

            return (true, "Trả lại hồ sơ thành công");
        }
    }
}
