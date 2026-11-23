using QuanTriService.Dtos.DanhMuc;

namespace QuanTriService.Services.DanhMuc.Interfaces
{
    public interface IDmHinhThucThiDuaService
    {
        Task<(IReadOnlyList<HinhThucThiDuaDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<HinhThucThiDuaDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<HinhThucThiDuaDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, HinhThucThiDuaDto? Data)> SaveAsync(HinhThucThiDuaDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
