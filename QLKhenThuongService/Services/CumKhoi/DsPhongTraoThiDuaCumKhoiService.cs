using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using QLKhenThuongService.DataAccess;
using QLKhenThuongService.DataAccess.Entities;
using QLKhenThuongService.Dtos.CumKhoi;
using QLKhenThuongService.Services.CumKhoi.Interfaces;
using ThiDuaKhenThuong.Shared.Auth;
using ThiDuaKhenThuong.Shared.Clients;

namespace QLKhenThuongService.Services.CumKhoi
{
    public class DsPhongTraoThiDuaCumKhoiService
        (
        KhenThuongDbContext context,
        IMapper mapper,
        IQuanTriApi quanTriApi,
        ICurrentUserService currentUser
        ):IDsPhongTraoThiDuaCumKhoiService
    {
        private readonly KhenThuongDbContext _context = context;
        public IMapper _mapper = mapper;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        private readonly ICurrentUserService _currentUser = currentUser;

        public async Task<(IReadOnlyList<DsPhongTraoThiDuaCumKhoiDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var cumKhoiDict = await _context.DsCumKhois
                                            .AsNoTracking()
                                            .ToDictionaryAsync(d => d.Id, d => d.TenCumKhoi, cancellationToken);
            var baseQuery = _context.DsPhongTraoThiDuaCumKhois.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.NoiDung != null && x.NoiDung.Contains(search)) || (x.PhamViApDung != null && x.PhamViApDung.Contains(search))
                || (x.PhuongThucToChuc != null && x.PhuongThucToChuc.Contains(search)) || (x.SoQD != null && x.SoQD.Contains(search)) || (x.NgayQD.HasValue && x.NgayQD.Value.ToString().Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsPhongTraoThiDuaCumKhoiDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.MaDonVi.HasValue && donViDict.TryGetValue(item.MaDonVi.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
                if (item.MaCumKhoi.HasValue && cumKhoiDict.TryGetValue(item.MaCumKhoi.Value, out var tenCumKhoi))
                {
                    item.TenCumKhoi = tenCumKhoi;
                }
            }

            return (items, totalCount);
        }
        public async Task<IReadOnlyList<DsPhongTraoThiDuaCumKhoiDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var cumKhoiDict = await _context.DsCumKhois
                                .AsNoTracking()
                                .ToDictionaryAsync(d => d.Id, d => d.TenCumKhoi, cancellationToken);
            var items = await _context.DsPhongTraoThiDuaCumKhois.AsNoTracking().OrderBy(x => x.NgayTao)
                                        .ProjectTo<DsPhongTraoThiDuaCumKhoiDto>(_mapper.ConfigurationProvider)
                                                        .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.MaDonVi.HasValue && donViDict.TryGetValue(item.MaDonVi.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
                if (item.MaCumKhoi.HasValue && cumKhoiDict.TryGetValue(item.MaCumKhoi.Value, out var tenCumKhoi))
                {
                    item.TenCumKhoi = tenCumKhoi;
                }
            }
            return items;
        }
        public async Task<DsPhongTraoThiDuaCumKhoiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var cumKhoiDict = await _context.DsCumKhois
                    .AsNoTracking()
                    .ToDictionaryAsync(d => d.Id, d => d.TenCumKhoi, cancellationToken);
            var item = await _context.DsPhongTraoThiDuaCumKhois.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<DsPhongTraoThiDuaCumKhoiDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.MaDonVi.HasValue) item.TenDonVi = donViDict.GetValueOrDefault(item.MaDonVi.Value);
            if (item != null && item.MaCumKhoi.HasValue) item.TenCumKhoi = cumKhoiDict.GetValueOrDefault(item.MaCumKhoi.Value);
            return item;
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedRows = await _context.DsPhongTraoThiDuaCumKhois
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);

                if (deletedRows == 0)
                    return (false, "Không tìm thấy phong trào thi đua");

                return (true, "Xóa thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(bool IsSuccess, string Message, DsPhongTraoThiDuaCumKhoiDto? Data)> SaveAsync(ThemDsPhongTraoCumKhoiDto request,CancellationToken cancellationToken = default)
        {
            if (request is null)
                return (false, "Dữ liệu đầu vào không hợp lệ!", null);

            if (request.TuNgay.HasValue && request.DenNgay.HasValue && request.TuNgay > request.DenNgay)
                return (false, "Từ ngày không được lớn hơn đến ngày!", null);

            if (!string.IsNullOrWhiteSpace(request.SoQD))
            {
                var soQdNormalized = request.SoQD.Trim();
                var isDuplicate = await _context.DsPhongTraoThiDuaCumKhois
                    .AnyAsync(x => x.SoQD == soQdNormalized, cancellationToken);

                if (isDuplicate)
                    return (false, $"Số quyết định '{soQdNormalized}' đã tồn tại!", null);
            }

            try
            {
                var entity = _mapper.Map<DsPhongTraoThiDuaCumKhoi>(request);

                // Chuẩn hóa các trường chuỗi và gán trạng thái mặc định nếu chưa truyền
                entity.SoQD = request.SoQD?.Trim();
                entity.NoiDung = request.NoiDung?.Trim();
                entity.PhamViApDung = request.PhamViApDung?.Trim();
                entity.PhuongThucToChuc = request.PhuongThucToChuc?.Trim();
                entity.KhauHieu = request.KhauHieu?.Trim();
                entity.TrangThai = string.IsNullOrWhiteSpace(request.TrangThai) ? "CC" : request.TrangThai.Trim();

                entity.ToTrinh = await SaveFileAsync(request.ToTrinh, "PhongTraoCumKhoi", cancellationToken);
                entity.QuyetDinh = await SaveFileAsync(request.QuyetDinh, "PhongTraoCumKhoi", cancellationToken);
                entity.TaiLieuKhac = await SaveFileAsync(request.TaiLieuKhac, "PhongTraoCumKhoi", cancellationToken);
                _context.DsPhongTraoThiDuaCumKhois.Add(entity);
                await _context.SaveChangesAsync(cancellationToken);

                var dto = _mapper.Map<DsPhongTraoThiDuaCumKhoiDto>(entity);
                return (true, "Thêm mới thành công!", dto);
            }
            catch (Exception ex)
            {
                return (false, $"Thêm mới thất bại: {ex.Message}", null);
            }
        }

        public async Task<(bool IsSuccess, string Message, DsPhongTraoThiDuaCumKhoiDto? Data)> UpdateAsync(SuaDsPhongTraoCumKhoiDto request,CancellationToken cancellationToken = default)
        {
            if (request is null)
                return (false, "Dữ liệu đầu vào không hợp lệ!", null);

            if (request.TuNgay.HasValue && request.DenNgay.HasValue && request.TuNgay > request.DenNgay)
                return (false, "Từ ngày không được lớn hơn đến ngày!", null);

            // Bỏ AsNoTracking() để EF Core theo dõi thay đổi khi gọi SaveChangesAsync
            var entity = await _context.DsPhongTraoThiDuaCumKhois
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity is null)
                return (false, "Không tìm thấy phong trào cần cập nhật.", null);

            if (!string.IsNullOrWhiteSpace(request.SoQD))
            {
                var soQdNormalized = request.SoQD.Trim();
                var isDuplicate = await _context.DsPhongTraoThiDuaCumKhois
                    .AnyAsync(x => x.Id != request.Id && x.SoQD == soQdNormalized, cancellationToken);

                if (isDuplicate)
                    return (false, $"Số quyết định '{soQdNormalized}' đã tồn tại!", null);
            }

            try
            {
                // Lưu lại đường dẫn file cũ trước khi map
                var oldToTrinh = entity.ToTrinh;
                var oldQuyetDinh = entity.QuyetDinh;
                var oldTaiLieuKhac = entity.TaiLieuKhac;
                var oldTrangThai = entity.TrangThai;

                _mapper.Map(request, entity);

                entity.SoQD = request.SoQD?.Trim();
                entity.NoiDung = request.NoiDung?.Trim();
                entity.PhamViApDung = request.PhamViApDung?.Trim();
                entity.PhuongThucToChuc = request.PhuongThucToChuc?.Trim();
                entity.KhauHieu = request.KhauHieu?.Trim();
                entity.TrangThai = string.IsNullOrWhiteSpace(request.TrangThai) ? oldTrangThai : request.TrangThai.Trim();

                // Chỉ cập nhật file khi có file mới upload; nếu không chọn file thì giữ nguyên file cũ
                entity.ToTrinh = await ReplaceFileAsync(request.ToTrinh, oldToTrinh, "PhongTraoCumKhoi", cancellationToken);
                entity.QuyetDinh = await ReplaceFileAsync(request.QuyetDinh, oldQuyetDinh, "PhongTraoCumKhoi", cancellationToken);
                entity.TaiLieuKhac = await ReplaceFileAsync(request.TaiLieuKhac, oldTaiLieuKhac, "PhongTraoCumKhoi", cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                var dto = _mapper.Map<DsPhongTraoThiDuaCumKhoiDto>(entity);
                return (true, "Cập nhật thành công!", dto);
            }
            catch (Exception ex)
            {
                return (false, $"Cập nhật thất bại: {ex.Message}", null);
            }
        }
        private static async Task<string?> SaveFileAsync(IFormFile? file,string subFolder,CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                return null;

            var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", subFolder);
            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream, cancellationToken);

            return $"/uploads/{subFolder}/{fileName}";
        }
        private static async Task<string?> ReplaceFileAsync(IFormFile? newFile,string? oldRelativePath,string subFolder,CancellationToken cancellationToken)
        {
            if (newFile is null || newFile.Length == 0)
                return oldRelativePath;

            var newRelativePath = await SaveFileAsync(newFile, subFolder, cancellationToken);

            if (!string.IsNullOrWhiteSpace(oldRelativePath))
            {
                var oldFullPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    oldRelativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(oldFullPath))
                    File.Delete(oldFullPath);
            }

            return newRelativePath;
        }
    }
}
