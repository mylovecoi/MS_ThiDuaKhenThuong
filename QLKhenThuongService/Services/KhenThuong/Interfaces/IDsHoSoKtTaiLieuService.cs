using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.KhenThuong.Interfaces
{
    public interface IDsHoSoKtTaiLieuService
    {
        Task<(IReadOnlyList<DsHoSoKhenThuong_TaiLieuDto> Items, int TotalCount)> GetPagedAsync(Guid HoSoKtId, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsHoSoKhenThuong_TaiLieuDto>> GetAllAsync(Guid HoSoKtId, CancellationToken cancellationToken = default);
        Task<DsHoSoKhenThuong_TaiLieuDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsHoSoKhenThuong_TaiLieuDto? Data)> ThemTaiLieuAsync(DsHoSoKhenThuong_TaiLieuDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsHoSoKhenThuong_TaiLieuDto? Data)> SuaTaiLieuAsync(DsHoSoKhenThuong_TaiLieuDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
