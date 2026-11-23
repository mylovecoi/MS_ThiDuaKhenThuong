namespace QLKhenThuongService.Dtos.KhenThuong
{
    public class DsHoSoKhenThuong_TapTheDto
    {
        public Guid? Id { get; set; }
        public int Stt { get; set; }
        public Guid? HoSoKtId { get; set; }
        public Guid? PhanLoaiId { get; set; }
        public string? TenTapThe { get; set; }
        public string? GhiChu { get; set; }
        public bool KetQua { get; set; } = true;
        public Guid? DanhHieuKtId { get; set; }
        public Guid? LinhVucHoatDongId { get; set; }
        public string? TenCoQuan { get; set; }
        public string? TenDanhHieuKt { get; set; }
    }
}
