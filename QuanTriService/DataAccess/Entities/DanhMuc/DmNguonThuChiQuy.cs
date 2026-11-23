namespace QuanTriService.DataAccess.Entities.DanhMuc
{
    public class DmNguonThuChiQuy:BaseEntity
    {
        public Guid? MaDonVi { get; set; }
        public string? TenNguon { get; set; }
        public string? PhanLoai { get; set; }
        public string? PhanNhom { get; set; }
        public int STT { get; set; } = 1;
    }
}
