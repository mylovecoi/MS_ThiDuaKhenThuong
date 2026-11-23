using QuanTriService.Dtos.DanhMuc;

namespace QuanTriService.Services.DanhMuc.Interfaces
{
    public interface IDmLoaiHinhKhenThuongService
    {
        Task<(IReadOnlyList<LoaiHinhKhenThuongDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<LoaiHinhKhenThuongDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<LoaiHinhKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, LoaiHinhKhenThuongDto? Data)> SaveAsync(LoaiHinhKhenThuongDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
