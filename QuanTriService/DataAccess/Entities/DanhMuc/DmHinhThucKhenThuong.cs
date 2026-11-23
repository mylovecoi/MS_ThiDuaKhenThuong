namespace QuanTriService.DataAccess.Entities.DanhMuc
{
    public class DmHinhThucKhenThuong: BaseEntity
    {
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
