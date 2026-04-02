using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DO_AN_QLNS_TL.Migrations
{
    /// <inheritdoc />
    public partial class ChinhSuaTinhLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_HopDong_HopDongID",
                table: "BangLuong");

            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_NhanVien_NhanVienID",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "BaoHiemNhanVien",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "LuongChinh",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "LuongCoBan",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "LuongDongBaoHiem",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "LuongOT",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "NgayTinh",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "SoNgayCong",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "ThueTNCN",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongGioCong",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongGioOT",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongKhauTru",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongLuongThucLinh",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongPhuCap",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongThuNhap",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongThuong",
                table: "BangLuong");

            migrationBuilder.RenameColumn(
                name: "SoTien",
                table: "BangLuongChiTiet",
                newName: "TongThuong");

            migrationBuilder.RenameColumn(
                name: "Loai",
                table: "BangLuongChiTiet",
                newName: "TrangThai");

            migrationBuilder.AddColumn<decimal>(
                name: "BaoHiemNhanVien",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "HopDongID",
                table: "BangLuongChiTiet",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongChinh",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongCoBan",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongDongBaoHiem",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongOT",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTinh",
                table: "BangLuongChiTiet",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "NhanVienID",
                table: "BangLuongChiTiet",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoNgayCong",
                table: "BangLuongChiTiet",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ThueTNCN",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<double>(
                name: "TongGioCong",
                table: "BangLuongChiTiet",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TongGioOT",
                table: "BangLuongChiTiet",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<decimal>(
                name: "TongKhauTru",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongLuongThucLinh",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongPhuCap",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongThuNhap",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "NhanVienID",
                table: "BangLuong",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "HopDongID",
                table: "BangLuong",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_HopDongID",
                table: "BangLuongChiTiet",
                column: "HopDongID");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_NhanVienID",
                table: "BangLuongChiTiet",
                column: "NhanVienID");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_HopDong_HopDongID",
                table: "BangLuong",
                column: "HopDongID",
                principalTable: "HopDong",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_NhanVien_NhanVienID",
                table: "BangLuong",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_HopDong_HopDongID",
                table: "BangLuongChiTiet",
                column: "HopDongID",
                principalTable: "HopDong",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_NhanVien_NhanVienID",
                table: "BangLuongChiTiet",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_HopDong_HopDongID",
                table: "BangLuong");

            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_NhanVien_NhanVienID",
                table: "BangLuong");

            migrationBuilder.DropForeignKey(
                name: "FK_BangLuongChiTiet_HopDong_HopDongID",
                table: "BangLuongChiTiet");

            migrationBuilder.DropForeignKey(
                name: "FK_BangLuongChiTiet_NhanVien_NhanVienID",
                table: "BangLuongChiTiet");

            migrationBuilder.DropIndex(
                name: "IX_BangLuongChiTiet_HopDongID",
                table: "BangLuongChiTiet");

            migrationBuilder.DropIndex(
                name: "IX_BangLuongChiTiet_NhanVienID",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "BaoHiemNhanVien",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "HopDongID",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "LuongChinh",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "LuongCoBan",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "LuongDongBaoHiem",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "LuongOT",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "NgayTinh",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "NhanVienID",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "SoNgayCong",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "ThueTNCN",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongGioCong",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongGioOT",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongKhauTru",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongLuongThucLinh",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongPhuCap",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongThuNhap",
                table: "BangLuongChiTiet");

            migrationBuilder.RenameColumn(
                name: "TrangThai",
                table: "BangLuongChiTiet",
                newName: "Loai");

            migrationBuilder.RenameColumn(
                name: "TongThuong",
                table: "BangLuongChiTiet",
                newName: "SoTien");

            migrationBuilder.AlterColumn<int>(
                name: "NhanVienID",
                table: "BangLuong",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HopDongID",
                table: "BangLuong",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaoHiemNhanVien",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongChinh",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongCoBan",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongDongBaoHiem",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongOT",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTinh",
                table: "BangLuong",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "SoNgayCong",
                table: "BangLuong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ThueTNCN",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<double>(
                name: "TongGioCong",
                table: "BangLuong",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TongGioOT",
                table: "BangLuong",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<decimal>(
                name: "TongKhauTru",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongLuongThucLinh",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongPhuCap",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongThuNhap",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongThuong",
                table: "BangLuong",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_HopDong_HopDongID",
                table: "BangLuong",
                column: "HopDongID",
                principalTable: "HopDong",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_NhanVien_NhanVienID",
                table: "BangLuong",
                column: "NhanVienID",
                principalTable: "NhanVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
