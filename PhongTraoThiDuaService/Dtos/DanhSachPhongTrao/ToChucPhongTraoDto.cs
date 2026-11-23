namespace PhongTraoThiDuaService.Dtos.DanhSachPhongTrao
{
    public class ToChucPhongTraoDto
    {
        public Guid? Id { get; set; }
        public Guid? PhongTraoId { get; set; }
        public Guid? MaDonVi { get; set; }
        public string? NoiDung { get; set; }
        public string? TenTaiLieu { get; set; }
        public string? PhanLoai { get; set; }
        public string? GiaiDoan { get; set; }
        public IFormFile? File { get; set; }
        public string? TenDonVi { get; set; }
    }
}
