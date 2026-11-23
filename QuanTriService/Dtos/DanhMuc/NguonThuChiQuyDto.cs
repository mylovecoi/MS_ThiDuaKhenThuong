namespace QuanTriService.Dtos.DanhMuc
{
    public class NguonThuChiQuyDto
    {
        public Guid? Id { get; set; }
        public Guid? MaDonVi { get; set; }
        public string? TenNguon { get; set; }
        public string? PhanLoai { get; set; }
        public string? PhanNhom { get; set; }
        public int STT { get; set; } = 1;
        public string? TenDonVi { get; set; }
    }
}
