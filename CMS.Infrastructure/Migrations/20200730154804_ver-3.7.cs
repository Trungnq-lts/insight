using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver37 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LoaiKhaoSatId",
                table: "KhaoSat",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LoaiKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiKhaoSat = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiKhaoSat", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KhaoSat_LoaiKhaoSatId",
                table: "KhaoSat",
                column: "LoaiKhaoSatId");

            migrationBuilder.AddForeignKey(
                name: "FK_KhaoSat_LoaiKhaoSat_LoaiKhaoSatId",
                table: "KhaoSat",
                column: "LoaiKhaoSatId",
                principalTable: "LoaiKhaoSat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KhaoSat_LoaiKhaoSat_LoaiKhaoSatId",
                table: "KhaoSat");

            migrationBuilder.DropTable(
                name: "LoaiKhaoSat");

            migrationBuilder.DropIndex(
                name: "IX_KhaoSat_LoaiKhaoSatId",
                table: "KhaoSat");

            migrationBuilder.DropColumn(
                name: "LoaiKhaoSatId",
                table: "KhaoSat");
        }
    }
}
