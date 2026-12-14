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
    public class DsHoSoKhenThuongService(KhenThuongDbContext context,IMapper mapper,IQuanTriApi quanTriApi):IDsHoSoKhenThuongService
    {
        private readonly KhenThuongDbContext _context = context;
        public IMapper _mapper = mapper;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;

        public async Task<(IReadOnlyList<DsHoSoKhenThuongDto> Items, int TotalCount)> GetPagedAsync(Guid MaDonVi,Guid LoaiHinhKtId, string Nam,string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default, bool isCumKhoi = false,
    Guid? maCumKhoi = null)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);

            //var baseQuery = _context.DsHoSoKhenThuongs
            //    .Where(x => x.MaDonVi == MaDonVi)
            //    .Where(x => x.LoaiHinhKtId == LoaiHinhKtId)
            //    .Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai));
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

                baseQuery = baseQuery.Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai));
            }
            else
            {
                baseQuery = baseQuery
                    .Where(x => x.MaDonVi == MaDonVi)
                    .Where(x => x.MaCumKhoi == null)
                    .Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai));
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
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsHoSoKhenThuongDto>(_mapper.ConfigurationProvider)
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
        public async Task<IReadOnlyList<DsHoSoKhenThuongDto>> GetAllAsync(Guid MaDonVi, Guid LoaiHinhKtId,string Nam, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null)
        {
            var dsDonVis = await _quanTriApi.GetDanhSachDonViAsync();
            var donViDict = dsDonVis.ToDictionary(d => d.Id, d => d.TenDonVi);
            var baseQuery = _context.DsHoSoKhenThuongs
                                .Where(x => x.MaDonVi == MaDonVi)
                .Where(x => x.LoaiHinhKtId == LoaiHinhKtId);
            if (!string.IsNullOrEmpty(Nam) && Nam != "ALL" && int.TryParse(Nam, out int namInt))
            {
                baseQuery = baseQuery.Where(x => x.NgayHoSo.HasValue && x.NgayHoSo.Value.Year == namInt);
            }
            if (isCumKhoi)
            {
                baseQuery = baseQuery.Where(x => x.MaCumKhoi != null);

                if (maCumKhoi.HasValue && maCumKhoi.Value != Guid.Empty)
                {
                    var cumKhoiId = maCumKhoi.Value;
                    baseQuery = baseQuery.Where(x => x.MaCumKhoi == cumKhoiId);
                }

                baseQuery = baseQuery.Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai));
            }
            else
            {
                baseQuery = baseQuery
                    .Where(x => x.MaDonVi == MaDonVi)
                    .Where(x => x.MaCumKhoi == null)
                    .Where(x => new[] { "KHENTHUONG", "KTNGANH", "KHENCAOTHUTUONG", "KHENCAOCHUTICHNUOC" }.Contains(x.PhanLoai));
            }
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                                        .ProjectTo<DsHoSoKhenThuongDto>(_mapper.ConfigurationProvider)
                                         .AsNoTracking()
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
        public async Task<(bool IsSuccess, string Message, DsHoSoKhenThuongDto? Data)> CreateAsync(CreateHoSoKhenThuongDto request, CancellationToken cancellationToken = default)
        {
            var entity = _mapper.Map<DsHoSoKhenThuong>(request);
            _context.DsHoSoKhenThuongs.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DsHoSoKhenThuongDto>(entity);
            string message = "Thêm thành công!";
            return (true, message, dto);
        }
        public async Task<(bool IsSuccess, string Message, DsHoSoKhenThuongDto? Data)> UpdateAsync(UpdateHoSoKhenThuongDto request, CancellationToken cancellationToken = default)
        {
               var entity = (await _context.DsHoSoKhenThuongs
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken));
                if (entity == null)
                {
                    return (false, "Không tìm thấy hồ sơ cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
                await _context.SaveChangesAsync(cancellationToken);
                var dto = _mapper.Map<DsHoSoKhenThuongDto>(entity);
            string message =  "Cập nhật thành công!";
            return (true, message, dto);
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedRows = await _context.DsHoSoKhenThuongs
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);
                

                if (deletedRows == 0)
                    return (false, "Không tìm thấy hồ sơ khen thưởng");

                return (true, "Xóa thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(bool IsSuccess, string Message)> ChuyenHoSoAsync(ChuyenHoSoDto request, CancellationToken cancellationToken=default)
        {
            var hoSo = await _context.DsHoSoKhenThuongs
                            .FirstOrDefaultAsync(x=>x.Id == request.Id, cancellationToken);
            if (hoSo == null)
            {
                return (false, "Không tìm thấy hồ sơ.");
            }
            hoSo.TrangThai = "CD";
            hoSo.ThoiGian = DateTime.UtcNow.AddHours(7);
            hoSo.DonViNhanId =request.DonViNhanId;
            hoSo.LyDo = null;
            await _context.SaveChangesAsync(cancellationToken);

            return (true, "Chuyển thành công");
        }
        public async Task<IReadOnlyList<LyDoDto>> LayLyDoAsync(LyDoDto request, CancellationToken cancellationToken = default)
        {
            var hoSo = await _context.DsHoSoKhenThuongs
                            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (hoSo == null)
            {
                return new List<LyDoDto>
        {
            new LyDoDto
            {
                LyDo = "Không tìm thấy hồ sơ"
            }
        };
            }
            var result = new List<LyDoDto>
                            {
                                new LyDoDto
                                    {
                                        LyDo = hoSo.LyDo
                                    }
                            };

            return result;
        }
    }
}
