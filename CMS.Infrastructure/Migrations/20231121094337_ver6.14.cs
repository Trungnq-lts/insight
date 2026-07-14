using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver614 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CodeMau_NgonNguDau_NgonNguDauID",
                table: "CodeMau");

            migrationBuilder.DropIndex(
                name: "IX_CodeMau_NgonNguDauID",
                table: "CodeMau");

            migrationBuilder.DropColumn(
                name: "NgonNguDauID",
                table: "CodeMau");

            migrationBuilder.AddColumn<int>(
                name: "LanguageChoice",
                table: "NgonNguLapTrinh",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NgonNguLapTrinhID",
                table: "CodeMau",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CodeMau_NgonNguLapTrinhID",
                table: "CodeMau",
                column: "NgonNguLapTrinhID");

            migrationBuilder.AddForeignKey(
                name: "FK_CodeMau_NgonNguLapTrinh_NgonNguLapTrinhID",
                table: "CodeMau",
                column: "NgonNguLapTrinhID",
                principalTable: "NgonNguLapTrinh",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CodeMau_NgonNguLapTrinh_NgonNguLapTrinhID",
                table: "CodeMau");

            migrationBuilder.DropIndex(
                name: "IX_CodeMau_NgonNguLapTrinhID",
                table: "CodeMau");

            migrationBuilder.DropColumn(
                name: "LanguageChoice",
                table: "NgonNguLapTrinh");

            migrationBuilder.DropColumn(
                name: "NgonNguLapTrinhID",
                table: "CodeMau");

            migrationBuilder.AddColumn<int>(
                name: "NgonNguDauID",
                table: "CodeMau",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CodeMau_NgonNguDauID",
                table: "CodeMau",
                column: "NgonNguDauID");

            migrationBuilder.AddForeignKey(
                name: "FK_CodeMau_NgonNguDau_NgonNguDauID",
                table: "CodeMau",
                column: "NgonNguDauID",
                principalTable: "NgonNguDau",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
