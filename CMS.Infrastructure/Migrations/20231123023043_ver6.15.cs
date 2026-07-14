using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver615 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoiThu_HocVien_HocVienId",
                table: "DoiThu");

            migrationBuilder.DropColumn(
                name: "NguoiDungID",
                table: "DoiThu");

            migrationBuilder.RenameColumn(
                name: "HocVienId",
                table: "DoiThu",
                newName: "HocVienID");

            migrationBuilder.RenameIndex(
                name: "IX_DoiThu_HocVienId",
                table: "DoiThu",
                newName: "IX_DoiThu_HocVienID");

            migrationBuilder.AlterColumn<int>(
                name: "HocVienID",
                table: "DoiThu",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenDoKho",
                table: "CapDoTestCase",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "TileNhan",
                table: "CapDoBaiDau",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DoiThu_HocVien_HocVienID",
                table: "DoiThu",
                column: "HocVienID",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoiThu_HocVien_HocVienID",
                table: "DoiThu");

            migrationBuilder.RenameColumn(
                name: "HocVienID",
                table: "DoiThu",
                newName: "HocVienId");

            migrationBuilder.RenameIndex(
                name: "IX_DoiThu_HocVienID",
                table: "DoiThu",
                newName: "IX_DoiThu_HocVienId");

            migrationBuilder.AlterColumn<int>(
                name: "HocVienId",
                table: "DoiThu",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungID",
                table: "DoiThu",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenDoKho",
                table: "CapDoTestCase",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TileNhan",
                table: "CapDoBaiDau",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddForeignKey(
                name: "FK_DoiThu_HocVien_HocVienId",
                table: "DoiThu",
                column: "HocVienId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
