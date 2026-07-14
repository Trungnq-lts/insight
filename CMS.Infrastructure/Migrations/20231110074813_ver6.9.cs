using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver69 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichSuThiDau_ThanhTichGiaiDau_ThanhTichGiaiDauID",
                table: "LichSuThiDau");

            migrationBuilder.DropTable(
                name: "KeyWordNgonNguLapTrinh");

            migrationBuilder.DropTable(
                name: "ThamSoTestCase");

            migrationBuilder.DropIndex(
                name: "IX_LichSuThiDau_ThanhTichGiaiDauID",
                table: "LichSuThiDau");

            migrationBuilder.DropColumn(
                name: "ThanhTichGiaiDauID",
                table: "LichSuThiDau");

            migrationBuilder.AddColumn<double>(
                name: "EloDauVao",
                table: "VongDau",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "CapDoTestCaseID",
                table: "TestCase",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Input",
                table: "TestCase",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ThoiGianGioiHan",
                table: "TestCase",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateTable(
                name: "Argument",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaiDauID = table.Column<int>(nullable: false),
                    MucDoUuTien = table.Column<int>(nullable: false),
                    NoiDung = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Argument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Argument_BaiDau_BaiDauID",
                        column: x => x.BaiDauID,
                        principalTable: "BaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CapDoTestCase",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDoKho = table.Column<int>(nullable: false),
                    TitleNhan = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapDoTestCase", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ThanhTichDatDuoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ThanhTichGaiDauID = table.Column<int>(nullable: false),
                    LichSuThiDauID = table.Column<int>(nullable: false),
                    ThuHangDatDuoc = table.Column<string>(nullable: true),
                    ThanhTichGiaiDauId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhTichDatDuoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThanhTichDatDuoc_LichSuThiDau_LichSuThiDauID",
                        column: x => x.LichSuThiDauID,
                        principalTable: "LichSuThiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ThanhTichDatDuoc_ThanhTichGiaiDau_ThanhTichGiaiDauId",
                        column: x => x.ThanhTichGiaiDauId,
                        principalTable: "ThanhTichGiaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestCase_CapDoTestCaseID",
                table: "TestCase",
                column: "CapDoTestCaseID");

            migrationBuilder.CreateIndex(
                name: "IX_Argument_BaiDauID",
                table: "Argument",
                column: "BaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhTichDatDuoc_LichSuThiDauID",
                table: "ThanhTichDatDuoc",
                column: "LichSuThiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhTichDatDuoc_ThanhTichGiaiDauId",
                table: "ThanhTichDatDuoc",
                column: "ThanhTichGiaiDauId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestCase_CapDoTestCase_CapDoTestCaseID",
                table: "TestCase",
                column: "CapDoTestCaseID",
                principalTable: "CapDoTestCase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestCase_CapDoTestCase_CapDoTestCaseID",
                table: "TestCase");

            migrationBuilder.DropTable(
                name: "Argument");

            migrationBuilder.DropTable(
                name: "CapDoTestCase");

            migrationBuilder.DropTable(
                name: "ThanhTichDatDuoc");

            migrationBuilder.DropIndex(
                name: "IX_TestCase_CapDoTestCaseID",
                table: "TestCase");

            migrationBuilder.DropColumn(
                name: "EloDauVao",
                table: "VongDau");

            migrationBuilder.DropColumn(
                name: "CapDoTestCaseID",
                table: "TestCase");

            migrationBuilder.DropColumn(
                name: "Input",
                table: "TestCase");

            migrationBuilder.DropColumn(
                name: "ThoiGianGioiHan",
                table: "TestCase");

            migrationBuilder.AddColumn<int>(
                name: "ThanhTichGiaiDauID",
                table: "LichSuThiDau",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "KeyWordNgonNguLapTrinh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KeyWord = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgonNguLapTrinhId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeyWordNgonNguLapTrinh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KeyWordNgonNguLapTrinh_NgonNguLapTrinh_NgonNguLapTrinhId",
                        column: x => x.NgonNguLapTrinhId,
                        principalTable: "NgonNguLapTrinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThamSoTestCase",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestCaseID = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThamSoTestCase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThamSoTestCase_TestCase_TestCaseID",
                        column: x => x.TestCaseID,
                        principalTable: "TestCase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuThiDau_ThanhTichGiaiDauID",
                table: "LichSuThiDau",
                column: "ThanhTichGiaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_KeyWordNgonNguLapTrinh_NgonNguLapTrinhId",
                table: "KeyWordNgonNguLapTrinh",
                column: "NgonNguLapTrinhId");

            migrationBuilder.CreateIndex(
                name: "IX_ThamSoTestCase_TestCaseID",
                table: "ThamSoTestCase",
                column: "TestCaseID");

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuThiDau_ThanhTichGiaiDau_ThanhTichGiaiDauID",
                table: "LichSuThiDau",
                column: "ThanhTichGiaiDauID",
                principalTable: "ThanhTichGiaiDau",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
