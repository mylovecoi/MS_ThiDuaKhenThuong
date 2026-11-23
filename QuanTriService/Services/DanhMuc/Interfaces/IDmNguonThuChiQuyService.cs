using QuanTriService.Dtos.DanhMuc;

namespace QuanTriService.Services.DanhMuc.Interfaces
{
    public interface IDmNguonThuChiQuyService
    {
        Task<(IReadOnlyList<NguonThuChiQuyDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<NguonThuChiQuyDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<NguonThuChiQuyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, NguonThuChiQuyDto? Data)> SaveAsync(NguonThuChiQuyDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
