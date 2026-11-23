using Microsoft.EntityFrameworkCore;

namespace QuanTriService.Dtos.System
{
    public class HeThongChungDto
    {
        public Guid? Id { get; set; }
        public string? TenDonVi { get; set; }
        public string? MQHNS { get; set; }
        public string? DiaChi { get; set; }
        public string? DienThoai { get; set; }
        public string? ThuTruong { get; set; }
        public string? KeToan { get; set; }
        public string? NguoiLapPhieu { get; set; }
        public string? DiaDanh { get; set; }
        public string? ThietLap { get; set; }
        public string? ThongTinHD { get; set; }
        public string? EmailQL { get; set; }
        public string? TenDVHienThi { get; set; }
        public string? TenDVCQHienThi { get; set; }
        public string? Ip1 { get; set; }
        public string? Ip2 { get; set; }
        public string? Ip3 { get; set; }
        public string? Ip4 { get; set; }
        public string? Ip5 { get; set; }
        public int SoLanDN { get; set; } = 0;
        public string? TenCongTy { get; set; }
        public string? DiaChiCongTy { get; set; }
        public string? LogoCongTy { get; set; }
        public bool HSKhenThuong_ToTrinh { get; set; } = false;
        public bool OPT_DuThaoToTrinh { get; set; } = false;
        public bool OPT_DuThaoQuyetDinh { get; set; } = false;
        public Guid? MaDonVi_MacDinhPhoi { get; set; }
        public Guid? MaDonVi_InPhoi { get; set; }
        public Guid? MaDuThaoToTrinhDeNghi { get; set; }
        public Guid? MaDuThaoToTrinhKetQua { get; set; }
        public Guid? MaDuThaoQuyetDinh { get; set; }
        public string? OPT_TrinhHoSoDeNghi { get; set; }
        public string? OPT_TrinhHoSoKetQua { get; set; }
        public string? OPT_PheDuyetHoSo { get; set; }
        public string? OPT_QuyTrinhKhenThuong { get; set; }
        public string? KeyPublic { get; set; }
        public string? Accesstoken { get; set; }
        public string? ThoiGianHeThong { get; set; }
        public bool DangNhap2ThietBi { get; set; } = false;
        public bool SapNhap_GiaoDien { get; set; } = false;
        public string? Token_CCVC { get; set; }
        public string? DefaultPass { get; set; }
        public string? ThoiHanOTP { get; set; }

        [Precision(18, 0)]
        public decimal? LuongCoSo { get; set; }
        public int DoDaiMatKhau { get; set; } = 6;
        public bool ChuThuong { get; set; } = false;
        public bool ChuHoa { get; set; } = false;
        public bool KyTuDacBiet { get; set; } = false;
        public bool ChuSo { get; set; } = false;
        public int? ThoiGian_DoiMK { get; set; }
        public int? ThoiGian_HieuLucMK { get; set; }
        public bool KiemTroIP { get; set; } = false;
    }
}
