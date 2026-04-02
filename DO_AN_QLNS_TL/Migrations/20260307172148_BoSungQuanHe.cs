using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class BoSungQuanHe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MoiQuanHe",
                table: "QuanHeGiaDinh");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgaySinh",
                table: "QuanHeGiaDinh",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "QuanHeID",
                table: "QuanHeGiaDinh",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SoDienThoai",
                table: "QuanHeGiaDinh",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "QuanHe",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenQuanHe = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuanHe", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuanHeGiaDinh_QuanHeID",
                table: "QuanHeGiaDinh",
                column: "QuanHeID");

            migrationBuilder.AddForeignKey(
                name: "FK_QuanHeGiaDinh_QuanHe_QuanHeID",
                table: "QuanHeGiaDinh",
                column: "QuanHeID",
                principalTable: "QuanHe",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuanHeGiaDinh_QuanHe_QuanHeID",
                table: "QuanHeGiaDinh");

            migrationBuilder.DropTable(
                name: "QuanHe");

            migrationBuilder.DropIndex(
                name: "IX_QuanHeGiaDinh_QuanHeID",
                table: "QuanHeGiaDinh");

            migrationBuilder.DropColumn(
                name: "QuanHeID",
                table: "QuanHeGiaDinh");

            migrationBuilder.DropColumn(
                name: "SoDienThoai",
                table: "QuanHeGiaDinh");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgaySinh",
                table: "QuanHeGiaDinh",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoiQuanHe",
                table: "QuanHeGiaDinh",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
