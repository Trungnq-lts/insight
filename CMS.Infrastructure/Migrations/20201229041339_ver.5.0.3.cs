using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver503 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaFiles_ChiTietTepLam_ChiTietTepLamId",
                table: "MediaFiles");

            migrationBuilder.DropIndex(
                name: "IX_MediaFiles_ChiTietTepLamId",
                table: "MediaFiles");

            migrationBuilder.DropColumn(
                name: "ChiTietTepLamId",
                table: "MediaFiles");

            migrationBuilder.CreateTable(
                name: "MediaFileBaiLam",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MediaFileId = table.Column<int>(nullable: false),
                    ChiTietTepLamId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaFileBaiLam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MediaFileBaiLam_ChiTietTepLam_ChiTietTepLamId",
                        column: x => x.ChiTietTepLamId,
                        principalTable: "ChiTietTepLam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MediaFileBaiLam_MediaFiles_MediaFileId",
                        column: x => x.MediaFileId,
                        principalTable: "MediaFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MediaFileBaiLam_ChiTietTepLamId",
                table: "MediaFileBaiLam",
                column: "ChiTietTepLamId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaFileBaiLam_MediaFileId",
                table: "MediaFileBaiLam",
                column: "MediaFileId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MediaFileBaiLam");

            migrationBuilder.AddColumn<int>(
                name: "ChiTietTepLamId",
                table: "MediaFiles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_ChiTietTepLamId",
                table: "MediaFiles",
                column: "ChiTietTepLamId");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaFiles_ChiTietTepLam_ChiTietTepLamId",
                table: "MediaFiles",
                column: "ChiTietTepLamId",
                principalTable: "ChiTietTepLam",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
