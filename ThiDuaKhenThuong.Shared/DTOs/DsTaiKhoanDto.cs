using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThiDuaKhenThuong.Shared.DTOs
{
   public class DsTaiKhoanDto
    {
        public Guid Id { get; set; }
        public required string TenTaiKhoan { get; set; }
        public required string TenDangNhap { get; set; }
        public required string MatKhau { get; set; }
        public Guid? MaDonVi { get; set; }
        public string? Email { get; set; }
        public string? SoDienThoai { get; set; }
        public int TrangThai { get; set; } = 1;
        public string? Sadmin { get; set; }
        public string? LyDo { get; set; }
        public int SoLanDn { get; set; } = 0;
        public bool NhapLieu { get; set; } = false;
        public bool TongHop { get; set; } = false;
        public bool HeThong { get; set; } = false;
        public bool ChucNangKhac { get; set; } = false;
        public Guid? MaNhomChucNang { get; set; }
        public string? PhanLoai { get; set; }
        public string? TaiKhoanTiepNhan { get; set; }
        public string? TrinhDoDaoTao { get; set; }
        public DateTime? NgaySinh { get; set; }
        public DateTime? NgayCongTac { get; set; }
        public int? GioiTinh { get; set; }
        public DateTime? NgayDoiMatKhau { get; set; }
    }
}
