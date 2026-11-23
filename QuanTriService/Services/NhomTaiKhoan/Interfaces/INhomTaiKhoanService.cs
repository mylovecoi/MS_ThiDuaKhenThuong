using QuanTriService.Dtos.NhomTaiKhoan;
using QuanTriService.Dtos.NhomTaiKhoan_PhanQuyen;

namespace QuanTriService.Services.DsNhomTaiKhoan.Interfaces
{
    public interface INhomTaiKhoanService
    {
        Task<(IReadOnlyList<NhomTaiKhoanDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<NhomTaiKhoanDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<NhomTaiKhoanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, NhomTaiKhoanDto? Data)> CreateAsync(ThemNhomTaiKhoanRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, NhomTaiKhoanDto? Data)> UpdateAsync(SuaNhomTaiKhoanRequest request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        Task<(bool IsSuccess, string Message, NhomTaiKhoanPhanQuyenDto? Data)> PhanQuyenAsync(UpsertNhomTaiKhoanPhanQuyenRequest request, CancellationToken cancellationToken = default);
    }
}
