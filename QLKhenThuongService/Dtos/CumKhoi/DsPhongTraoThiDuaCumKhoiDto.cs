namespace QLKhenThuongService.Dtos.CumKhoi
{
    public class DsPhongTraoThiDuaCumKhoiDto
    {
        public Guid? Id { get; set; }
        public Guid? MaDonVi { get; set; }
        public Guid? MaCumKhoi { get; set; }
        public Guid? MaLoaiHinhKT { get; set; }
        public string? SoQD { get; set; }
        public DateTime? NgayQD { get; set; }
        public string? NoiDung { get; set; }
        public string? PhamViApDung { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        public string? TrangThai { get; set; }
        public DateTime? ThoiGian { get; set; }
        public string? PhuongThucToChuc { get; set; }
        public string? KhauHieu { get; set; }
        public string? ToTrinh { get; set; }
        public string? QuyetDinh { get; set; }
        public string? TaiLieuKhac { get; set; }
        public string? TenDonVi { get; internal set; }
        public string? TenCumKhoi { get; internal set; }
    }
}
