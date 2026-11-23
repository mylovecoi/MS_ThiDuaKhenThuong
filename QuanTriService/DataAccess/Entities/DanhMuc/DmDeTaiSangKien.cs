namespace QuanTriService.DataAccess.Entities.DanhMuc
{
    public class DmDeTaiSangKien:BaseEntity
    {
        public Guid? MaDonVi { get; set; }
        public string? TenDeTaiSangKien { get; set; }
        public string? GhiChu { get; set; }
        public string? TenDoiTuong { get; set; }
        public string? NoiDung { get; set; }

    }
}
