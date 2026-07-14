using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver601 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MoTaSuRoRang",
                table: "DanhGiaLamBaiTap",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SuRoRang",
                table: "DanhGiaLamBaiTap",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MoTaSuRoRang",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.DropColumn(
                name: "SuRoRang",
                table: "DanhGiaLamBaiTap");
        }
    }
}
