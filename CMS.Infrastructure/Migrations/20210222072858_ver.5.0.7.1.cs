using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver5071 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuongHocVienOnline",
                table: "GiamSatDiemDanh");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienTroGiangCheck",
                table: "GiamSatDiemDanh");

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienOnlineCaChieu",
                table: "GiamSatDiemDanh",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienOnlineCaSang",
                table: "GiamSatDiemDanh",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienOnlineCaToi",
                table: "GiamSatDiemDanh",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienTroGiangCheckCaChieu",
                table: "GiamSatDiemDanh",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienTroGiangCheckCaSang",
                table: "GiamSatDiemDanh",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienTroGiangCheckCaToi",
                table: "GiamSatDiemDanh",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuongHocVienOnlineCaChieu",
                table: "GiamSatDiemDanh");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienOnlineCaSang",
                table: "GiamSatDiemDanh");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienOnlineCaToi",
                table: "GiamSatDiemDanh");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienTroGiangCheckCaChieu",
                table: "GiamSatDiemDanh");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienTroGiangCheckCaSang",
                table: "GiamSatDiemDanh");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienTroGiangCheckCaToi",
                table: "GiamSatDiemDanh");

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienOnline",
                table: "GiamSatDiemDanh",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienTroGiangCheck",
                table: "GiamSatDiemDanh",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
