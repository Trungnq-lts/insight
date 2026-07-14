using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver68 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "CodeMau",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultBaiDau",
                table: "BaiDau",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "CodeMau");

            migrationBuilder.DropColumn(
                name: "ResultBaiDau",
                table: "BaiDau");
        }
    }
}
