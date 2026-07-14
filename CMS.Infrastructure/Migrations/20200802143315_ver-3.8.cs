using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver38 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GoiChuongTrinh",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenGoiChuongTrinh = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoiChuongTrinh", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoiKhoaHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhoaHocId = table.Column<int>(nullable: true),
                    GoiChuongTrinhId = table.Column<int>(nullable: true),
                    MoTa = table.Column<string>(nullable: true),
                    GiaThanh = table.Column<int>(nullable: false),
                    ThuTu = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoiKhoaHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoiKhoaHoc_GoiChuongTrinh_GoiChuongTrinhId",
                        column: x => x.GoiChuongTrinhId,
                        principalTable: "GoiChuongTrinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoiKhoaHoc_KhoaHoc_KhoaHocId",
                        column: x => x.KhoaHocId,
                        principalTable: "KhoaHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoiKhoaHoc_GoiChuongTrinhId",
                table: "GoiKhoaHoc",
                column: "GoiChuongTrinhId");

            migrationBuilder.CreateIndex(
                name: "IX_GoiKhoaHoc_KhoaHocId",
                table: "GoiKhoaHoc",
                column: "KhoaHocId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoiKhoaHoc");

            migrationBuilder.DropTable(
                name: "GoiChuongTrinh");
        }
    }
}
