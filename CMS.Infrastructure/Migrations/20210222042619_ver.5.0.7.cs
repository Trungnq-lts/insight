using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver507 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GiamSatDiemDanh",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayDiemDanh = table.Column<DateTime>(type: "Date", nullable: false),
                    SoLuongHocVienTroGiangCheck = table.Column<int>(nullable: false),
                    SoLuongHocVienOnline = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiamSatDiemDanh", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GiamSatDiemDanh_NgayDiemDanh",
                table: "GiamSatDiemDanh",
                column: "NgayDiemDanh",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GiamSatDiemDanh");
        }
    }
}
