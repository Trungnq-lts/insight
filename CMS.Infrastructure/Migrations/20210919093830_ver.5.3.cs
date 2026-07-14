using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver53 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CauHoiPhongVan");

            migrationBuilder.DropTable(
                name: "KyNangCongViec");

            migrationBuilder.DropTable(
                name: "VanDePhongVan");

            migrationBuilder.DropTable(
                name: "GoiCongViec");

            migrationBuilder.DropTable(
                name: "LoaiKyNang");

            migrationBuilder.DropTable(
                name: "LoaiCongViec");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoaiCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiCongViec = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiCongViec", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiKyNang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiKyNang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiKyNang", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VanDePhongVan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVanDe = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VanDePhongVan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoiCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Account = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CoNguoiNhan = table.Column<bool>(type: "bit", nullable: false),
                    Gia = table.Column<float>(type: "real", nullable: false),
                    LoaiCongViecId = table.Column<int>(type: "int", nullable: true),
                    NgayHetHan = table.Column<DateTime>(type: "DateTime", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "DateTime", nullable: true),
                    TenGoiCongViec = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoiCongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoiCongViec_LoaiCongViec_LoaiCongViecId",
                        column: x => x.LoaiCongViecId,
                        principalTable: "LoaiCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CauHoiPhongVan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CauHoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CauTraLoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonHocID = table.Column<int>(type: "int", nullable: true),
                    VanDePhongVanId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHoiPhongVan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CauHoiPhongVan_MonHoc_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CauHoiPhongVan_VanDePhongVan_VanDePhongVanId",
                        column: x => x.VanDePhongVanId,
                        principalTable: "VanDePhongVan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KyNangCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoiCongViecId = table.Column<int>(type: "int", nullable: true),
                    LoaiKyNangId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyNangCongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KyNangCongViec_GoiCongViec_GoiCongViecId",
                        column: x => x.GoiCongViecId,
                        principalTable: "GoiCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KyNangCongViec_LoaiKyNang_LoaiKyNangId",
                        column: x => x.LoaiKyNangId,
                        principalTable: "LoaiKyNang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiPhongVan_MonHocID",
                table: "CauHoiPhongVan",
                column: "MonHocID");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiPhongVan_VanDePhongVanId",
                table: "CauHoiPhongVan",
                column: "VanDePhongVanId");

            migrationBuilder.CreateIndex(
                name: "IX_GoiCongViec_LoaiCongViecId",
                table: "GoiCongViec",
                column: "LoaiCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_KyNangCongViec_GoiCongViecId",
                table: "KyNangCongViec",
                column: "GoiCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_KyNangCongViec_LoaiKyNangId",
                table: "KyNangCongViec",
                column: "LoaiKyNangId");
        }
    }
}
