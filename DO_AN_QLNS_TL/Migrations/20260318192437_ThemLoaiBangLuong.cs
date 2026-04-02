using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class ThemLoaiBangLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Loai",
                table: "BangLuongChiTiet",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Loai",
                table: "BangLuongChiTiet",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
