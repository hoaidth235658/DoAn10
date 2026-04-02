using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class HeThongTinhLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LuongNhanVien");

            migrationBuilder.CreateTable(
                name: "BangLuong",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Thang = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    HopDongID = table.Column<int>(type: "int", nullable: false),
                    LuongCoBan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoNgayCong = table.Column<int>(type: "int", nullable: false),
                    TongGioOT = table.Column<double>(type: "float", nullable: false),
                    LuongChinh = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LuongOT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TongPhuCap = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TongThuong = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TongKhauTru = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ThueTNCN = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LuongDongBaoHiem = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BaoHiemNhanVien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TongThuNhap = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TongLuongThucLinh = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NgayTinh = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangLuong", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BangLuong_HopDong_HopDongID",
                        column: x => x.HopDongID,
                        principalTable: "HopDong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BangLuong_NhanVien_NhanVienID",
                        column: x => x.NhanVienID,
                        principalTable: "NhanVien",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KhauTru",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    Thang = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhauTru", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ThueTNCN",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ThuNhapTu = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ThuNhapDen = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ThueSuat = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThueTNCN", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Thuong",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    Thang = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Thuong", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BangLuongChiTiet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BangLuongId = table.Column<int>(type: "int", nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenKhoan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangLuongChiTiet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BangLuongChiTiet_BangLuong_BangLuongId",
                        column: x => x.BangLuongId,
                        principalTable: "BangLuong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_HopDongID",
                table: "BangLuong",
                column: "HopDongID");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_NhanVienID",
                table: "BangLuong",
                column: "NhanVienID");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_BangLuongId",
                table: "BangLuongChiTiet",
                column: "BangLuongId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BangLuongChiTiet");

            migrationBuilder.DropTable(
                name: "KhauTru");

            migrationBuilder.DropTable(
                name: "ThueTNCN");

            migrationBuilder.DropTable(
                name: "Thuong");

            migrationBuilder.DropTable(
                name: "BangLuong");

            migrationBuilder.CreateTable(
                name: "LuongNhanVien",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    HopDongID = table.Column<int>(type: "int", nullable: false),
                    KhauTru = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Nam = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoNgayCong = table.Column<int>(type: "int", nullable: false),
                    Thang = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Thuong = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TongLuong = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LuongNhanVien", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LuongNhanVien_NhanVien_NhanVienID",
                        column: x => x.NhanVienID,
                        principalTable: "NhanVien",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LuongNhanVien_NhanVienID",
                table: "LuongNhanVien",
                column: "NhanVienID");
        }
    }
}
