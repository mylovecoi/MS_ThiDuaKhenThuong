using QuanTriService.Dtos.DiaBan;

namespace QuanTriService.Dtos.DonVi
{
    public class DonViDto
    {
        public Guid Id { get; set; }
        public Guid? MaDiaBan { get; set; }
        public string? TenDonVi { get; set; }
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? CdLanhDao { get; set; }
        public string? LanhDao { get; set; }
        public string? CdKeToan { get; set; }
        public string? KeToan { get; set; }
        public float SoNguoi { get; set; } = 0;
        public string? Macqcq { get; set; }
        public string? DiaDanh { get; set; }
        public string? NguoiLapBieu { get; set; }
        public Guid? MaDonViQL { get; set; }
        public string? CapDonVi { get; set; }
        public string? CapHanhChinh { get; set; }
        public Guid? MaPhanLoai { get; set; }
        public string? PhanLoaiXa { get; set; }
        public string? PhanLoaiNguon { get; set; }
        public string? LinhVucHoatDong { get; set; }
        public DateTime? NgayDung { get; set; }
        public string? TenDVHienThi { get; set; }
        public string? TenDVCQHienThi { get; set; }
        public float SoChu { get; set; } = 15;
        public string? Phoi_BangKhen { get; set; }
        public string? DoDai_BangKhen { get; set; }
        public string? ChieuRong_BangKhen { get; set; }
        public string? Phoi_GiayKhen { get; set; }
        public string? DoDai_GiayKhen { get; set; }
        public string? ChieuRong_GiayKhen { get; set; }
        public string? Phoi_GiayDanhHieu { get; set; }
        public string? DoDai_GiayDanhHieu { get; set; }
        public string? ChieuRong_GiayDanhHieu { get; set; }
        public Guid? TaiKhoanTiepNhan { get; set; }
        public string? LyDo { get; set; }
        public string? PhanLoai { get; set; }
        public string? TenDonViQL { get; set; }
        public List<DonViDto> Children { get; set; } = new List<DonViDto>();
    }
}
