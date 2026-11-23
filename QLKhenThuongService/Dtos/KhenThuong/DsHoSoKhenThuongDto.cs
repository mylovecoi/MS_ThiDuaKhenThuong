namespace QLKhenThuongService.Dtos.KhenThuong
{
    public class DsHoSoKhenThuongDto
    {
        public Guid? Id { get; set; }
        public string? NoiDung { get; set; }
        public DateTime? NgayHoSo { get; set; }
        public string? PhanLoai { get; set; }
        public Guid? LoaiHinhKtId { get; set; }
        public Guid? MaDonVi { get; set; }
        public Guid? PhongTraoId { get; set; }
        public Guid? MaCumKhoi { get; set; }
        public Guid? DonViNhanId { get; set; }
        public string? LyDo { get; set; }
        public string? TrangThai { get; set; }
        public DateTime? ThoiGian { get; set; }
        public string? ToTrinh { get; set; }
        public string? SoToTrinh { get; set; }
        public string? NguoiKyToTrinh { get; set; }
        public string? ChucVuNguoiKyToTrinh { get; set; }
        public string? SoQD { get; set; }
        public DateTime? NgayQD { get; set; }
        public Guid? DonViXdId { get; set; }
        public string? TrangThaiXd { get; set; }
        public string? LyDoXd { get; set; }
        public DateTime? ThoiGianXd { get; set; }
        public Guid? DonViKtId { get; set; }
        public string? TrangThaiKt { get; set; }
        public string? LyDoKt { get; set; }
        public DateTime? ThoiGianKt { get; set; }
        public string? TenDonVi { get; set; }
        public string? Nam { get; set; }
        public bool Thaotac { get; internal set; }
        public Guid? TenDangNhap_Xl { get; internal set; }
        public bool TrangThaiChuyenChuyenvien { get; internal set; }
        public int SoLuongKhenThuong { get; internal set; }
    }
}
