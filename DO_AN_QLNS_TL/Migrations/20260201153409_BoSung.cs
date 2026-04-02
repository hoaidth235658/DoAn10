using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class BoSung : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_TrinhDoHocVan_TrinhDoHocVanID",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_TrinhDoHocVanID",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "HoTen",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "TrinhDoHocVanID",
                table: "NhanVien");

            migrationBuilder.RenameColumn(
                name: "SoTaiKhoan",
                table: "NhanVien",
                newName: "HoVaTen");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HoVaTen",
                table: "NhanVien",
                newName: "SoTaiKhoan");

            migrationBuilder.AddColumn<string>(
                name: "HoTen",
                table: "NhanVien",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TrinhDoHocVanID",
                table: "NhanVien",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TrinhDoHocVanID",
                table: "NhanVien",
                column: "TrinhDoHocVanID");

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_TrinhDoHocVan_TrinhDoHocVanID",
                table: "NhanVien",
                column: "TrinhDoHocVanID",
                principalTable: "TrinhDoHocVan",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
