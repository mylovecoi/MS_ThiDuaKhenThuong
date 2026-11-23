using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using QLKhenThuongService.DataAccess;
using QLKhenThuongService.DataAccess.Entities;
using QLKhenThuongService.Dtos.KhenThuong;
using QLKhenThuongService.Services.KhenThuong.Interfaces;
using ThiDuaKhenThuong.Shared.Clients;

namespace QLKhenThuongService.Services.KhenThuong
{
    public class DsHoSoKtTaiLieuService
        (
        KhenThuongDbContext context,
        IMapper mapper,
        IQuanTriApi quanTriApi
        ) : IDsHoSoKtTaiLieuService
    {
        private readonly KhenThuongDbContext _context = context;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        public IMapper _mapper = mapper;

        public async Task<(IReadOnlyList<DsHoSoKhenThuong_TaiLieuDto> Items, int TotalCount)> GetPagedAsync(Guid HoSoKtId, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {

            var dsdonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donviDict = dsdonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var baseQuery = _context.DsHoSoKhenThuong_TaiLieus
                .Where(x => x.HoSoKtId == HoSoKtId);

            if (!string.IsNullOrWhiteSpace(search))
            {

                baseQuery = baseQuery.Where(x =>
                    (x.TenTaiLieu != null && x.TenTaiLieu.Contains(search)) ||
                    (x.NoiDung != null && x.NoiDung.Contains(search))
                );
            }

            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsHoSoKhenThuong_TaiLieuDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViId.HasValue && donviDict.TryGetValue(item.DonViId.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
            }
            return (items, totalCount);
        }
        public async Task<IReadOnlyList<DsHoSoKhenThuong_TaiLieuDto>> GetAllAsync(Guid HoSoKtId, CancellationToken cancellationToken = default)
        {
            var dsdonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donviDict = dsdonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            var items = await _context.DsHoSoKhenThuong_TaiLieus
                                .Where(x => x.HoSoKtId == HoSoKtId)
                .AsNoTracking().OrderBy(x => x.NgayTao)
                                        .ProjectTo<DsHoSoKhenThuong_TaiLieuDto>(_mapper.ConfigurationProvider)
                                                        .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DonViId.HasValue && donviDict.TryGetValue(item.DonViId.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
            }
            return items;
        }
        public async Task<DsHoSoKhenThuong_TaiLieuDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dsdonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donviDict = dsdonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var item = await _context.DsHoSoKhenThuong_TaiLieus.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<DsHoSoKhenThuong_TaiLieuDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.DonViId.HasValue) item.TenDonVi = donviDict.GetValueOrDefault(item.DonViId.Value);
            return item;
        }
        public async Task<(bool IsSuccess, string Message, DsHoSoKhenThuong_TaiLieuDto? Data)> ThemTaiLieuAsync(DsHoSoKhenThuong_TaiLieuDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request.File == null || request.File.Length == 0)
                {
                    return (false, "Vui lòng chọn file tài liệu đính kèm hợp lệ.", null);
                }
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx" };
                var fileExtension = Path.GetExtension(request.File.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return (false, "Chỉ cho phép tải lên các định dạng file văn bản (PDF, Word, Excel).", null);
                }
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "KhenThuong");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(request.File.FileName)}";
                var physicalFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(physicalFilePath, FileMode.Create))
                {
                    await request.File.CopyToAsync(stream, cancellationToken);
                }
                var relativePath = $"/Uploads/KhenThuong/{uniqueFileName}";
                var entity = new DsHoSoKhenThuong_TaiLieu
                {
                    Id = Guid.NewGuid(),
                    HoSoKtId = request.HoSoKtId,
                    DonViId = request.DonViId,
                    PhanLoai = request.PhanLoai,
                    TenTaiLieu = string.IsNullOrEmpty(request.TenTaiLieu) ? request.File.FileName : request.TenTaiLieu,
                    FilePath = relativePath,
                    NoiDung = request.NoiDung
                };
                _context.DsHoSoKhenThuong_TaiLieus.Add(entity);
                await _context.SaveChangesAsync(cancellationToken);
                var dto = _mapper.Map<DsHoSoKhenThuong_TaiLieuDto>(entity);
                string message = "Thêm mới thành công!";
                return (true, message, dto);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi hệ thống khi upload file: {ex.Message}", null);
            }
        }
        public async Task<(bool IsSuccess, string Message, DsHoSoKhenThuong_TaiLieuDto? Data)> SuaTaiLieuAsync(DsHoSoKhenThuong_TaiLieuDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var taiLieu = await _context.DsHoSoKhenThuong_TaiLieus
                                            .FirstOrDefaultAsync(x => x.Id == request.Id);
                if (taiLieu == null)
                {
                    return (false, "Không tìm thấy tài liệu cần cập nhật", null);
                }
                if (request.File != null && request.File.Length > 0)
                {
                    var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx" };
                    var fileExtension = Path.GetExtension(request.File.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return (false, "Chỉ cho phép tải lên các định dạng file văn bản (PDF, Word, Excel).", null);
                    }
                    //kiểm tra có lưu tài liệu không rồi xóa tài liệu cũ đi

                    if (!string.IsNullOrEmpty(taiLieu.FilePath))
                    {
                        var path = taiLieu.FilePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                        var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", path);

                        if (File.Exists(physicalPath))
                        {
                            File.Delete(physicalPath);
                        }
                    }
                    //add tài liệu mới

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "KhenThuong");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(request.File.FileName)}";
                    var physicalFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(physicalFilePath, FileMode.Create))
                    {
                        await request.File.CopyToAsync(stream, cancellationToken);
                    }
                    taiLieu.FilePath = $"/Uploads/KhenThuong/{uniqueFileName}";
                    taiLieu.TenTaiLieu = string.IsNullOrEmpty(request.TenTaiLieu) ? request.File.FileName : request.TenTaiLieu;
                }
                else
                {
                    if (!string.IsNullOrEmpty(request.TenTaiLieu))
                    {
                        taiLieu.TenTaiLieu = request.TenTaiLieu;
                    }
                }
                taiLieu.HoSoKtId = request.HoSoKtId;
                taiLieu.DonViId = request.DonViId;
                taiLieu.PhanLoai = request.PhanLoai;
                taiLieu.NoiDung = request.NoiDung;

                await _context.SaveChangesAsync(cancellationToken);
                var dto = _mapper.Map<DsHoSoKhenThuong_TaiLieuDto>(taiLieu);
                string message = "Cập nhật thành công!";
                return (true, message, dto);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi hệ thống khi cập nhật tài liệu: {ex.Message}", null);
            }
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var taiLieu = await _context.DsHoSoKhenThuong_TaiLieus
                    .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

                if (taiLieu == null)
                {
                    return (false, "Không tìm thấy tài liệu cần xóa");
                }

                if (!string.IsNullOrEmpty(taiLieu.FilePath))
                {
                    var relativePath = taiLieu.FilePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                    var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

                    if (File.Exists(physicalPath))
                    {
                        File.Delete(physicalPath);
                    }
                }
                _context.DsHoSoKhenThuong_TaiLieus.Remove(taiLieu);
                await _context.SaveChangesAsync(cancellationToken);

                return (true, "Xóa tài liệu thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
    }
}
