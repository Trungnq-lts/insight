using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver502 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChiTietTepLamId",
                table: "MediaFiles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_ChiTietTepLamId",
                table: "MediaFiles",
                column: "ChiTietTepLamId");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaFiles_ChiTietTepLam_ChiTietTepLamId",
                table: "MediaFiles",
                column: "ChiTietTepLamId",
                principalTable: "ChiTietTepLam",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaFiles_ChiTietTepLam_ChiTietTepLamId",
                table: "MediaFiles");

            migrationBuilder.DropIndex(
                name: "IX_MediaFiles_ChiTietTepLamId",
                table: "MediaFiles");

            migrationBuilder.DropColumn(
                name: "ChiTietTepLamId",
                table: "MediaFiles");
        }
    }
}
