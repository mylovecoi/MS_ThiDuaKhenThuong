namespace QLKhenThuongService.DataAccess.Entities
{
    public class DsHoSoKhenThuong_TapThe:BaseEntity
    {
        public int Stt { get; set; } = 1;
        public Guid? HoSoKtId { get; set; }
        public Guid? PhanLoaiId { get; set; }
        public string? TenTapThe { get; set; }
        public string? GhiChu { get; set; }
        public bool KetQua { get; set; } = true;
        public Guid? DanhHieuKtId { get; set; }
        public Guid? LinhVucHoatDongId { get; set; }
        public string? TenCoQuan { get; set; }

    }
}
