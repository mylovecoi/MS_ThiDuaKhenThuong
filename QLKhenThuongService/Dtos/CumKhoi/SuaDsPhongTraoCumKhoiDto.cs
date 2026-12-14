namespace QLKhenThuongService.Dtos.CumKhoi
{
    public class SuaDsPhongTraoCumKhoiDto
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
        public IFormFile? ToTrinh { get; set; }
        public IFormFile? QuyetDinh { get; set; }
        public IFormFile? TaiLieuKhac { get; set; }
    }
}
