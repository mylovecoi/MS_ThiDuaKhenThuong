using PhongTraoThiDuaService.Dtos.DanhSachPhongTrao;

namespace PhongTraoThiDuaService.Services.DanhSachPhongTrao.Interfaces
{
    public interface IDsPhongTraoService
    {
        Task<(IReadOnlyList<DsPhongTraoDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsPhongTraoDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DsPhongTraoDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsPhongTraoDto? Data)> SaveAsync(ThemDsPhongTraoDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsPhongTraoDto? Data)> UpdateAsync(SuaDsPhongTraoDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);


        Task<(bool IsSuccess, string Message, ThemTaiLieuDto? Data)> ThemTaiLieuAsync(ThemTaiLieuDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> XoaTaiLieuAsync(Guid id, CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<ToChucPhongTraoDto> Items, int TotalCount)> ToChucPhongTrao(string? search, int pageSize, int pageCurrent, Guid PhongTraoId, Guid MaDonVi, string GiaiDoan, CancellationToken cancellationToken = default);
    }
}
