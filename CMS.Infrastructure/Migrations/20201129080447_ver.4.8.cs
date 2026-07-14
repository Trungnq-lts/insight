using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver48 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MauTinNhan",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatorId = table.Column<int>(nullable: false),
                    UpdaterId = table.Column<int>(nullable: true),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    UpdatedTime = table.Column<DateTime>(nullable: true),
                    TenMau = table.Column<string>(nullable: true),
                    GhiChu = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MauTinNhan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MauTinNhan_HocVien_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MauTinNhan_HocVien_UpdaterId",
                        column: x => x.UpdaterId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungQuanTam",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatorId = table.Column<int>(nullable: false),
                    UpdaterId = table.Column<int>(nullable: true),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    UpdatedTime = table.Column<DateTime>(nullable: true),
                    LinkFacebook = table.Column<string>(nullable: true),
                    HoTen = table.Column<string>(nullable: true),
                    Sdt = table.Column<string>(maxLength: 20, nullable: true),
                    TrangThaiHienTai = table.Column<int>(nullable: false),
                    GhiChu = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungQuanTam", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TinNhan",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MauTinNhanId = table.Column<int>(nullable: false),
                    CreatorId = table.Column<int>(nullable: false),
                    UpdaterId = table.Column<int>(nullable: true),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    UpdatedTime = table.Column<DateTime>(nullable: true),
                    NoiDung = table.Column<string>(nullable: true),
                    ThuTu = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinNhan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TinNhan_HocVien_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TinNhan_MauTinNhan_MauTinNhanId",
                        column: x => x.MauTinNhanId,
                        principalTable: "MauTinNhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TinNhan_HocVien_UpdaterId",
                        column: x => x.UpdaterId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MauTinNhan_CreatorId",
                table: "MauTinNhan",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MauTinNhan_UpdaterId",
                table: "MauTinNhan",
                column: "UpdaterId");

            migrationBuilder.CreateIndex(
                name: "IX_TinNhan_CreatorId",
                table: "TinNhan",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TinNhan_MauTinNhanId",
                table: "TinNhan",
                column: "MauTinNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_TinNhan_UpdaterId",
                table: "TinNhan",
                column: "UpdaterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NguoiDungQuanTam");

            migrationBuilder.DropTable(
                name: "TinNhan");

            migrationBuilder.DropTable(
                name: "MauTinNhan");
        }
    }
}
