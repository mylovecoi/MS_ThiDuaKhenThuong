namespace QuanTriService.DataAccess.Entities
{
    public class NhomTaiKhoan_PhanQuyen : BaseEntity
    {
        public Guid NhomTaiKhoanID { get; set; }
        public Guid PermissionID { get; set; }
        public bool Index { get; set; } = false;
        public bool Create { get; set; } = false; 
        public bool Edit { get; set; } = false;    
        public bool Delete { get; set; } = false;  
        public bool Approve { get; set; } = false; 
        public bool TiepNhan { get; set; } = false; 
        public bool XuLy { get; set; } = false;

        public virtual NhomTaiKhoan? NhomTaiKhoan { get; set; }
        public virtual Permission? Permission { get; set; }
    }
}
