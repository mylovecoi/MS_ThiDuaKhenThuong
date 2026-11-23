namespace QuanTriService.Dtos.DanhMuc
{
    public class HinhThucKhenThuongDto
    {
        public Guid? Id { get; set; }
        public string? TenHinhThucKT { get; set; }
        public string? PhanLoai { get; set; }
        public string? PhamViApDung { get; set; }
        public string? DoiTuongApDung { get; set; }
        public float? MucKhenCaNhan { get; set; }
        public float? MucKhenTapThe { get; set; }
        public string? GhiChu { get; set; }
        public int? STT { get; set; }
    }
}
