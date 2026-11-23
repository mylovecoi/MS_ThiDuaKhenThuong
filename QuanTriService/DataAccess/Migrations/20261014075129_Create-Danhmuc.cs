using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanTriService.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CreateDanhmuc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FirstLogin",
                table: "DanhSachTaiKhoans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "DmDeTaiSangKiens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaDonVi = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TenDeTaiSangKien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDoiTuong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DmDeTaiSangKiens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DmHinhThucKhenThuongs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenHinhThucKT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhamViApDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoiTuongApDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MucKhenCaNhan = table.Column<float>(type: "real", nullable: true),
                    MucKhenTapThe = table.Column<float>(type: "real", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STT = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DmHinhThucKhenThuongs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DmHinhThucThiDuas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenHinhThucThiDua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STT = table.Column<int>(type: "int", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DmHinhThucThiDuas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DmLoaiHinhKhenThuongs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STT = table.Column<int>(type: "int", nullable: false),
                    TenLoaiHinhKT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DmLoaiHinhKhenThuongs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DmNguonThuChiQuies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaDonVi = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TenNguon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanNhom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STT = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DmNguonThuChiQuies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DmNhomPhanLoais",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STT = table.Column<int>(type: "int", nullable: false),
                    TenNhomPhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DmNhomPhanLoais", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HeThongChungs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenDonVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MQHNS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DienThoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThuTruong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeToan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguoiLapPhieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaDanh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThietLap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThongTinHD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailQL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDVHienThi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDVCQHienThi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ip1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ip2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ip3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ip4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ip5 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoLanDN = table.Column<int>(type: "int", nullable: false),
                    TenCongTy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChiCongTy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoCongTy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HSKhenThuong_ToTrinh = table.Column<bool>(type: "bit", nullable: false),
                    OTP_DuThaoToTrinh = table.Column<bool>(type: "bit", nullable: false),
                    OTP_DuThaoQuyetDinh = table.Column<bool>(type: "bit", nullable: false),
                    MaDonVi_MacDinhPhoi = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaDonVi_InPhoi = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaDuThaoToTrinhDeNghi = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaDuThaoToTrinhKetQua = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaDuThaoQuyetDinh = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OTP_TrinhHoSoDeNghi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OTP_TrinhHoSoKetQua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OTP_PheDuyetHoSo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OTP_QuyTrinhKhenThuong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeyPublic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Accesstoken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianHeThong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DangNhap2ThietBi = table.Column<bool>(type: "bit", nullable: false),
                    SapNhap_GiaoDien = table.Column<bool>(type: "bit", nullable: false),
                    Token_CCVC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DefaultPass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiHanOTP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LuongCoSo = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    DoDaiMatKhau = table.Column<int>(type: "int", nullable: false),
                    ChuThuong = table.Column<bool>(type: "bit", nullable: false),
                    ChuHoa = table.Column<bool>(type: "bit", nullable: false),
                    KyTuDacBiet = table.Column<bool>(type: "bit", nullable: false),
                    ChuSo = table.Column<bool>(type: "bit", nullable: false),
                    ThoiGian_DoiMK = table.Column<int>(type: "int", nullable: true),
                    ThoiGian_HieuLucMK = table.Column<int>(type: "int", nullable: true),
                    KiemTroIP = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeThongChungs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChucNang = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenChucNang = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HienThi = table.Column<bool>(type: "bit", nullable: false),
                    SuDung = table.Column<bool>(type: "bit", nullable: false),
                    CapDo = table.Column<int>(type: "int", nullable: false),
                    MaChucNangGoc = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    STTSapXep = table.Column<int>(type: "int", nullable: true),
                    MaHinhThucKT = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaLoaiHinhKT = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permissions_Permissions_MaChucNangGoc",
                        column: x => x.MaChucNangGoc,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NhomTaiKhoan_PhanQuyens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NhomTaiKhoanID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Index = table.Column<bool>(type: "bit", nullable: false),
                    Create = table.Column<bool>(type: "bit", nullable: false),
                    Edit = table.Column<bool>(type: "bit", nullable: false),
                    Delete = table.Column<bool>(type: "bit", nullable: false),
                    Approve = table.Column<bool>(type: "bit", nullable: false),
                    TiepNhan = table.Column<bool>(type: "bit", nullable: false),
                    XuLy = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhomTaiKhoan_PhanQuyens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhomTaiKhoan_PhanQuyens_NhomTaiKhoans_NhomTaiKhoanID",
                        column: x => x.NhomTaiKhoanID,
                        principalTable: "NhomTaiKhoans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NhomTaiKhoan_PhanQuyens_Permissions_PermissionID",
                        column: x => x.PermissionID,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NhomTaiKhoan_PhanQuyens_NhomTaiKhoanID",
                table: "NhomTaiKhoan_PhanQuyens",
                column: "NhomTaiKhoanID");

            migrationBuilder.CreateIndex(
                name: "IX_NhomTaiKhoan_PhanQuyens_PermissionID",
                table: "NhomTaiKhoan_PhanQuyens",
                column: "PermissionID");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_MaChucNangGoc",
                table: "Permissions",
                column: "MaChucNangGoc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DmDeTaiSangKiens");

            migrationBuilder.DropTable(
                name: "DmHinhThucKhenThuongs");

            migrationBuilder.DropTable(
                name: "DmHinhThucThiDuas");

            migrationBuilder.DropTable(
                name: "DmLoaiHinhKhenThuongs");

            migrationBuilder.DropTable(
                name: "DmNguonThuChiQuies");

            migrationBuilder.DropTable(
                name: "DmNhomPhanLoais");

            migrationBuilder.DropTable(
                name: "HeThongChungs");

            migrationBuilder.DropTable(
                name: "NhomTaiKhoan_PhanQuyens");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropColumn(
                name: "FirstLogin",
                table: "DanhSachTaiKhoans");
        }
    }
}
