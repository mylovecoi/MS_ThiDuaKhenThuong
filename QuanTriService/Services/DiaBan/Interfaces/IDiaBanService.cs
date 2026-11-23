using QuanTriService.Common;
using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.DiaBan;

namespace QuanTriService.Services.DiaBan.Interfaces
{
    public interface IDiaBanService
    {

        Task<(IReadOnlyList<DanhSachDiaBan> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DanhSachDiaBan>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DiaBanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DiaBanDto>> GetChildrenAsync(Guid parentId, CancellationToken cancellationToken = default);
        Task<int> GetNextSortOrderAsync(Guid parentId, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DiaBanDto? Data)> CreateAsync(ThemDiaBanRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DiaBanDto? Data)> UpdateAsync(SuaDiaBanRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteCascadeAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
