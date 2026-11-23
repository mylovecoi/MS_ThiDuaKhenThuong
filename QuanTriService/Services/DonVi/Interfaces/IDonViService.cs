using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.DonVi;

namespace QuanTriService.Services.DonVi.Interfaces
{
    public interface IDonViService
    {
        Task<(IReadOnlyList<DonViDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DonViDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DonViDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DonViDto? Data)> CreateAsync(ThemDonViRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DonViDto? Data)> UpdateAsync(SuaDonViRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DonViDto>> GetDonViAsync(string? ChucNang = null,CancellationToken cancellationToken = default);
    }
}
