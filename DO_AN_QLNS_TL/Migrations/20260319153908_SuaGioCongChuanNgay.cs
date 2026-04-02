using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class SuaGioCongChuanNgay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GioCongChuaNgay",
                table: "HopDong",
                newName: "GioCongChuanNgay");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GioCongChuanNgay",
                table: "HopDong",
                newName: "GioCongChuaNgay");
        }
    }
}
