namespace QuanTriService.Dtos.NhomTaiKhoan_PhanQuyen
{
    public class NhomTaiKhoanPhanQuyenDto
    {
        public Guid? Id { get; set; }
        public Guid NhomTaiKhoanID { get; set; }
        public Guid PermissionID { get; set; }
        public bool Index { get; set; } = false;
        public bool Create { get; set; } = false;
        public bool Edit { get; set; } = false;
        public bool Delete { get; set; } = false;
        public bool Approve { get; set; } = false;
        public bool TiepNhan { get; set; } = false;
        public bool XuLy { get; set; } = false;
    }
}
