using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver64 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HocVienId",
                table: "HocVien",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HocVienId",
                table: "DanhGiaLamBaiTap",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_HocVienId",
                table: "HocVien",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaLamBaiTap_HocVienId",
                table: "DanhGiaLamBaiTap",
                column: "HocVienId");

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaLamBaiTap_HocVien_HocVienId",
                table: "DanhGiaLamBaiTap",
                column: "HocVienId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HocVien_HocVien_HocVienId",
                table: "HocVien",
                column: "HocVienId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaLamBaiTap_HocVien_HocVienId",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.DropForeignKey(
                name: "FK_HocVien_HocVien_HocVienId",
                table: "HocVien");

            migrationBuilder.DropIndex(
                name: "IX_HocVien_HocVienId",
                table: "HocVien");

            migrationBuilder.DropIndex(
                name: "IX_DanhGiaLamBaiTap_HocVienId",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.DropColumn(
                name: "HocVienId",
                table: "HocVien");

            migrationBuilder.DropColumn(
                name: "HocVienId",
                table: "DanhGiaLamBaiTap");
        }
    }
}
