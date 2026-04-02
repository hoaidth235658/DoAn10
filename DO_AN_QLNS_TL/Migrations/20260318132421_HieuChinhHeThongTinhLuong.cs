using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class HieuChinhHeThongTinhLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuongChiTiet_BangLuong_BangLuongId",
                table: "BangLuongChiTiet");

            migrationBuilder.RenameColumn(
                name: "BangLuongId",
                table: "BangLuongChiTiet",
                newName: "BangLuongID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "BangLuongChiTiet",
                newName: "ID");

            migrationBuilder.RenameIndex(
                name: "IX_BangLuongChiTiet_BangLuongId",
                table: "BangLuongChiTiet",
                newName: "IX_BangLuongChiTiet_BangLuongID");

            migrationBuilder.CreateIndex(
                name: "IX_Thuong_NhanVienID",
                table: "Thuong",
                column: "NhanVienID");

            migrationBuilder.CreateIndex(
                name: "IX_KhauTru_NhanVienID",
                table: "KhauTru",
                column: "NhanVienID");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_BangLuong_BangLuongID",
                table: "BangLuongChiTiet",
                column: "BangLuongID",
                principalTable: "BangLuong",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KhauTru_NhanVien_NhanVienID",
                table: "KhauTru",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Thuong_NhanVien_NhanVienID",
                table: "Thuong",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuongChiTiet_BangLuong_BangLuongID",
                table: "BangLuongChiTiet");

            migrationBuilder.DropForeignKey(
                name: "FK_KhauTru_NhanVien_NhanVienID",
                table: "KhauTru");

            migrationBuilder.DropForeignKey(
                name: "FK_Thuong_NhanVien_NhanVienID",
                table: "Thuong");

            migrationBuilder.DropIndex(
                name: "IX_Thuong_NhanVienID",
                table: "Thuong");

            migrationBuilder.DropIndex(
                name: "IX_KhauTru_NhanVienID",
                table: "KhauTru");

            migrationBuilder.RenameColumn(
                name: "BangLuongID",
                table: "BangLuongChiTiet",
                newName: "BangLuongId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "BangLuongChiTiet",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_BangLuongChiTiet_BangLuongID",
                table: "BangLuongChiTiet",
                newName: "IX_BangLuongChiTiet_BangLuongId");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_BangLuong_BangLuongId",
                table: "BangLuongChiTiet",
                column: "BangLuongId",
                principalTable: "BangLuong",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
