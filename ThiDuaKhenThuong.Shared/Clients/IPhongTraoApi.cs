

using Refit;
using ThiDuaKhenThuong.Shared.DTOs;

namespace ThiDuaKhenThuong.Shared.Clients
{
   public interface IPhongTraoApi
    {
        [Get("api/phong-trao-thi-dua")]
        Task<List<KhenThuongPhongTraoDto>> GetPagePTAsync(CancellationToken cancellationToken = default);
        [Get("api/phong-trao-thi-dua/options")]
        Task<List<KhenThuongPhongTraoDto>> GetDanhSachPTAsync(CancellationToken cancellationToken = default);
    }
}
