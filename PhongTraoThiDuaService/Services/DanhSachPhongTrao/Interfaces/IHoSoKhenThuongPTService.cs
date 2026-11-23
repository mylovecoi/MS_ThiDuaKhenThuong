using PhongTraoThiDuaService.Dtos.DanhSachPhongTrao;

namespace PhongTraoThiDuaService.Services.DanhSachPhongTrao.Interfaces
{
    public interface IHoSoKhenThuongPTService
    {
        Task<(IReadOnlyList<DsPhongTraoDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsPhongTraoDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DsPhongTraoDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsPhongTraoDto? Data)> SaveAsync(DsPhongTraoDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
