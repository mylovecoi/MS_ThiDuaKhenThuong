using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.KhenThuong.Interfaces
{
    public interface IXdHoSoDeNghiKhenThuongService
    {
        Task<(IReadOnlyList<DsHoSoKhenThuongDto> Items, int TotalCount)> GetPagedAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null);
        Task<IReadOnlyList<DsHoSoKhenThuongDto>> GetAllAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null);
        Task<DsHoSoKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> TraHoSoAsync(Guid Id, string? LyDo, CancellationToken cancellationToken = default);
    }
}
