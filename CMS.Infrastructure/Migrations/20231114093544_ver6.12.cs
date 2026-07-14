using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver612 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "CodeMau");

            migrationBuilder.AddColumn<string>(
                name: "CodeTestUnitTest",
                table: "CodeMau",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodeTestUnitTest",
                table: "CodeMau");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "CodeMau",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
