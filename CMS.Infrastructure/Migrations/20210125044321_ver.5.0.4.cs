using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver504 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GioiThieu",
                table: "TrungTam",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkAnhDaiDien",
                table: "TrungTam",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkFaceBook",
                table: "TrungTam",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkKhac",
                table: "TrungTam",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkSkype",
                table: "TrungTam",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkWebsite",
                table: "TrungTam",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkYoutube",
                table: "TrungTam",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoTaNganhNghe",
                table: "TrungTam",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GioiThieu",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "LinkAnhDaiDien",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "LinkFaceBook",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "LinkKhac",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "LinkSkype",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "LinkWebsite",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "LinkYoutube",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "MoTaNganhNghe",
                table: "TrungTam");
        }
    }
}
