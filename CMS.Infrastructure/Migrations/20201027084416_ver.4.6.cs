using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver46 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianBatDau",
                table: "TienDoHoc",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianGioiHan",
                table: "TienDoHoc",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianHoanThanh",
                table: "TienDoHoc",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThoiGianBatDau",
                table: "TienDoHoc");

            migrationBuilder.DropColumn(
                name: "ThoiGianGioiHan",
                table: "TienDoHoc");

            migrationBuilder.DropColumn(
                name: "ThoiGianHoanThanh",
                table: "TienDoHoc");
        }
    }
}
