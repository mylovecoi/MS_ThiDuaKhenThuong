
using QuanTriService.Dtos.Permission;

namespace QuanTriService.Services.Permissions
{
    public interface IPermissionService
    {
        Task<(IReadOnlyList<PermissionDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<PermissionDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PermissionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, PermissionDto? Data)> CreateAsync(ThemPermissionRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, PermissionDto? Data)> UpdateAsync(SuaPermissionRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
