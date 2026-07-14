using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver35 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KhaoSatId",
                table: "BaiTap",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BaiTap_KhaoSatId",
                table: "BaiTap",
                column: "KhaoSatId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaiTap_KhaoSat_KhaoSatId",
                table: "BaiTap",
                column: "KhaoSatId",
                principalTable: "KhaoSat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaiTap_KhaoSat_KhaoSatId",
                table: "BaiTap");

            migrationBuilder.DropIndex(
                name: "IX_BaiTap_KhaoSatId",
                table: "BaiTap");

            migrationBuilder.DropColumn(
                name: "KhaoSatId",
                table: "BaiTap");
        }
    }
}
