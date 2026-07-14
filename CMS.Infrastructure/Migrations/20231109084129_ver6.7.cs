using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver67 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CodeMau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgonNguDauID = table.Column<int>(nullable: false),
                    BaiDauID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeMau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CodeMau_BaiDau_BaiDauID",
                        column: x => x.BaiDauID,
                        principalTable: "BaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CodeMau_NgonNguDau_NgonNguDauID",
                        column: x => x.NgonNguDauID,
                        principalTable: "NgonNguDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CodeMau_BaiDauID",
                table: "CodeMau",
                column: "BaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_CodeMau_NgonNguDauID",
                table: "CodeMau",
                column: "NgonNguDauID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CodeMau");
        }
    }
}
