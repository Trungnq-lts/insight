using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver511 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietTepLam_NhanVien_NhanVienId",
                table: "ChiTietTepLam");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietTepLam_NhanVienId",
                table: "ChiTietTepLam");

            migrationBuilder.DropColumn(
                name: "NhanVienId",
                table: "ChiTietTepLam");

            migrationBuilder.AddColumn<int>(
                name: "TroGiangId",
                table: "ChiTietTepLam",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietTepLam_TroGiangId",
                table: "ChiTietTepLam",
                column: "TroGiangId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietTepLam_HocVien_TroGiangId",
                table: "ChiTietTepLam",
                column: "TroGiangId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietTepLam_HocVien_TroGiangId",
                table: "ChiTietTepLam");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietTepLam_TroGiangId",
                table: "ChiTietTepLam");

            migrationBuilder.DropColumn(
                name: "TroGiangId",
                table: "ChiTietTepLam");

            migrationBuilder.AddColumn<int>(
                name: "NhanVienId",
                table: "ChiTietTepLam",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietTepLam_NhanVienId",
                table: "ChiTietTepLam",
                column: "NhanVienId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietTepLam_NhanVien_NhanVienId",
                table: "ChiTietTepLam",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
