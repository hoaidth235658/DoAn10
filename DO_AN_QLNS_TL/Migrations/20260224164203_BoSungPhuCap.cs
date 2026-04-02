using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class BoSungPhuCap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TrangThaiHopDong",
                table: "HopDong",
                newName: "NguoiKy");

            migrationBuilder.RenameColumn(
                name: "LoaiHopDong",
                table: "HopDong",
                newName: "MaHopDong");

            migrationBuilder.AddColumn<decimal>(
                name: "LuongDongBaoHiem",
                table: "HopDong",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayKy",
                table: "HopDong",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "ThamGiaBHXH",
                table: "HopDong",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TrangThai",
                table: "HopDong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PhuCapHopDong",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HopDongID = table.Column<int>(type: "int", nullable: false),
                    TenPhuCap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuCapHopDong", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PhuCapHopDong_HopDong_HopDongID",
                        column: x => x.HopDongID,
                        principalTable: "HopDong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhuCapHopDong_HopDongID",
                table: "PhuCapHopDong",
                column: "HopDongID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhuCapHopDong");

            migrationBuilder.DropColumn(
                name: "LuongDongBaoHiem",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NgayKy",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "ThamGiaBHXH",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "HopDong");

            migrationBuilder.RenameColumn(
                name: "NguoiKy",
                table: "HopDong",
                newName: "TrangThaiHopDong");

            migrationBuilder.RenameColumn(
                name: "MaHopDong",
                table: "HopDong",
                newName: "LoaiHopDong");
        }
    }
}
