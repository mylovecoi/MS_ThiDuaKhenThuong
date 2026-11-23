using QuanTriService.Dtos.Permission;
using QuanTriService.Dtos.System;

namespace QuanTriService.Services.System.Interfaces
{
    public interface IHeThongChungService
    {
        Task<(IReadOnlyList<HeThongChungDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<HeThongChungDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<HeThongChungDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, HeThongChungDto? Data)> SaveAsync(HeThongChungDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
