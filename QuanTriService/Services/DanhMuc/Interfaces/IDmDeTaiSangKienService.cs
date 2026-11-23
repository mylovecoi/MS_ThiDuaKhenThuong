
using QuanTriService.Dtos.DanhMuc;


namespace QuanTriService.Services.DanhMuc.Interfaces
{
    public interface IDmDeTaiSangKienService
    {
        Task<(IReadOnlyList<DeTaiSangKienDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DeTaiSangKienDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DeTaiSangKienDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DeTaiSangKienDto? Data)> SaveAsync(DeTaiSangKienDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
