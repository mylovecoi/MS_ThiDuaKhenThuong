using QuanTriService.Dtos.DanhMuc;

namespace QuanTriService.Services.DanhMuc.Interfaces
{
    public interface IDmNhomPhanLoaiService
    {
        Task<(IReadOnlyList<NhomPhanLoaiDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<NhomPhanLoaiDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<NhomPhanLoaiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, NhomPhanLoaiDto? Data)> SaveAsync(NhomPhanLoaiDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
