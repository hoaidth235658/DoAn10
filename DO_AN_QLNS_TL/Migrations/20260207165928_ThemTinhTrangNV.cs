using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class ThemTinhTrangNV : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TrangThaiNhanVien",
                table: "NhanVien",
                newName: "TinhTrang");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TinhTrang",
                table: "NhanVien",
                newName: "TrangThaiNhanVien");
        }
    }
}
