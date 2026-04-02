using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class ThemTruongHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenTrinhDo",
                table: "TrinhDoHocVan",
                newName: "ChuyenNganh");

            migrationBuilder.AddColumn<string>(
                name: "BangCap",
                table: "TrinhDoHocVan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "NamTotNghiep",
                table: "TrinhDoHocVan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NhanVienID",
                table: "TrinhDoHocVan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TruongHocID",
                table: "TrinhDoHocVan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TrangThaiNhanVien",
                table: "NhanVien",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "TruongHoc",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTruong = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruongHoc", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrinhDoHocVan_NhanVienID",
                table: "TrinhDoHocVan",
                column: "NhanVienID");

            migrationBuilder.CreateIndex(
                name: "IX_TrinhDoHocVan_TruongHocID",
                table: "TrinhDoHocVan",
                column: "TruongHocID");

            migrationBuilder.AddForeignKey(
                name: "FK_TrinhDoHocVan_NhanVien_NhanVienID",
                table: "TrinhDoHocVan",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrinhDoHocVan_TruongHoc_TruongHocID",
                table: "TrinhDoHocVan",
                column: "TruongHocID",
                principalTable: "TruongHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrinhDoHocVan_NhanVien_NhanVienID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropForeignKey(
                name: "FK_TrinhDoHocVan_TruongHoc_TruongHocID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropTable(
                name: "TruongHoc");

            migrationBuilder.DropIndex(
                name: "IX_TrinhDoHocVan_NhanVienID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropIndex(
                name: "IX_TrinhDoHocVan_TruongHocID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropColumn(
                name: "BangCap",
                table: "TrinhDoHocVan");

            migrationBuilder.DropColumn(
                name: "NamTotNghiep",
                table: "TrinhDoHocVan");

            migrationBuilder.DropColumn(
                name: "NhanVienID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropColumn(
                name: "TruongHocID",
                table: "TrinhDoHocVan");

            migrationBuilder.RenameColumn(
                name: "ChuyenNganh",
                table: "TrinhDoHocVan",
                newName: "TenTrinhDo");

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiNhanVien",
                table: "NhanVien",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
