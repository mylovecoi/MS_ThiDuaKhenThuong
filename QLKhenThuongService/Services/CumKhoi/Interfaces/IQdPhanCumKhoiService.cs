using QLKhenThuongService.Dtos.CumKhoi;

namespace QLKhenThuongService.Services.CumKhoi.Interfaces
{
    public interface IQdPhanCumKhoiService
    {
        Task<(IReadOnlyList<QdPhanCumKhoiDto> Items, int TotalCount)> GetPagedAsync( string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<QdPhanCumKhoiDto>> GetAllAsync( CancellationToken cancellationToken = default);
        Task<QdPhanCumKhoiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, QdPhanCumKhoiDto? Data)> SaveAsync(QdPhanCumKhoiDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
