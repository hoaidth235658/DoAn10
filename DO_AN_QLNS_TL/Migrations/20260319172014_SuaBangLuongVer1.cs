using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class SuaBangLuongVer1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_HopDong_HopDongID",
                table: "BangLuong");

            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_NhanVien_NhanVienID",
                table: "BangLuong");

            migrationBuilder.DropIndex(
                name: "IX_BangLuong_HopDongID",
                table: "BangLuong");

            migrationBuilder.DropIndex(
                name: "IX_BangLuong_NhanVienID",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "HopDongID",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "NhanVienID",
                table: "BangLuong");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HopDongID",
                table: "BangLuong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NhanVienID",
                table: "BangLuong",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_HopDongID",
                table: "BangLuong",
                column: "HopDongID");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_NhanVienID",
                table: "BangLuong",
                column: "NhanVienID");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_HopDong_HopDongID",
                table: "BangLuong",
                column: "HopDongID",
                principalTable: "HopDong",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_NhanVien_NhanVienID",
                table: "BangLuong",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID");
        }
    }
}
