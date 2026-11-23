using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanTriService.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class updatediaban_tble : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "STTSapXep",
                table: "DanhSachDiaBans",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "STTSapXep",
                table: "DanhSachDiaBans");
        }
    }
}
