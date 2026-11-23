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
    public class DsHoSoKtCaNhanService(KhenThuongDbContext context,IMapper mapper,IQuanTriApi quanTriApi):IDsHoSoKtCaNhanService
    {
        private readonly KhenThuongDbContext _context = context;
        private readonly IQuanTriApi _quanTriApi = quanTriApi;
        public IMapper _mapper = mapper;
        public async Task<(IReadOnlyList<DsHoSoKhenThuong_CaNhanDto> Items, int TotalCount)> GetPagedAsync(Guid HoSoKtId, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {

            var dsHinhThucKT = await _quanTriApi.GetDanhSachHinhThucKtAsync();
            var HinhThucKTDict = dsHinhThucKT.ToDictionary(d => d.Id, d => d.TenHinhThucKT);
            var baseQuery = _context.DsHoSoKhenThuong_CaNhans
                .Where(x => x.HoSoKtId == HoSoKtId);

            if (!string.IsNullOrWhiteSpace(search))
            {

                baseQuery = baseQuery.Where(x =>
                    (x.TenDoiTuong != null && x.TenDoiTuong.Contains(search)) ||
                    (x.SoCanCuoc != null && x.SoCanCuoc.Contains(search)) ||
                    (x.TenPhongBan != null && x.TenPhongBan.Contains(search))
                );
            }

            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var items = await baseQuery.OrderBy(x => x.NgayTao)
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<DsHoSoKhenThuong_CaNhanDto>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DanhHieuKtId.HasValue && HinhThucKTDict.TryGetValue(item.DanhHieuKtId.Value, out var tenHinhThucKt))
                {
                    item.TenDanhHieuKt = tenHinhThucKt;
                }
            }
            return (items, totalCount);
        }
        public async Task<IReadOnlyList<DsHoSoKhenThuong_CaNhanDto>> GetAllAsync(Guid HoSoKtId, CancellationToken cancellationToken = default)
        {
            var dsHinhThucKT = await _quanTriApi.GetDanhSachHinhThucKtAsync();
            var HinhThucKTDict = dsHinhThucKT.ToDictionary(d => d.Id, d => d.TenHinhThucKT);

            var items = await _context.DsHoSoKhenThuong_CaNhans
                                .Where(x => x.HoSoKtId == HoSoKtId)
                .AsNoTracking().OrderBy(x => x.NgayTao)
                                        .ProjectTo<DsHoSoKhenThuong_CaNhanDto>(_mapper.ConfigurationProvider)
                                                        .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                if (item.DanhHieuKtId.HasValue && HinhThucKTDict.TryGetValue(item.DanhHieuKtId.Value, out var tenHinhThucKt))
                {
                    item.TenDanhHieuKt = tenHinhThucKt;
                }
            }
            return items;
        }
        public async Task<DsHoSoKhenThuong_CaNhanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dshinhThucKts = await _quanTriApi.GetDanhSachHinhThucKtAsync();
            var hinhThucKtDict = dshinhThucKts.ToDictionary(d => d.Id, d => d.TenHinhThucKT);
            var item = await _context.DsHoSoKhenThuong_CaNhans.AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<DsHoSoKhenThuong_CaNhanDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            if (item != null && item.DanhHieuKtId.HasValue) item.TenDanhHieuKt = hinhThucKtDict.GetValueOrDefault(item.DanhHieuKtId.Value);
            return item;
        }
        public async Task<(bool IsSuccess, string Message, DsHoSoKhenThuong_CaNhanDto? Data)> SaveAsync(DsHoSoKhenThuong_CaNhanDto request, CancellationToken cancellationToken = default)
        {

            bool isUpdate = request.Id.HasValue && request.Id.Value != Guid.Empty;
            DsHoSoKhenThuong_CaNhan? entity;
            if (isUpdate)
            {
                entity = (await _context.DsHoSoKhenThuong_CaNhans
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken));

                if (entity == null)
                {
                    return (false, "Không tìm thấy hồ sơ cần cập nhật.", null);
                }
                _mapper.Map(request, entity);
            }
            else
            {
                entity = _mapper.Map<DsHoSoKhenThuong_CaNhan>(request);
                _context.DsHoSoKhenThuong_CaNhans.Add(entity);
            }
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DsHoSoKhenThuong_CaNhanDto>(entity);

            string message = isUpdate ? "Cập nhật thành công!" : "Thêm mới thành công!";
            return (true, message, dto);
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedRows = await _context.DsHoSoKhenThuong_CaNhans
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
    }
}
