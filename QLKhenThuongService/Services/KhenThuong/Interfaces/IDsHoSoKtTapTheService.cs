using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.KhenThuong.Interfaces
{
    public interface IDsHoSoKtTapTheService
    {
        Task<(IReadOnlyList<DsHoSoKhenThuong_TapTheDto> Items, int TotalCount)> GetPagedAsync(Guid HoSoKtId, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsHoSoKhenThuong_TapTheDto>> GetAllAsync(Guid HoSoKtId, CancellationToken cancellationToken = default);
        Task<DsHoSoKhenThuong_TapTheDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsHoSoKhenThuong_TapTheDto? Data)> SaveAsync(DsHoSoKhenThuong_TapTheDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
