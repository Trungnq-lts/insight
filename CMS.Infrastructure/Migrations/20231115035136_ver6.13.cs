using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver613 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodeTestUnitTest",
                table: "CodeMau");

            migrationBuilder.DropColumn(
                name: "CodeUnitTest",
                table: "BaiDau");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodeTestUnitTest",
                table: "CodeMau",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodeUnitTest",
                table: "BaiDau",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
