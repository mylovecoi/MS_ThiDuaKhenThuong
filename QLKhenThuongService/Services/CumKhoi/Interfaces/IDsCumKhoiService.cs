using QLKhenThuongService.Dtos.CumKhoi;
using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.CumKhoi.Interfaces
{
    public interface IDsCumKhoiService
    {
        Task<(IReadOnlyList<DsCumKhoiDto> Items, int TotalCount)> GetPagedAsync( string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsCumKhoiDto>> GetAllAsync( CancellationToken cancellationToken = default);
        Task<DsCumKhoiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsCumKhoiDto? Data)> SaveAsync(DsCumKhoiDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<DsCumKhoi_ChiTietDto> Items, int TotalCount)> GetPagedDonViCumKhoiAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsCumKhoi_ChiTietDto>> GetAllDonViCumKhoiAsync(CancellationToken cancellationToken = default);
        Task<DsCumKhoi_ChiTietDto?> GetDonViCumKhoiByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsCumKhoi_ChiTietDto? Data)> SaveDonViCUmKhoiAsync(DsCumKhoi_ChiTietDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteDonViAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
