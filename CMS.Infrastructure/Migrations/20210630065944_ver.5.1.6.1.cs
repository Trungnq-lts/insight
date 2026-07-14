using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver5161 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_HocVienId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_TroGiangId",
                table: "PhanCongTroGiang");

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_HocVienId",
                table: "PhanCongTroGiang",
                column: "HocVienId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_TroGiangId",
                table: "PhanCongTroGiang",
                column: "TroGiangId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_HocVienId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_TroGiangId",
                table: "PhanCongTroGiang");

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_HocVienId",
                table: "PhanCongTroGiang",
                column: "HocVienId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongTroGiang_HocVien_TroGiangId",
                table: "PhanCongTroGiang",
                column: "TroGiangId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
