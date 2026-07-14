using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver49 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungQuanTam_CreatorId",
                table: "NguoiDungQuanTam",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungQuanTam_UpdaterId",
                table: "NguoiDungQuanTam",
                column: "UpdaterId");

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDungQuanTam_HocVien_CreatorId",
                table: "NguoiDungQuanTam",
                column: "CreatorId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDungQuanTam_HocVien_UpdaterId",
                table: "NguoiDungQuanTam",
                column: "UpdaterId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDungQuanTam_HocVien_CreatorId",
                table: "NguoiDungQuanTam");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDungQuanTam_HocVien_UpdaterId",
                table: "NguoiDungQuanTam");

            migrationBuilder.DropIndex(
                name: "IX_NguoiDungQuanTam_CreatorId",
                table: "NguoiDungQuanTam");

            migrationBuilder.DropIndex(
                name: "IX_NguoiDungQuanTam_UpdaterId",
                table: "NguoiDungQuanTam");
        }
    }
}
