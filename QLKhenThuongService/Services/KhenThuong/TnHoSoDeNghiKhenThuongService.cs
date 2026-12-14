using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using QLKhenThuongService.DataAccess;
using QLKhenThuongService.DataAccess.Entities;
using QLKhenThuongService.Dtos.KhenThuong;
using QLKhenThuongService.Services.KhenThuong.Interfaces;
using System.Security.Claims;
using ThiDuaKhenThuong.Shared.Clients;

namespace QLKhenThuongService.Services.KhenThuong
{
    public class TnHoSoDeNghiKhenThuongService(
        KhenThuongDbContext context,
        IMapper mapper,
        IQuanTriApi quanTriApi,
        IHttpContextAccessor httpContextAccessor):ITnHoSoDeNghiKhenThuongService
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

            bool.TryParse(user.FindFirstValue("IsSSA"), out bool isSSA);
            bool.TryParse(user.FindFirstValue("IsSoNoiVu"), out bool isSoNoiVu);
            var userIdStr = user.FindFirstValue("UserId") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid currentUserId = Guid.TryParse(userIdStr, out var parsedGuid) ? parsedGuid : Guid.Empty;
            var dsDonVis = await _quanTriApi.GetDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            

            //Lấy đơn vị theo cấp độ, theo phân quyền tài khoản

            var heThongChung = await _quanTriApi.GetHeThongAsync();
            string optQuyTrinh = heThongChung.FirstOrDefault()?.OPT_QuyTrinhKhenThuong ?? "TAIKHOAN";
            Nam = Nam ?? "ALL";
            LoaiHinhKtId = LoaiHinhKtId != Guid.Empty ? LoaiHinhKtId : Guid.Empty;
            MaDonVi = MaDonVi != Guid.Empty
                ? MaDonVi
                : dsDonVis.FirstOrDefault()?.Id ?? Guid.Empty;

            var donVi = await _quanTriApi.GetDonViByIdAsync(MaDonVi);
            var tkTiepNhan = donVi.TaiKhoanTiepNhan ?? Guid.Empty;
            var isTiepNhan = await _quanTriApi.IsTiepNhan(MaDonVi);
            //var baseQuery = _context.DsHoSoKhenThuongs
            //    .Where(x =>
            //        x.DonViNhanId == MaDonVi &&
            //        x.LoaiHinhKtId == LoaiHinhKtId &&
            //        new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
            //        x.TrangThaiXd != "BTL"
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
                    x.TrangThaiXd != "BTL");
            }
            else
            {
                baseQuery = baseQuery
                    .Where(x => x.MaDonVi == MaDonVi)
                    .Where(x => x.MaCumKhoi == null)
                    .Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
                    x.TrangThaiXd != "BTL");
            }
            if (!isSSA && !isSoNoiVu)
            {
                baseQuery = baseQuery.Where(x =>
                            _context.DsHoSoKhenThuong_XyLies.Any(xl =>
                            xl.HoSoKtId == x.Id &&
                            (xl.TenDangNhap_Xl == currentUserId || xl.TenDangNhap_Tn == currentUserId)));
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
            //Kiểm tra hiện hồ sơ theo phân công và chức vụ
            if(optQuyTrinh == "TAIKHOAN")
            {
                if(isTiepNhan)
                {
                    baseQuery = baseQuery.Where(x => new[] { "CD", "BTL", "DTN" }.Contains(x.TrangThai));
                }    

            }    
            //done

            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayHoSo)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsHoSoKhenThuongDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            if (items.Any())
            {
                var hoSoIds = items.Select(h => h.Id).ToList();

                // Lấy lịch sử xử lý đúng cho các hồ sơ có trên trang này (siêu nhanh)
                var allXuLys = await _context.DsHoSoKhenThuong_XyLies
                    .Where(xl => hoSoIds.Contains(xl.HoSoKtId))
                    .OrderByDescending(xl => xl.NgayTao)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var countCaNhanDict = await _context.DsHoSoKhenThuong_CaNhans
                                .Where(x => hoSoIds.Contains(x.HoSoKtId))
                                    .GroupBy(x => x.HoSoKtId.GetValueOrDefault())
                                        .Select(g => new { HoSoKtId = g.Key, Count = g.Count() })
                                        .ToDictionaryAsync(x => x.HoSoKtId, x => x.Count, cancellationToken);

                var countTapTheDict = await _context.DsHoSoKhenThuong_TapThes
                    .Where(x => hoSoIds.Contains(x.HoSoKtId))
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
                    // Gán giá trị mặc định ban đầu
                    hoso.Thaotac = true;
                    hoso.TrangThaiChuyenChuyenvien = true;
                    // Lấy bản ghi xử lý mới nhất của hồ sơ này
                    var canbo_xl = allXuLys.FirstOrDefault(xl => xl.HoSoKtId == hoso.Id);

                    if (optQuyTrinh == "TAIKHOAN")
                    {
                        if (canbo_xl != null)
                        {
                            // Nếu cán bộ xử lý hiện tại không phải user đang đăng nhập -> Không cho thao tác
                            if (canbo_xl.TenDangNhap_Tn != currentUserId)
                            {
                                hoso.Thaotac = false;
                            }
                            if (canbo_xl.TenDangNhap_Tn == tkTiepNhan)
                            {
                                // hoso.DieukienHs = false;
                                hoso.TrangThai = "DCCVXD";
                                hoso.TrangThaiChuyenChuyenvien = true;
                            }
                            else
                            {
                                // hoso.DieukienHs = true;
                            }
                            // Xử lý riêng cho trạng thái bị trả lại văn thư (BTLTN)
                            if (hoso.TrangThaiXd == "BTLTN")
                            {
                                hoso.TenDangNhap_Xl = canbo_xl.TenDangNhap_Tn;
                                if (canbo_xl.TenDangNhap_Tn == currentUserId)
                                {
                                    hoso.Thaotac = true;
                                }
                            }
                        }
                        else
                        {
                            if (currentUserId == tkTiepNhan)
                            {
                                hoso.TrangThaiChuyenChuyenvien = true;
                            }
                        }
                    }
                }
            }

            return (items, totalCount);
        }
        public async Task<IReadOnlyList<DsHoSoKhenThuongDto>> GetAllAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");

            bool.TryParse(user.FindFirstValue("IsSSA"), out bool isSSA);
            bool.TryParse(user.FindFirstValue("IsSoNoiVu"), out bool isSoNoiVu);
            var userIdStr = user.FindFirstValue("UserId") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid currentUserId = Guid.TryParse(userIdStr, out var parsedGuid) ? parsedGuid : Guid.Empty;
            var dsDonVis = await _quanTriApi.GetDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            var heThongChung = await _quanTriApi.GetHeThongAsync();
            string optQuyTrinh = heThongChung.FirstOrDefault()?.OPT_QuyTrinhKhenThuong ?? "TAIKHOAN";
            Nam = Nam ?? "ALL";
            LoaiHinhKtId = LoaiHinhKtId != Guid.Empty ? LoaiHinhKtId : Guid.Empty;
            MaDonVi = MaDonVi != Guid.Empty
                ? MaDonVi
                : dsDonVis.FirstOrDefault()?.Id ?? Guid.Empty;

            var donVi = await _quanTriApi.GetDonViByIdAsync(MaDonVi);
            var tkTiepNhan = donVi.TaiKhoanTiepNhan ?? Guid.Empty;
            var isTiepNhan = await _quanTriApi.IsTiepNhan(MaDonVi);
            //var baseQuery = _context.DsHoSoKhenThuongs
            //    .Where(x =>
            //        x.DonViNhanId == MaDonVi &&
            //        x.LoaiHinhKtId == LoaiHinhKtId &&
            //        new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
            //        x.TrangThaiXd != "BTL"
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
                    x.TrangThaiXd != "BTL");
            }
            else
            {
                baseQuery = baseQuery
                    .Where(x => x.MaDonVi == MaDonVi)
                    .Where(x => x.MaCumKhoi == null)
                    .Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai) &&
                    x.TrangThaiXd != "BTL");
            }
            if (!isSSA && !isSoNoiVu)
            {
                baseQuery = baseQuery.Where(x =>
                            _context.DsHoSoKhenThuong_XyLies.Any(xl =>
                            xl.HoSoKtId == x.Id &&
                            (xl.TenDangNhap_Xl == currentUserId || xl.TenDangNhap_Tn == currentUserId)));
            }

            if (!string.IsNullOrEmpty(Nam) && Nam != "ALL" && int.TryParse(Nam, out int namInt))
            {
                baseQuery = baseQuery.Where(x => x.NgayHoSo.HasValue && x.NgayHoSo.Value.Year == namInt);
            }
            if (optQuyTrinh == "TAIKHOAN")
            {
                if (isTiepNhan)
                {
                    baseQuery = baseQuery.Where(x => new[] { "CD", "BTL", "DTN" }.Contains(x.TrangThai));
                }

            }
            var items = await baseQuery.OrderBy(x => x.NgayHoSo)
                                        .ProjectTo<DsHoSoKhenThuongDto>(_mapper.ConfigurationProvider)
                                         .AsNoTracking()
                                         .ToListAsync(cancellationToken);
            var hoSoIds = items.Select(h => h.Id).ToList();

            var countCaNhanDict = await _context.DsHoSoKhenThuong_CaNhans
                            .Where(x => hoSoIds.Contains(x.HoSoKtId))
                                .GroupBy(x => x.HoSoKtId.GetValueOrDefault())
                                    .Select(g => new { HoSoKtId = g.Key, Count = g.Count() })
                                    .ToDictionaryAsync(x => x.HoSoKtId, x => x.Count, cancellationToken);

            var countTapTheDict = await _context.DsHoSoKhenThuong_TapThes
                .Where(x => hoSoIds.Contains(x.HoSoKtId))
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
        public async Task<(bool IsSuccess, string Message)> TraHoSoAsync(Guid Id,string? LyDo ,CancellationToken cancellationToken = default)
        {
            var hoSo = await _context.DsHoSoKhenThuongs
                            .FirstOrDefaultAsync(x => x.Id == Id, cancellationToken);
            if (hoSo == null)
            {
                return (false, "Không tìm thấy hồ sơ.");
            }
            hoSo.TrangThai = "BTL";
            hoSo.DonViNhanId = null;
            hoSo.ThoiGianXd = null;
            hoSo.LyDo = LyDo;
            hoSo.NgayCapNhat = DateTime.UtcNow.AddHours(7);
            await _context.SaveChangesAsync(cancellationToken);

            return (true, "Trả lại hồ sơ thành công");
        }
        public async Task<(bool IsSuccess, string Message)> XuLyHoSoAsync(XuLyHoSoDto request, CancellationToken cancellationToken = default)
        {
            var hoSo = await _context.DsHoSoKhenThuongs
                            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (hoSo == null)
            {
                return (false, "Không tìm thấy hồ sơ.");
            }
            hoSo.TrangThai = "DCCVXD";
            hoSo.TrangThaiXd = hoSo.TrangThai;
            hoSo.ThoiGianXd = DateTime.UtcNow.AddHours(7);
            hoSo.ThoiGian = DateTime.UtcNow.AddHours(7);
            hoSo.NgayCapNhat = DateTime.UtcNow.AddHours(7);
            hoSo.TrangThai_Xl = request.TrangThaiXl;
            hoSo.TenDangNhap_Xl=request.TaiKhoanTnId;

            //bảng xử lý hồ sơ
            var xuLyHoSo = new DsHoSoKhenThuong_XyLy { 
                    HoSoKtId = request.Id,
                    TenDangNhap_Tn = request.TaiKhoanTnId,
                    TenDangNhap_Xl= request.TaiKhoanXlId,
                    TrangThai_Xl = request.TrangThaiXl,
                    NoiDung_Xl = request.NoiDung,
                    NgayThang_Xl = DateTime.UtcNow.AddHours(7).Date
            };
             _context.DsHoSoKhenThuong_XyLies.Add(xuLyHoSo);
            await _context.SaveChangesAsync(cancellationToken);
            return (true, "Chuyển hồ sơ thành công");
        }
        public async Task<(bool IsSuccess, string Message)> ChuyenHoSoAsync(ChuyenHoSoDto request, CancellationToken cancellationToken = default)
        {
            var hoSo = await _context.DsHoSoKhenThuongs
                            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (hoSo == null)
            {
                return (false, "Không tìm thấy hồ sơ.");
            }
            hoSo.TrangThai = "DD";
            hoSo.ThoiGianXd = DateTime.UtcNow.AddHours(7);
            hoSo.TrangThaiXd = hoSo.TrangThai;
            await _context.SaveChangesAsync(cancellationToken);

            return (true, "Chuyển thành công");
        }
        public async Task<(bool IsSuccess, string Message)> NhanHoSoAsync(ChuyenHoSoDto request, CancellationToken cancellationToken = default)
        {
            var hoSo = await _context.DsHoSoKhenThuongs
                            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (hoSo == null)
            {
                return (false, "Không tìm thấy hồ sơ.");
            }
            hoSo.TrangThai = "DTN";
            hoSo.ThoiGianXd = DateTime.UtcNow.AddHours(7);
            hoSo.TrangThaiXd = hoSo.TrangThai;
            await _context.SaveChangesAsync(cancellationToken);

            return (true, "Chuyển thành công");
        }
        public async Task<IReadOnlyList<DsHoSoKhenThuong_XuLyDto>> QuaTrinhXuLyHoSo(Guid Id, CancellationToken cancellationToken=default)
        {
            var taiKhoans = await _quanTriApi.GetDanhSachTaiKhoanAsync();
            var taiKhoanDict = taiKhoans.ToDictionary(x => x.Id, x => x.TenTaiKhoan);
            var quaTrinhXls = await _context.DsHoSoKhenThuong_XyLies
                                            .Where(x => x.HoSoKtId == Id)
                                            .ProjectTo<DsHoSoKhenThuong_XuLyDto>(_mapper.ConfigurationProvider)
                                            .AsNoTracking()
                                            .ToListAsync(cancellationToken);
            foreach (var hoso in quaTrinhXls)
            {
                if (hoso.TenDangNhap_Xl.HasValue && taiKhoanDict.TryGetValue(hoso.TenDangNhap_Xl.Value, out var tenTaiKhoanXl))
                {
                    hoso.TenDangNhapXl = tenTaiKhoanXl;
                }
                if (hoso.TenDangNhap_Tn.HasValue && taiKhoanDict.TryGetValue(hoso.TenDangNhap_Tn.Value, out var tenTaiKhoanTn))
                {
                    hoso.TenDangNhapTn = tenTaiKhoanTn;
                }
            }
            return quaTrinhXls;
        }
    }
}
