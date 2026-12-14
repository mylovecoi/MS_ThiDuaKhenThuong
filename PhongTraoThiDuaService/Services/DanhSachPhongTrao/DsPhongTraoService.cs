using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PhongTraoThiDuaService.DataAccess;
using PhongTraoThiDuaService.DataAccess.Entities;
using PhongTraoThiDuaService.Dtos.DanhSachPhongTrao;
using PhongTraoThiDuaService.Services.DanhSachPhongTrao.Interfaces;
using ThiDuaKhenThuong.Shared.Auth;
using ThiDuaKhenThuong.Shared.Clients;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PhongTraoThiDuaService.Services.DanhSachPhongTrao
{
    public class DsPhongTraoService(
        PhongTraoDbContext context,
        IMapper mapper,
        IQuanTriApi quanTriApi,
        ICurrentUserService currentUser) : IDsPhongTraoService
    {

        private readonly PhongTraoDbContext _context = context;
        public IMapper _mapper = mapper;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        private readonly ICurrentUserService _currentUser = currentUser;

        public async Task<(IReadOnlyList<DsPhongTraoDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var baseQuery = _context.DsPhongTraoThiDuas.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => (x.NoiDung != null && x.NoiDung.Contains(search)) || (x.PhamViApDung != null && x.PhamViApDung.Contains(search))
                || (x.PhuongThucToChuc != null && x.PhuongThucToChuc.Contains(search)) || (x.SoQD != null && x.SoQD.Contains(search)) || (x.NgayQD.HasValue && x.NgayQD.Value.ToString().Contains(search)));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsPhongTraoDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.MaDonVi.HasValue && donViDict.TryGetValue(item.MaDonVi.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
            }

            return (items, totalCount);
        }
        public async Task<IReadOnlyList<DsPhongTraoDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var items = await _context.DsPhongTraoThiDuas.AsNoTracking().OrderBy(x => x.NgayTao)
                                        .ProjectTo<DsPhongTraoDto>(_mapper.ConfigurationProvider)
                                                        .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.MaDonVi.HasValue && donViDict.TryGetValue(item.MaDonVi.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
            }
            return items;
        }
        public async Task<DsPhongTraoDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var item = await _context.DsPhongTraoThiDuas.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<DsPhongTraoDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.MaDonVi.HasValue) item.TenDonVi = donViDict.GetValueOrDefault(item.MaDonVi.Value);
            return item;
        }
        public async Task<(bool IsSuccess, string Message, DsPhongTraoDto? Data)> SaveAsync(ThemDsPhongTraoDto request, CancellationToken cancellationToken = default)
        {
               var entity = _mapper.Map<DsPhongTraoThiDua>(request);
                _context.DsPhongTraoThiDuas.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DsPhongTraoDto>(entity);

            string message = "Thêm mới thành công!";
            return (true, message, dto);
        }
        public async Task<(bool IsSuccess, string Message, DsPhongTraoDto? Data)> UpdateAsync(SuaDsPhongTraoDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.DsPhongTraoThiDuas.AsNoTracking().Where(x => x.Id == request.Id)
                                        .FirstOrDefaultAsync(cancellationToken);
            if (entity == null)
            {
                return (false, "Không tìm thấy phong trào cần cập nhật.", null);
            }
            _mapper.Map(request, entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DsPhongTraoDto>(entity);

            string message = "Cập nhật thành công!";
            return (true, message, dto);
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedRows = await _context.DsPhongTraoThiDuas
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
        public async Task<(bool IsSuccess, string Message, ThemTaiLieuDto? Data)> ThemTaiLieuAsync(ThemTaiLieuDto request, CancellationToken cancellationToken = default)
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
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "PhongTrao");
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
            var relativePath = $"/Uploads/PhongTrao/{uniqueFileName}";

            var entity = new DsPhongTraoThiDua_TaiLieu
            {
                Id = Guid.NewGuid(),
                PhongTraoId = request.PhongTraoId,
                MaDonVi = request.MaDonVi,
                GiaiDoan = request.GiaiDoan,
                PhanLoai = request.PhanLoai,
                SoKyHieu = request.SoKyHieu,
                NgayBanHanh = request.NgayBanHanh,
                TenTaiLieu = string.IsNullOrEmpty(request.TenTaiLieu) ? request.File.FileName : request.TenTaiLieu,
                FilePath = relativePath,
                NoiDung= request.NoiDung
            };
            _context.DsPhongTraoThiDua_TaiLieus.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
                var dto = _mapper.Map<ThemTaiLieuDto>(entity);
                string message ="Thêm mới thành công!";
                return (true, message, dto);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi hệ thống khi upload file: {ex.Message}", null);
            }
        }
        public async Task<(bool IsSuccess, string Message)> XoaTaiLieuAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var taiLieu = await _context.DsPhongTraoThiDua_TaiLieus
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
                _context.DsPhongTraoThiDua_TaiLieus.Remove(taiLieu);
                await _context.SaveChangesAsync(cancellationToken);

                return (true, "Xóa tài liệu thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(IReadOnlyList<ToChucPhongTraoDto> Items, int TotalCount)> ToChucPhongTrao(string? search, int pageSize, int pageCurrent, Guid PhongTraoId, Guid MaDonVi, string GiaiDoan, CancellationToken cancellationToken = default)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var baseQuery = _context.DsPhongTraoThiDua_TaiLieus.Where(x => x.PhongTraoId == PhongTraoId)
                                                                .Where(x=>x.GiaiDoan ==GiaiDoan);
            bool isSsaOrSoNoiVu = _currentUser.IsSsaOrSoNoiVu;
            if (!isSsaOrSoNoiVu)
            {
                var userDonViId = _currentUser.DonViId;
                if (userDonViId.HasValue)
                {
                    baseQuery = baseQuery.Where(x => x.MaDonVi == userDonViId.Value);
                }
                else
                {
                    baseQuery = baseQuery.Where(x => x.MaDonVi == MaDonVi);
                }
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x =>
                        (x.TenTaiLieu != null && x.TenTaiLieu.Contains(search!)) ||
                        (x.NoiDung != null && x.NoiDung.Contains(search!))
                    );
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<ToChucPhongTraoDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.MaDonVi.HasValue && donViDict.TryGetValue(item.MaDonVi.Value, out var tenDonVi))
                {
                    item.TenDonVi = tenDonVi;
                }
            }

            return (items, totalCount);

        }
    }
}
