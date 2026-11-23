using ThiDuaKhenThuong.Shared.Enum;

namespace QLKhenThuongService.Dtos.KhenThuong
{
    public class DsHoSoKhenThuong_CaNhanDto
    {
        public Guid? Id { get; set; }
        public int? Stt { get; set; }
        public Guid? HoSoKtId { get; set; }
        public string? TenDoiTuong { get; set; }
        public string? Maccvc { get; set; }
        public string? SoCanCuoc { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public GioiTinh? GioiTinh { get; set; }
        public Guid? ChucVuId { get; set; }
        public string? TenCoQuan { get; set; }
        public string? TenPhongBan { get; set; }
        public Guid? PhanLoaiId { get; set; }
        public bool KetQua { get; set; } = true;
        public Guid? DanhHieuKtId { get; set; }
        public string? TenDanhHieuKt { get; set; }
    }
}
