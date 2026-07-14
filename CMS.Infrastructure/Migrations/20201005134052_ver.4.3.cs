using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver43 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetaDescription",
                table: "DeThi",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaImage",
                table: "DeThi",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaRobots",
                table: "DeThi",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle",
                table: "DeThi",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaUrl",
                table: "DeThi",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetaDescription",
                table: "DeThi");

            migrationBuilder.DropColumn(
                name: "MetaImage",
                table: "DeThi");

            migrationBuilder.DropColumn(
                name: "MetaRobots",
                table: "DeThi");

            migrationBuilder.DropColumn(
                name: "MetaTitle",
                table: "DeThi");

            migrationBuilder.DropColumn(
                name: "MetaUrl",
                table: "DeThi");
        }
    }
}
