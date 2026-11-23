
using QuanTriService.Dtos.TaiKhoan;

namespace QuanTriService.Services.TaiKhoan.Interfaces
{
    public interface ITaiKhoanService
    {
        Task<(IReadOnlyList<TaiKhoanDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TaiKhoanDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TaiKhoanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, TaiKhoanDto? Data)> CreateAsync(ThemTaiKhoanRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, TaiKhoanDto? Data)> UpdateAsync(SuaTaiKhoanRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> IsTiepNhan(Guid MaDonVi,CancellationToken cancellationToken = default);
    }
}
