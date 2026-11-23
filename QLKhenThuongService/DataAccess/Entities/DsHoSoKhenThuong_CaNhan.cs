using ThiDuaKhenThuong.Shared.Enum;

namespace QLKhenThuongService.DataAccess.Entities
{
    public class DsHoSoKhenThuong_CaNhan:BaseEntity
    {
        public int Stt { get; set; } = 1;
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

    }
}
