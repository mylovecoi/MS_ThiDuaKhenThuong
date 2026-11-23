using Refit;
using ThiDuaKhenThuong.Shared.DTOs;

namespace ThiDuaKhenThuong.Shared.Clients
{
    public interface IKhenThuongApi
    {
        // ==================== HỒ SƠ CHUNG ====================
        [Get("/api/ho-so-de-nghi-khen-thuong/options")]
        Task<List<HoSoKhenThuongDto>> GetDanhSachKtAsync(CancellationToken cancellationToken = default);

        [Post("/api/ho-so-de-nghi-khen-thuong")]
        Task<Common.ApiResponse<HoSoKhenThuongDto>> SaveHoSoKtAsync([Body] HoSoKhenThuongDto request, CancellationToken cancellationToken = default);

        [Delete("/api/ho-so-de-nghi-khen-thuong/{id}")]
        Task<Common.ApiResponse> DelHoSoKtAsync(Guid id, CancellationToken cancellationToken = default);


        // ==================== CÁ NHÂN ====================
        [Get("/api/ho-so-de-nghi-khen-thuong/ca-nhan/options")]
        Task<List<HoSoKhenThuong_CaNhanDto>> GetDanhSachKtCaNhanAsync(CancellationToken cancellationToken = default);

        [Post("/api/ho-so-de-nghi-khen-thuong/ca-nhan")]
        Task<Common.ApiResponse<HoSoKhenThuong_CaNhanDto>> SaveHoSoKtCaNhanAsync([Body] HoSoKhenThuong_CaNhanDto request, CancellationToken cancellationToken = default);

        [Delete("/api/ho-so-de-nghi-khen-thuong/ca-nhan/{id}")]
        Task<Common.ApiResponse> DelHoSoKtCaNhanAsync(Guid id, CancellationToken cancellationToken = default);


        // ==================== TẬP THỂ ====================
        [Get("/api/ho-so-de-nghi-khen-thuong/tap-the/options")]
        Task<List<HoSoKhenThuong_TapTheDto>> GetDanhSachKtTapTheAsync(CancellationToken cancellationToken = default);

        [Post("/api/ho-so-de-nghi-khen-thuong/tap-the")]
        Task<Common.ApiResponse<HoSoKhenThuong_TapTheDto>> SaveHoSoKtTapTheAsync([Body] HoSoKhenThuong_TapTheDto request, CancellationToken cancellationToken = default);

        [Delete("/api/ho-so-de-nghi-khen-thuong/tap-the/{id}")]
        Task<Common.ApiResponse> DelHoSoKtTapTheAsync(Guid id, CancellationToken cancellationToken = default);


        // ==================== TÀI LIỆU  ====================
        [Get("/api/ho-so-de-nghi-khen-thuong/tai-lieu/options")]
        Task<List<HoSoKhenThuong_TaiLieuDto>> GetDanhSachKtTaiLieuAsync(CancellationToken cancellationToken = default);

        [Post("/api/ho-so-de-nghi-khen-thuong/tai-lieu")] 
        Task<Common.ApiResponse<HoSoKhenThuong_TaiLieuDto>> SaveHoSoKtTaiLieuAsync([Body] HoSoKhenThuong_TaiLieuDto request, CancellationToken cancellationToken = default);

        [Delete("/api/ho-so-de-nghi-khen-thuong/tai-lieu/{id}")] 
        Task<Common.ApiResponse> DelHoSoKtTaiLieuAsync(Guid id, CancellationToken cancellationToken = default);
    }
}