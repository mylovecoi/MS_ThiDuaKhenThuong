using QLKhenThuongService.Dtos.CumKhoi;

namespace QLKhenThuongService.Services.CumKhoi.Interfaces
{
    public interface IDsPhongTraoThiDuaCumKhoiService
    {
        Task<(IReadOnlyList<DsPhongTraoThiDuaCumKhoiDto> Items, int TotalCount)> GetPagedAsync(string? search, int pageSize, int pageCurrent, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DsPhongTraoThiDuaCumKhoiDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DsPhongTraoThiDuaCumKhoiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsPhongTraoThiDuaCumKhoiDto? Data)> SaveAsync(ThemDsPhongTraoCumKhoiDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message, DsPhongTraoThiDuaCumKhoiDto? Data)> UpdateAsync(SuaDsPhongTraoCumKhoiDto request, CancellationToken cancellationToken = default);
        Task<(bool IsSuccess, string Message)> DeleteAsync(Guid id, CancellationToken cancellationToken = default);


        //Task<(bool IsSuccess, string Message, ThemTaiLieuDto? Data)> ThemTaiLieuAsync(ThemTaiLieuDto request, CancellationToken cancellationToken = default);
        //Task<(bool IsSuccess, string Message)> XoaTaiLieuAsync(Guid id, CancellationToken cancellationToken = default);

        //Task<(IReadOnlyList<ToChucPhongTraoDto> Items, int TotalCount)> ToChucPhongTrao(string? search, int pageSize, int pageCurrent, Guid PhongTraoId, Guid MaDonVi, string GiaiDoan, CancellationToken cancellationToken = default);
    }
}
