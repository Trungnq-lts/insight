using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver510 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiemDanhHocVien_NhanVien_NguoiCapNhatId",
                table: "DiemDanhHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DiemDanhHocVien_NhanVien_NguoiTaoId",
                table: "DiemDanhHocVien");

            migrationBuilder.AddForeignKey(
                name: "FK_DiemDanhHocVien_HocVien_NguoiCapNhatId",
                table: "DiemDanhHocVien",
                column: "NguoiCapNhatId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DiemDanhHocVien_HocVien_NguoiTaoId",
                table: "DiemDanhHocVien",
                column: "NguoiTaoId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiemDanhHocVien_HocVien_NguoiCapNhatId",
                table: "DiemDanhHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DiemDanhHocVien_HocVien_NguoiTaoId",
                table: "DiemDanhHocVien");

            migrationBuilder.AddForeignKey(
                name: "FK_DiemDanhHocVien_NhanVien_NguoiCapNhatId",
                table: "DiemDanhHocVien",
                column: "NguoiCapNhatId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DiemDanhHocVien_NhanVien_NguoiTaoId",
                table: "DiemDanhHocVien",
                column: "NguoiTaoId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
