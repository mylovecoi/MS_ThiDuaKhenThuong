using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Services.KhenThuong.Interfaces
{
    public interface IDsHoSoKhenThuongService
    {
        Task<(IReadOnlyList<DsHoSoKhenThuongDto> Items, int TotalCount)> GetPagedAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default, bool isCumKhoi = false,
    Guid? maCumKhoi = null);
        Task<IReadOnlyList<DsHoSoKhenThuongDto>> GetAllAsync(Guid MaDonVi, Guid LoaiHinhKtId, string Nam, CancellationToken cancellationToken = default, bool isCumKhoi = false,Guid? maCumKhoi = null);
        Task<DsHoSoKhenThuongDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsHoSoKhenThuongDto? Data)> CreateAsync(CreateHoSoKhenThuongDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsHoSoKhenThuongDto? Data)> UpdateAsync(UpdateHoSoKhenThuongDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> ChuyenHoSoAsync(ChuyenHoSoDto request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<LyDoDto>> LayLyDoAsync(LyDoDto request, CancellationToken cancellationToken = default);

    }
}
