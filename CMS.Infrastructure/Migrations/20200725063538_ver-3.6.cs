using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver36 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KyHieu",
                table: "CauHoi",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoaiCauHoiId",
                table: "CauHoi",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LoaiCauHoi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiCauHoi = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiCauHoi", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CauHoi_LoaiCauHoiId",
                table: "CauHoi",
                column: "LoaiCauHoiId");

            migrationBuilder.AddForeignKey(
                name: "FK_CauHoi_LoaiCauHoi_LoaiCauHoiId",
                table: "CauHoi",
                column: "LoaiCauHoiId",
                principalTable: "LoaiCauHoi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CauHoi_LoaiCauHoi_LoaiCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropTable(
                name: "LoaiCauHoi");

            migrationBuilder.DropIndex(
                name: "IX_CauHoi_LoaiCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropColumn(
                name: "KyHieu",
                table: "CauHoi");

            migrationBuilder.DropColumn(
                name: "LoaiCauHoiId",
                table: "CauHoi");
        }
    }
}
