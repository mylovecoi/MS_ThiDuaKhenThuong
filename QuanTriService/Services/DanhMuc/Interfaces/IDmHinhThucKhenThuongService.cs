using QuanTriService.Dtos.DanhMuc;

namespace QuanTriService.Services.DanhMuc.Interfaces
{
    public interface IDmHinhThucKhenThuongService
    {
        Task<(IReadOnlyList<HinhThucKhenThuongDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<HinhThucKhenThuongDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<HinhThucKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, HinhThucKhenThuongDto? Data)> SaveAsync(HinhThucKhenThuongDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
