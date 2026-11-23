using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanTriService.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DanhSachDiaBans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaDiaBan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDiaBan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CapDo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDonViQL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDiaBanQL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDonViKT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDonViQLNganh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayDung = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LyDo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhSachDiaBans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DanhSachDonVis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaDiaBan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDonVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDonVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CdLanhDao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LanhDao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CdKeToan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeToan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoNguoi = table.Column<float>(type: "real", nullable: false),
                    Macqcq = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaDanh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguoiLapBieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDonViQL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CapDonVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CapHanhChinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaPhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoaiXa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoaiNguon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinhVucHoatDong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayDung = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenDVHienThi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDVCQHienThi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoChu = table.Column<float>(type: "real", nullable: false),
                    Phoi_BangKhen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoDai_BangKhen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChieuRong_BangKhen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phoi_GiayKhen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoDai_GiayKhen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChieuRong_GiayKhen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phoi_GiayDanhHieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoDai_GiayDanhHieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChieuRong_GiayDanhHieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaiKhoanTiepNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LyDo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhSachDonVis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DanhSachTaiKhoans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenTaiKhoan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaDonVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    Sadmin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LyDo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoLanDn = table.Column<int>(type: "int", nullable: false),
                    NhapLieu = table.Column<bool>(type: "bit", nullable: false),
                    TongHop = table.Column<bool>(type: "bit", nullable: false),
                    HeThong = table.Column<bool>(type: "bit", nullable: false),
                    ChucNangKhac = table.Column<bool>(type: "bit", nullable: false),
                    MaNhomChucNang = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaiKhoanTiepNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrinhDoDaoTao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayCongTac = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<int>(type: "int", nullable: true),
                    TimeAction = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsLogout = table.Column<bool>(type: "bit", nullable: true),
                    SessionID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayDoiMatKhau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhSachTaiKhoans", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanhSachDiaBans");

            migrationBuilder.DropTable(
                name: "DanhSachDonVis");

            migrationBuilder.DropTable(
                name: "DanhSachTaiKhoans");
        }
    }
}
