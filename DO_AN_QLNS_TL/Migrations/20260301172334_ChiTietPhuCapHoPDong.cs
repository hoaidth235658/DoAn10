using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class ChiTietPhuCapHoPDong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhuCapHopDong_HopDong_HopDongID",
                table: "PhuCapHopDong");

            migrationBuilder.DropIndex(
                name: "IX_PhuCapHopDong_HopDongID",
                table: "PhuCapHopDong");

            migrationBuilder.DropColumn(
                name: "HopDongID",
                table: "PhuCapHopDong");

            migrationBuilder.DropColumn(
                name: "SoTien",
                table: "PhuCapHopDong");

            migrationBuilder.AddColumn<string>(
                name: "MoTa",
                table: "PhuCapHopDong",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ChiTietPhuCapHopDong",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HopDongID = table.Column<int>(type: "int", nullable: false),
                    PhuCapID = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PhuCapHopDongID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietPhuCapHopDong", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ChiTietPhuCapHopDong_HopDong_HopDongID",
                        column: x => x.HopDongID,
                        principalTable: "HopDong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietPhuCapHopDong_PhuCapHopDong_PhuCapHopDongID",
                        column: x => x.PhuCapHopDongID,
                        principalTable: "PhuCapHopDong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhuCapHopDong_HopDongID",
                table: "ChiTietPhuCapHopDong",
                column: "HopDongID");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhuCapHopDong_PhuCapHopDongID",
                table: "ChiTietPhuCapHopDong",
                column: "PhuCapHopDongID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietPhuCapHopDong");

            migrationBuilder.DropColumn(
                name: "MoTa",
                table: "PhuCapHopDong");

            migrationBuilder.AddColumn<int>(
                name: "HopDongID",
                table: "PhuCapHopDong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "SoTien",
                table: "PhuCapHopDong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_PhuCapHopDong_HopDongID",
                table: "PhuCapHopDong",
                column: "HopDongID");

            migrationBuilder.AddForeignKey(
                name: "FK_PhuCapHopDong_HopDong_HopDongID",
                table: "PhuCapHopDong",
                column: "HopDongID",
                principalTable: "HopDong",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
