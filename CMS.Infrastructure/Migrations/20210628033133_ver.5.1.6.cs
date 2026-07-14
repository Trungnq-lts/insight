using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver516 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhanCongTroGiang",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: false),
                    TroGiangId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCongTroGiang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhanCongTroGiang_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanCongTroGiang_HocVien_TroGiangId",
                        column: x => x.TroGiangId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongTroGiang_HocVienId",
                table: "PhanCongTroGiang",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongTroGiang_TroGiangId",
                table: "PhanCongTroGiang",
                column: "TroGiangId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhanCongTroGiang");
        }
    }
}
