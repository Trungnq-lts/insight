using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver62 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Data",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    Content = table.Column<string>(nullable: true),
                    Machine = table.Column<bool>(nullable: false),
                    FailedResponding = table.Column<bool>(nullable: false),
                    Flagged = table.Column<bool>(nullable: false),
                    ConversationId = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Data", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConversationData",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    hocVienId = table.Column<int>(nullable: false),
                    DataId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversationData_Data_DataId",
                        column: x => x.DataId,
                        principalTable: "Data",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConversationData_HocVien_hocVienId",
                        column: x => x.hocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationData_DataId",
                table: "ConversationData",
                column: "DataId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationData_hocVienId",
                table: "ConversationData",
                column: "hocVienId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConversationData");

            migrationBuilder.DropTable(
                name: "Data");
        }
    }
}
