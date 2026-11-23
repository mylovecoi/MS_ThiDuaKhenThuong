using QLKhenThuongService.Dtos.CumKhoi;
using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.CumKhoi.Interfaces
{
    public interface IDsCumKhoiService
    {
        Task<(IReadOnlyList<DsCumKhoiDto> Items, int TotalCount)> GetPagedAsync(Guid MaDonVi,  string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsCumKhoiDto>> GetAllAsync(Guid MaDonVi, CancellationToken cancellationToken = default);
        Task<DsCumKhoiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsCumKhoiDto? Data)> SaveAsync(DsCumKhoiDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
