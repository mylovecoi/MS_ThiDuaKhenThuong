using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.KhenThuong.Interfaces
{
    public interface IDsHoSoKtCaNhanService
    {
        Task<(IReadOnlyList<DsHoSoKhenThuong_CaNhanDto> Items, int TotalCount)> GetPagedAsync(Guid HoSoKtId, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsHoSoKhenThuong_CaNhanDto>> GetAllAsync(Guid HoSoKtId, CancellationToken cancellationToken = default);
        Task<DsHoSoKhenThuong_CaNhanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsHoSoKhenThuong_CaNhanDto? Data)> SaveAsync(DsHoSoKhenThuong_CaNhanDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
