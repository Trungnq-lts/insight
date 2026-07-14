using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver33 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DiemDanhGiaTrungBinh",
                table: "BaiTap",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DanhGiaBaiTap",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: true),
                    BaiTapId = table.Column<int>(nullable: true),
                    TieuDe = table.Column<string>(nullable: true),
                    NoiDung = table.Column<string>(nullable: true),
                    DiemDanhGia = table.Column<double>(nullable: true),
                    ThoiGianDanhGia = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGiaBaiTap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhGiaBaiTap_BaiTap_BaiTapId",
                        column: x => x.BaiTapId,
                        principalTable: "BaiTap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhGiaBaiTap_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaBaiTap_BaiTapId",
                table: "DanhGiaBaiTap",
                column: "BaiTapId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaBaiTap_HocVienId",
                table: "DanhGiaBaiTap",
                column: "HocVienId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanhGiaBaiTap");

            migrationBuilder.DropColumn(
                name: "DiemDanhGiaTrungBinh",
                table: "BaiTap");
        }
    }
}
