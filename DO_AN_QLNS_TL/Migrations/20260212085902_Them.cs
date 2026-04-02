using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class Them : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BangCap",
                table: "TrinhDoHocVan");

            migrationBuilder.DropColumn(
                name: "ChuyenNganh",
                table: "TrinhDoHocVan");

            migrationBuilder.AddColumn<int>(
                name: "ChuyenNganhID",
                table: "TrinhDoHocVan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LoaiBangCapID",
                table: "TrinhDoHocVan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ChuyenNganh",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChuyenNganh = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuyenNganh", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LoaiBangCap",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiBangCap = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiBangCap", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LoaiChungChi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiChungChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiChungChi", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ChungChi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    LoaiChungChiID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChungChi", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ChungChi_LoaiChungChi_LoaiChungChiID",
                        column: x => x.LoaiChungChiID,
                        principalTable: "LoaiChungChi",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChungChi_NhanVien_NhanVienID",
                        column: x => x.NhanVienID,
                        principalTable: "NhanVien",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrinhDoHocVan_ChuyenNganhID",
                table: "TrinhDoHocVan",
                column: "ChuyenNganhID");

            migrationBuilder.CreateIndex(
                name: "IX_TrinhDoHocVan_LoaiBangCapID",
                table: "TrinhDoHocVan",
                column: "LoaiBangCapID");

            migrationBuilder.CreateIndex(
                name: "IX_ChungChi_LoaiChungChiID",
                table: "ChungChi",
                column: "LoaiChungChiID");

            migrationBuilder.CreateIndex(
                name: "IX_ChungChi_NhanVienID",
                table: "ChungChi",
                column: "NhanVienID");

            migrationBuilder.AddForeignKey(
                name: "FK_TrinhDoHocVan_ChuyenNganh_ChuyenNganhID",
                table: "TrinhDoHocVan",
                column: "ChuyenNganhID",
                principalTable: "ChuyenNganh",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrinhDoHocVan_LoaiBangCap_LoaiBangCapID",
                table: "TrinhDoHocVan",
                column: "LoaiBangCapID",
                principalTable: "LoaiBangCap",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrinhDoHocVan_ChuyenNganh_ChuyenNganhID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropForeignKey(
                name: "FK_TrinhDoHocVan_LoaiBangCap_LoaiBangCapID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropTable(
                name: "ChungChi");

            migrationBuilder.DropTable(
                name: "ChuyenNganh");

            migrationBuilder.DropTable(
                name: "LoaiBangCap");

            migrationBuilder.DropTable(
                name: "LoaiChungChi");

            migrationBuilder.DropIndex(
                name: "IX_TrinhDoHocVan_ChuyenNganhID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropIndex(
                name: "IX_TrinhDoHocVan_LoaiBangCapID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropColumn(
                name: "ChuyenNganhID",
                table: "TrinhDoHocVan");

            migrationBuilder.DropColumn(
                name: "LoaiBangCapID",
                table: "TrinhDoHocVan");

            migrationBuilder.AddColumn<string>(
                name: "BangCap",
                table: "TrinhDoHocVan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ChuyenNganh",
                table: "TrinhDoHocVan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
