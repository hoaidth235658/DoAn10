using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class SuaDoiHopdong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_NhanVien_NhanVienID",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NguoiKy",
                table: "HopDong");

            migrationBuilder.AddColumn<int>(
                name: "NguoiKyID",
                table: "HopDong",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_NguoiKyID",
                table: "HopDong",
                column: "NguoiKyID");

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_NhanVien_NguoiKyID",
                table: "HopDong",
                column: "NguoiKyID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_NhanVien_NhanVienID",
                table: "HopDong",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_NhanVien_NguoiKyID",
                table: "HopDong");

            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_NhanVien_NhanVienID",
                table: "HopDong");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_NguoiKyID",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NguoiKyID",
                table: "HopDong");

            migrationBuilder.AddColumn<string>(
                name: "NguoiKy",
                table: "HopDong",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_NhanVien_NhanVienID",
                table: "HopDong",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
