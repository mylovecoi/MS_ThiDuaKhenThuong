using Refit;
using ThiDuaKhenThuong.Shared.DTOs;

namespace ThiDuaKhenThuong.Shared.Clients
{
    public interface IQuanTriApi
    {
        [Get("/api/danh-muc/don-vi/options")]
        Task<List<DsDonViDto>> GetDanhSachDonViAsync();

        [Get("/api/danh-muc/don-vi/lay-don-vi")]
        Task<List<DsDonViDto>> GetDonViAsync();

        [Get("/api/danh-muc/don-vi/{id}")]
        Task<DsDonViDto> GetDonViByIdAsync(Guid id);

        [Get("/api/danh-muc/hinh-thuc-khen-thuong/options")]
        Task<List<DmHinhThucKtDto>> GetDanhSachHinhThucKtAsync();

        [Get("/api/system/cau-hinh-he-thong/options")]
        Task<List<HeThongChungDto>> GetHeThongAsync();

        [Get("/api/he-thong/tai-khoan/IsTiepNhan")]
        Task<bool> IsTiepNhan(Guid MaDonVi, CancellationToken cancellationToken=default);

        //Tài khoản
        [Get("api/he-thong/tai-khoan/options")]
        Task<List<DsTaiKhoanDto>> GetDanhSachTaiKhoanAsync();
    }
}
