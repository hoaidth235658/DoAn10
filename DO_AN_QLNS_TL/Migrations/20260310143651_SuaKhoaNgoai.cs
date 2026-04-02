using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class SuaKhoaNgoai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_TaiKhoan_NhanVien_NhanVienID",
                table: "TaiKhoan",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaiKhoan_NhanVien_NhanVienID",
                table: "TaiKhoan");
        }
    }
}
