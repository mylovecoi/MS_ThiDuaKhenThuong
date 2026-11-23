using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuanTriService.DataAccess;
using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.DiaBan;
using QuanTriService.Services.DiaBan.Interfaces;

namespace QuanTriService.Services.DiaBan
{
    public class DiaBanService(QuanTriDbContext context, IMapper mapper) : IDiaBanService
    {
        private readonly QuanTriDbContext _context = context;
        public IMapper _mapper = mapper;

        public async Task<(IReadOnlyList<DanhSachDiaBan> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.DanhSachDiaBans.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(x => EF.Functions.Like(x.TenDiaBan, $"%{search}%"));
            }

            var filtered = await baseQuery.OrderBy(x => x.CapDo).ToListAsync(cancellationToken);
            var all = await _context.DanhSachDiaBans.AsNoTracking().ToListAsync(cancellationToken);
            var mapped = BuildTree(filtered, all);
            var total = mapped.Count;
            var paged = mapped.Skip((pageCurrent - 1) * pageSize).Take(pageSize).ToList();
            return (paged, total);
        }

        public async Task<IReadOnlyList<DanhSachDiaBan>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var all = await _context.DanhSachDiaBans.AsNoTracking().OrderBy(x => x.CapDo).ToListAsync(cancellationToken);
            return BuildTree(all, all);
        }
        public async Task<DiaBanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var all = await _context.DanhSachDiaBans.AsNoTracking().ToListAsync(cancellationToken);
            var item = all.FirstOrDefault(x => x.Id == id);
            return item == null ? null : Map(item, all);
        }
        public async Task<IReadOnlyList<DiaBanDto>> GetChildrenAsync(Guid parentId, CancellationToken cancellationToken = default)
        {
            var all = await _context.DanhSachDiaBans.AsNoTracking().ToListAsync(cancellationToken);
            return all.Where(x => x.MaDiaBanQL == parentId)
                .Select(x => Map(x, all)).ToList();
        }
        public async Task<int> GetNextSortOrderAsync(Guid parentId, CancellationToken cancellationToken = default)
        {
            var max = await _context.DanhSachDiaBans
                .Where(x => x.MaDiaBanQL == parentId)
                .MaxAsync(x => (int?)x.STTSapXep, cancellationToken);
            return (max ?? 0) + 1;
        }

        public async Task<(bool IsSuccess, string Message, DiaBanDto? Data)> CreateAsync(ThemDiaBanRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenDiaBan))
            {
                return (false, "Tên địa danh không được để trống.", null);
            }
            var entity = _mapper.Map<DanhSachDiaBan>(request);
            _context.DanhSachDiaBans.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DiaBanDto>(entity);

            return (true, "Thêm mới địa bàn thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message, DiaBanDto? Data)> UpdateAsync(SuaDiaBanRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenDiaBan))
            {
                return (false, "Tên địa danh không được để trống.", null);
            }
            var entity = await _context.DanhSachDiaBans
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return (false, "Không tìm thấy địa bàn.", null);
            }

            _mapper.Map(request, entity);
            await _context.SaveChangesAsync(cancellationToken);
            var dto = _mapper.Map<DiaBanDto>(entity);

            return (true, "Cập nhật địa bàn thành công!", dto);
        }
        public async Task<(bool IsSuccess, string Message)> DeleteCascadeAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var exists = await _context.DanhSachDiaBans
                .AnyAsync(x => x.Id == id, cancellationToken);

            if (!exists) return (false, "Không tìm thấy địa bàn");

            var allRelations = await _context.DanhSachDiaBans
                .Select(x => new { x.Id, x.MaDiaBanQL })
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var idsToDelete = new HashSet<Guid> { id };
            CollectChildIds(id, allRelations, idsToDelete);

            await _context.DanhSachDiaBans
                .Where(x => idsToDelete.Contains(x.Id))
                .ExecuteDeleteAsync(cancellationToken);

            return (true, "Xóa thành công");
        }
        private static List<DanhSachDiaBan> BuildTree(
            IReadOnlyList<DanhSachDiaBan> filtered,
            IReadOnlyList<DanhSachDiaBan> all)
        {
            var result = new List<DanhSachDiaBan>();
            var added = new HashSet<Guid>();

            foreach (var item in filtered)
            {
                if (added.Add(item.Id))
                {
                    result.Add(item);
                    AddChildren(item.Id, all, result, added);
                }
            }

            return result;
        }

        private static void AddChildren(
            Guid parentId,
            IReadOnlyList<DanhSachDiaBan> all,
            List<DanhSachDiaBan> result,
            HashSet<Guid> added)
        {
            var children = all
                .Where(x => x.MaDiaBanQL == parentId)
                .ToList();

            foreach (var child in children)
            {
                if (added.Add(child.Id))
                {
                    result.Add(child);
                    AddChildren(child.Id, all, result, added);
                }
            }
        }
        private static DiaBanDto Map(DataAccess.Entities.DanhSachDiaBan item, IReadOnlyList<DataAccess.Entities.DanhSachDiaBan> all)
        {
            var parentName = all.FirstOrDefault(x => x.Id == item.MaDiaBanQL)?.TenDiaBan;
            return new DiaBanDto
            {
                Id = item.Id,
                TenDiaBan = item.TenDiaBan,
                CapDo = item.CapDo,
                MaDiaBanQL = item.MaDiaBanQL,
                TenDiaBanQL = parentName
            };
        }
        private static void CollectChildIds(Guid parentId, IEnumerable<dynamic> relations, HashSet<Guid> result)
        {
            var children = relations.Where(x => x.MaDiaBanQL == parentId).Select(x => (Guid)x.Id);
            foreach (var childId in children)
            {
                if (result.Add(childId))
                {
                    CollectChildIds(childId, relations, result);
                }
            }
        }
    }
}

