namespace PhongTraoThiDuaService.Dtos.DanhSachPhongTrao
{
    public class ThemTaiLieuDto
    {
        public Guid? Id { get; set; }
        public Guid? PhongTraoId { get; set; }
        public Guid? MaDonVi { get; set; }
        public string? NoiDung { get; set; }
        public string? TenTaiLieu { get; set; }
        public string? FilePath { get; set; }
        public string? PhanLoai { get; set; }
        public string? GiaiDoan { get; set; }
        public string? SoKyHieu { get; set; }
        public DateOnly? NgayBanHanh { get; set; }
        public IFormFile? File { get; set; }
    }
}
