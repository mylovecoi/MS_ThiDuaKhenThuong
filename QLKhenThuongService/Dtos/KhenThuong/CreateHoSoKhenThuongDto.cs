namespace QLKhenThuongService.Dtos.KhenThuong
{
    public class CreateHoSoKhenThuongDto
    {
        public Guid? LoaiHinhKtId { get; set; }
        public Guid? MaDonVi { get; set; }
        public Guid? MaCumKhoi { get; set; }
        public string? PhanLoai { get; set; }
        public string? TrangThai { get; set; }
        public string? SoToTrinh { get; set; }
        public DateTime? NgayHoSo { get; set; }
        public string? NguoiKyToTrinh { get; set; }
        public string? ChucVuNguoiKyToTrinh { get; set; }
        public string? NoiDung { get; set; }
    }
}
