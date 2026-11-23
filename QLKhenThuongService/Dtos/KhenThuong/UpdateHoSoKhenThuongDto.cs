namespace QLKhenThuongService.Dtos.KhenThuong
{
    public class UpdateHoSoKhenThuongDto
    {
        public Guid Id { get; set; }
        public string? NoiDung { get; set; }
        public DateTime? NgayHoSo { get; set; }
        public string? PhanLoai { get; set; }
        public Guid? LoaiHinhKtId { get; set; }
        public Guid? PhongTraoId { get; set; }
        public Guid? MaCumKhoi { get; set; }
        public string? SoToTrinh { get; set; }
        public string? NguoiKyToTrinh { get; set; }
        public string? ChucVuNguoiKyToTrinh { get; set; }
    }
}
