using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.NhomTaiKhoan;
using QuanTriService.Dtos.NhomTaiKhoan_PhanQuyen;
using QuanTriService.Dtos.TaiKhoan;
using QuanTriService.Services.DsNhomTaiKhoan.Interfaces;

namespace QuanTriService.Services.DsNhomTaiKhoan
{
    public class NhomTaiKhoanService(QuanTriDbContext context, IMapper mapper):INhomTaiKhoanService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;

        public async Task<(IReadOnlyList<NhomTaiKhoanDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)

        {
            var baseQuery = _context.NhomTaiKhoans.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x=>x.TenNhomChucNang != null && x.TenNhomChucNang.Contains(search));
            }
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var parentNames = await _context.NhomTaiKhoans.AsNoTracking().Select(x => new { x.Id, x.TenNhomChucNang }).ToDictionaryAsync(x => x.Id, x => x.TenNhomChucNang, cancellationToken);
            var items = await baseQuery
                .Skip((pageCurrent - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new NhomTaiKhoanDto
                {
                    Id = x.Id,
                    TenNhomChucNang = x.TenNhomChucNang,
                    GhiChu = x.GhiChu,
                }).ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<NhomTaiKhoanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var item = await _context.NhomTaiKhoans.AsNoTracking().Where(x => x.Id == id).Select(x => new NhomTaiKhoanDto
            {
                Id = x.Id,
                TenNhomChucNang = x.TenNhomChucNang,
                GhiChu = x.GhiChu
            }).FirstOrDefaultAsync(cancellationToken);

            return item;
        }
        public async Task<IReadOnlyList<NhomTaiKhoanDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.NhomTaiKhoans.AsNoTracking()
                .Select(x => new NhomTaiKhoanDto
                {
                    Id = x.Id,
                    TenNhomChucNang = x.TenNhomChucNang,
                    GhiChu = x.GhiChu
                }).ToListAsync(cancellationToken);


            return items;
        }

        public async Task<(bool IsSuccess, string Message, NhomTaiKhoanDto? Data)> CreateAsync(ThemNhomTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenNhomChucNang))
            {
                return (false, "Tên nhóm tài khoản không được để trống.", null);
            }
            var entity = _mapper.Map<NhomTaiKhoan>(request);
            _context.NhomTaiKhoans.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<NhomTaiKhoanDto>(entity);

            return (true, "Thêm mới nhóm tài khoản thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message, NhomTaiKhoanDto? Data)> UpdateAsync(SuaNhomTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenNhomChucNang))
            {
                return (false, "Tên nhóm tài khoản không được để trống.", null);
            }
            var entity = await _context.NhomTaiKhoans
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return (false, "Không tìm thấy nhóm tài khoản.", null);
            }

            _mapper.Map(request, entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<NhomTaiKhoanDto>(entity);

            return (true, "Cập nhật nhóm tài khoản thành công!", dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _context.NhomTaiKhoans
                    .AnyAsync(x => x.Id == id, cancellationToken);

                if (!exists)
                    return (false, "Không tìm thấy nhóm tài khoản");
                await _context.NhomTaiKhoans
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return (true, "Xóa thành công");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return (false, $"Xóa thất bại: {ex.Message}");
            }
        }
        public async Task<(bool IsSuccess, string Message, NhomTaiKhoanPhanQuyenDto? Data)> PhanQuyenAsync(UpsertNhomTaiKhoanPhanQuyenRequest request, CancellationToken cancellationToken = default)
        {
            if (request.NhomTaiKhoanID == Guid.Empty || request.PermissionID == Guid.Empty)
            {
                return (false, "Thông tin Nhóm tài khoản hoặc Chức năng không hợp lệ.", null);
            }
            bool hasAnyPermission = request.Index || request.Create || request.Edit ||
                             request.Delete || request.TiepNhan || request.XuLy || request.Approve;

            var existingEntity = await _context.NhomTaiKhoan_PhanQuyens
                                .FirstOrDefaultAsync(x => x.NhomTaiKhoanID == request.NhomTaiKhoanID
                               && x.PermissionID == request.PermissionID,
                             cancellationToken);
            if (existingEntity != null)
            {
                if (!hasAnyPermission)
                {
                    _context.NhomTaiKhoan_PhanQuyens.Remove(existingEntity);
                    await _context.SaveChangesAsync(cancellationToken);
                    return (true, "Đã thu hồi toàn bộ quyền của chức năng này!", null);
                }

                _mapper.Map(request, existingEntity);
                _context.NhomTaiKhoan_PhanQuyens.Update(existingEntity);
            }
            else
            {
                if (!hasAnyPermission)
                {
                    return (true, "Không có quyền nào được gán.", null);
                }


                existingEntity = _mapper.Map<NhomTaiKhoan_PhanQuyen>(request);
                await _context.NhomTaiKhoan_PhanQuyens.AddAsync(existingEntity, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var dto = _mapper.Map<NhomTaiKhoanPhanQuyenDto>(existingEntity);
            return (true, "Cập nhật phân quyền thành công!", dto);
        }
    }
}

