using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver65 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaLamBaiTap_DanhGiaHocVien_DanhGiaHocVienId",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaLamBaiTap_HocVien_HocVienId",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.DropIndex(
                name: "IX_DanhGiaLamBaiTap_DanhGiaHocVienId",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.DropColumn(
                name: "DanhGiaHocVienId",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.AlterColumn<int>(
                name: "HocVienId",
                table: "DanhGiaLamBaiTap",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaLamBaiTap_HocVien_HocVienId",
                table: "DanhGiaLamBaiTap",
                column: "HocVienId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaLamBaiTap_HocVien_HocVienId",
                table: "DanhGiaLamBaiTap");

            migrationBuilder.AlterColumn<int>(
                name: "HocVienId",
                table: "DanhGiaLamBaiTap",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "DanhGiaHocVienId",
                table: "DanhGiaLamBaiTap",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaLamBaiTap_DanhGiaHocVienId",
                table: "DanhGiaLamBaiTap",
                column: "DanhGiaHocVienId");

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaLamBaiTap_DanhGiaHocVien_DanhGiaHocVienId",
                table: "DanhGiaLamBaiTap",
                column: "DanhGiaHocVienId",
                principalTable: "DanhGiaHocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaLamBaiTap_HocVien_HocVienId",
                table: "DanhGiaLamBaiTap",
                column: "HocVienId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
