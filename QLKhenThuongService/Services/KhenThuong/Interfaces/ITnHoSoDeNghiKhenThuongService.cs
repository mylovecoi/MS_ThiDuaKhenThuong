using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.KhenThuong.Interfaces
{
    public interface ITnHoSoDeNghiKhenThuongService
    {
        Task<(IReadOnlyList<DsHoSoKhenThuongDto> Items, int TotalCount)> GetPagedAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null);
        Task<IReadOnlyList<DsHoSoKhenThuongDto>> GetAllAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, CancellationToken cancellationToken = default, bool isCumKhoi = false, Guid? maCumKhoi = null);
        Task<DsHoSoKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> TraHoSoAsync(Guid Id,string? LyDo ,CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> ChuyenHoSoAsync(ChuyenHoSoDto request,CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> XuLyHoSoAsync(XuLyHoSoDto request,CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> NhanHoSoAsync(ChuyenHoSoDto request,CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsHoSoKhenThuong_XuLyDto>> QuaTrinhXuLyHoSo(Guid Id, CancellationToken cancellationToken = default);
    }
}
