using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class ChinhSuaChamCong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TrangThaiChamCong",
                table: "ChamCong");

            migrationBuilder.AddColumn<int>(
                name: "BangCongID",
                table: "ChamCong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CaLamID",
                table: "ChamCong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "GioRa",
                table: "ChamCong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GioVao",
                table: "ChamCong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SoGioLam",
                table: "ChamCong",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SoGioOT",
                table: "ChamCong",
                type: "float",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BangCong",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Thang = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangCong", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CaLam",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaLam", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChamCong_BangCongID",
                table: "ChamCong",
                column: "BangCongID");

            migrationBuilder.CreateIndex(
                name: "IX_ChamCong_CaLamID",
                table: "ChamCong",
                column: "CaLamID");

            migrationBuilder.AddForeignKey(
                name: "FK_ChamCong_BangCong_BangCongID",
                table: "ChamCong",
                column: "BangCongID",
                principalTable: "BangCong",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChamCong_CaLam_CaLamID",
                table: "ChamCong",
                column: "CaLamID",
                principalTable: "CaLam",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChamCong_BangCong_BangCongID",
                table: "ChamCong");

            migrationBuilder.DropForeignKey(
                name: "FK_ChamCong_CaLam_CaLamID",
                table: "ChamCong");

            migrationBuilder.DropTable(
                name: "BangCong");

            migrationBuilder.DropTable(
                name: "CaLam");

            migrationBuilder.DropIndex(
                name: "IX_ChamCong_BangCongID",
                table: "ChamCong");

            migrationBuilder.DropIndex(
                name: "IX_ChamCong_CaLamID",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "BangCongID",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "CaLamID",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "GioRa",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "GioVao",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "SoGioLam",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "SoGioOT",
                table: "ChamCong");

            migrationBuilder.AddColumn<string>(
                name: "TrangThaiChamCong",
                table: "ChamCong",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
