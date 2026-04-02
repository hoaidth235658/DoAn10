using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class ThemNganHang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaNhanVien",
                table: "NhanVien",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "NganHangID",
                table: "NhanVien",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SoTaiKhoan",
                table: "NhanVien",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "NganHang",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNganHang = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NganHang", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_NganHangID",
                table: "NhanVien",
                column: "NganHangID");

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_NganHang_NganHangID",
                table: "NhanVien",
                column: "NganHangID",
                principalTable: "NganHang",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_NganHang_NganHangID",
                table: "NhanVien");

            migrationBuilder.DropTable(
                name: "NganHang");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_NganHangID",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "MaNhanVien",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "NganHangID",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "SoTaiKhoan",
                table: "NhanVien");
        }
    }
}
