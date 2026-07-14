using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver66 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CapDoBaiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDoKho = table.Column<string>(nullable: true),
                    TileNhan = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapDoBaiDau", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DangKyThiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayDangKy = table.Column<DateTime>(nullable: false),
                    TenThiDau = table.Column<string>(nullable: true),
                    Avatar = table.Column<string>(nullable: true),
                    Gmail = table.Column<string>(nullable: true),
                    FBAccountID = table.Column<string>(nullable: true),
                    SDT = table.Column<string>(nullable: true),
                    SinhNam = table.Column<int>(nullable: false),
                    NangLucLapTrinh = table.Column<string>(nullable: true),
                    NgonNguLapTrinh = table.Column<string>(nullable: true),
                    HocTruongHoc = table.Column<string>(nullable: true),
                    NgheNghiep = table.Column<string>(nullable: true),
                    MongMuon = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyThiDau", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EloRank",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCapDo = table.Column<string>(nullable: true),
                    HinhAnh = table.Column<string>(nullable: true),
                    MoTa = table.Column<string>(nullable: true),
                    GiaTriTu = table.Column<int>(nullable: false),
                    GiaTriDen = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EloRank", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LuatTinhDiem",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLuat = table.Column<string>(nullable: true),
                    MoTa = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LuatTinhDiem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NgonNguLapTrinh",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNgonNgu = table.Column<string>(nullable: true),
                    KeyMonaca = table.Column<string>(nullable: true),
                    MoTa = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NgonNguLapTrinh", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ThanhTich",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenThanhTich = table.Column<string>(nullable: true),
                    ThuHangTu = table.Column<int>(nullable: false),
                    ThuHangDen = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhTich", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TheThucThiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTheThuc = table.Column<string>(nullable: true),
                    MoTa = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TheThucThiDau", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoiThu",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiDungID = table.Column<int>(nullable: false),
                    DangKyThiDauID = table.Column<int>(nullable: false),
                    EloRankID = table.Column<int>(nullable: false),
                    SoEloHienTai = table.Column<int>(nullable: false),
                    HocVienId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoiThu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoiThu_DangKyThiDau_DangKyThiDauID",
                        column: x => x.DangKyThiDauID,
                        principalTable: "DangKyThiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DoiThu_EloRank_EloRankID",
                        column: x => x.EloRankID,
                        principalTable: "EloRank",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DoiThu_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KeyWordNgonNguLapTrinh",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgonNguLapTrinhId = table.Column<int>(nullable: false),
                    KeyWord = table.Column<string>(nullable: true)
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
                name: "GiaiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TheThucThiDauID = table.Column<int>(nullable: false),
                    TenGiaiDau = table.Column<string>(nullable: true),
                    HinhAnh = table.Column<string>(nullable: true),
                    MoTaNgan = table.Column<string>(nullable: true),
                    ThoiGianBatDau = table.Column<DateTime>(nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(nullable: false),
                    DieuLe = table.Column<string>(nullable: true),
                    SoVong = table.Column<int>(nullable: false),
                    GioiHanSoDoiThu = table.Column<int>(nullable: false),
                    GioiHanElo = table.Column<int>(nullable: false),
                    TrangThai = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaiDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiaiDau_TheThucThiDau_TheThucThiDauID",
                        column: x => x.TheThucThiDauID,
                        principalTable: "TheThucThiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NgonNguDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaiDauID = table.Column<int>(nullable: false),
                    NgonNguLapTrinhID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NgonNguDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NgonNguDau_GiaiDau_GiaiDauID",
                        column: x => x.GiaiDauID,
                        principalTable: "GiaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NgonNguDau_NgonNguLapTrinh_NgonNguLapTrinhID",
                        column: x => x.NgonNguLapTrinhID,
                        principalTable: "NgonNguLapTrinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThanhTichGiaiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ThanhTichID = table.Column<int>(nullable: false),
                    GiaiDauID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhTichGiaiDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThanhTichGiaiDau_GiaiDau_GiaiDauID",
                        column: x => x.GiaiDauID,
                        principalTable: "GiaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ThanhTichGiaiDau_ThanhTich_ThanhTichID",
                        column: x => x.ThanhTichID,
                        principalTable: "ThanhTich",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VongDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaiDauID = table.Column<int>(nullable: false),
                    LuatTinhDiemID = table.Column<int>(nullable: false),
                    ThuTu = table.Column<int>(nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(nullable: false),
                    MoTa = table.Column<string>(nullable: true),
                    DiemDauVao = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VongDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VongDau_GiaiDau_GiaiDauID",
                        column: x => x.GiaiDauID,
                        principalTable: "GiaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VongDau_LuatTinhDiem_LuatTinhDiemID",
                        column: x => x.LuatTinhDiemID,
                        principalTable: "LuatTinhDiem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichSuThiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoiThuID = table.Column<int>(nullable: false),
                    GiaiDauID = table.Column<int>(nullable: false),
                    ThanhTichGiaiDauID = table.Column<int>(nullable: false),
                    EloThuong = table.Column<int>(nullable: false),
                    EloGiaiDau = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuThiDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuThiDau_DoiThu_DoiThuID",
                        column: x => x.DoiThuID,
                        principalTable: "DoiThu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichSuThiDau_GiaiDau_GiaiDauID",
                        column: x => x.GiaiDauID,
                        principalTable: "GiaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichSuThiDau_ThanhTichGiaiDau_ThanhTichGiaiDauID",
                        column: x => x.ThanhTichGiaiDauID,
                        principalTable: "ThanhTichGiaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VongDauID = table.Column<int>(nullable: false),
                    CapDoBaiDauID = table.Column<int>(nullable: false),
                    TieuDe = table.Column<string>(nullable: true),
                    NoiDung = table.Column<string>(nullable: true),
                    GoiY = table.Column<string>(nullable: true),
                    LyThuyet = table.Column<string>(nullable: true),
                    HuongDan = table.Column<string>(nullable: true),
                    SoTestCase = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaiDau_CapDoBaiDau_CapDoBaiDauID",
                        column: x => x.CapDoBaiDauID,
                        principalTable: "CapDoBaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaiDau_VongDau_VongDauID",
                        column: x => x.VongDauID,
                        principalTable: "VongDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DuVongDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VongDauID = table.Column<int>(nullable: false),
                    DoiThuID = table.Column<int>(nullable: false),
                    NgonNguLapTrinhID = table.Column<int>(nullable: false),
                    ThoiGianVao = table.Column<DateTime>(nullable: false),
                    ThoiGianDen = table.Column<DateTime>(nullable: false),
                    DiemSoTong = table.Column<double>(nullable: false),
                    SoBaiLam = table.Column<int>(nullable: false),
                    TongSoBai = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuVongDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuVongDau_DoiThu_DoiThuID",
                        column: x => x.DoiThuID,
                        principalTable: "DoiThu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DuVongDau_NgonNguLapTrinh_NgonNguLapTrinhID",
                        column: x => x.NgonNguLapTrinhID,
                        principalTable: "NgonNguLapTrinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DuVongDau_VongDau_VongDauID",
                        column: x => x.VongDauID,
                        principalTable: "VongDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiThiDau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VongDauID = table.Column<int>(nullable: false),
                    BaiDauID = table.Column<int>(nullable: false),
                    ThuTu = table.Column<int>(nullable: false),
                    TongDiem = table.Column<double>(nullable: false),
                    SoTestCase = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiThiDau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaiThiDau_BaiDau_BaiDauID",
                        column: x => x.BaiDauID,
                        principalTable: "BaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaiThiDau_VongDau_VongDauID",
                        column: x => x.VongDauID,
                        principalTable: "VongDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestCase",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaiDauID = table.Column<int>(nullable: false),
                    ThuTu = table.Column<int>(nullable: false),
                    Output = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestCase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestCase_BaiDau_BaiDauID",
                        column: x => x.BaiDauID,
                        principalTable: "BaiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiLam",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaiThiDauID = table.Column<int>(nullable: false),
                    DoiThuID = table.Column<int>(nullable: false),
                    NoiDungCode = table.Column<string>(nullable: true),
                    SoTestCasePass = table.Column<int>(nullable: false),
                    TongThoiGianChay = table.Column<double>(nullable: false),
                    KetQuaBai = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiLam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaiLam_BaiThiDau_BaiThiDauID",
                        column: x => x.BaiThiDauID,
                        principalTable: "BaiThiDau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaiLam_DoiThu_DoiThuID",
                        column: x => x.DoiThuID,
                        principalTable: "DoiThu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThamSoTestCase",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(nullable: true),
                    value = table.Column<string>(nullable: true),
                    TestCaseID = table.Column<int>(nullable: false)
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

            migrationBuilder.CreateTable(
                name: "ChayTestCase",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaiLamID = table.Column<int>(nullable: false),
                    TestCaseID = table.Column<int>(nullable: false),
                    KetQua = table.Column<string>(nullable: true),
                    ThoiGianChay = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChayTestCase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChayTestCase_BaiLam_BaiLamID",
                        column: x => x.BaiLamID,
                        principalTable: "BaiLam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChayTestCase_TestCase_TestCaseID",
                        column: x => x.TestCaseID,
                        principalTable: "TestCase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaiDau_CapDoBaiDauID",
                table: "BaiDau",
                column: "CapDoBaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_BaiDau_VongDauID",
                table: "BaiDau",
                column: "VongDauID");

            migrationBuilder.CreateIndex(
                name: "IX_BaiLam_BaiThiDauID",
                table: "BaiLam",
                column: "BaiThiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_BaiLam_DoiThuID",
                table: "BaiLam",
                column: "DoiThuID");

            migrationBuilder.CreateIndex(
                name: "IX_BaiThiDau_BaiDauID",
                table: "BaiThiDau",
                column: "BaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_BaiThiDau_VongDauID",
                table: "BaiThiDau",
                column: "VongDauID");

            migrationBuilder.CreateIndex(
                name: "IX_ChayTestCase_BaiLamID",
                table: "ChayTestCase",
                column: "BaiLamID");

            migrationBuilder.CreateIndex(
                name: "IX_ChayTestCase_TestCaseID",
                table: "ChayTestCase",
                column: "TestCaseID");

            migrationBuilder.CreateIndex(
                name: "IX_DoiThu_DangKyThiDauID",
                table: "DoiThu",
                column: "DangKyThiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_DoiThu_EloRankID",
                table: "DoiThu",
                column: "EloRankID");

            migrationBuilder.CreateIndex(
                name: "IX_DoiThu_HocVienId",
                table: "DoiThu",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_DuVongDau_DoiThuID",
                table: "DuVongDau",
                column: "DoiThuID");

            migrationBuilder.CreateIndex(
                name: "IX_DuVongDau_NgonNguLapTrinhID",
                table: "DuVongDau",
                column: "NgonNguLapTrinhID");

            migrationBuilder.CreateIndex(
                name: "IX_DuVongDau_VongDauID",
                table: "DuVongDau",
                column: "VongDauID");

            migrationBuilder.CreateIndex(
                name: "IX_GiaiDau_TheThucThiDauID",
                table: "GiaiDau",
                column: "TheThucThiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_KeyWordNgonNguLapTrinh_NgonNguLapTrinhId",
                table: "KeyWordNgonNguLapTrinh",
                column: "NgonNguLapTrinhId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuThiDau_DoiThuID",
                table: "LichSuThiDau",
                column: "DoiThuID");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuThiDau_GiaiDauID",
                table: "LichSuThiDau",
                column: "GiaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuThiDau_ThanhTichGiaiDauID",
                table: "LichSuThiDau",
                column: "ThanhTichGiaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_NgonNguDau_GiaiDauID",
                table: "NgonNguDau",
                column: "GiaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_NgonNguDau_NgonNguLapTrinhID",
                table: "NgonNguDau",
                column: "NgonNguLapTrinhID");

            migrationBuilder.CreateIndex(
                name: "IX_TestCase_BaiDauID",
                table: "TestCase",
                column: "BaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_ThamSoTestCase_TestCaseID",
                table: "ThamSoTestCase",
                column: "TestCaseID");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhTichGiaiDau_GiaiDauID",
                table: "ThanhTichGiaiDau",
                column: "GiaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhTichGiaiDau_ThanhTichID",
                table: "ThanhTichGiaiDau",
                column: "ThanhTichID");

            migrationBuilder.CreateIndex(
                name: "IX_VongDau_GiaiDauID",
                table: "VongDau",
                column: "GiaiDauID");

            migrationBuilder.CreateIndex(
                name: "IX_VongDau_LuatTinhDiemID",
                table: "VongDau",
                column: "LuatTinhDiemID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChayTestCase");

            migrationBuilder.DropTable(
                name: "DuVongDau");

            migrationBuilder.DropTable(
                name: "KeyWordNgonNguLapTrinh");

            migrationBuilder.DropTable(
                name: "LichSuThiDau");

            migrationBuilder.DropTable(
                name: "NgonNguDau");

            migrationBuilder.DropTable(
                name: "ThamSoTestCase");

            migrationBuilder.DropTable(
                name: "BaiLam");

            migrationBuilder.DropTable(
                name: "ThanhTichGiaiDau");

            migrationBuilder.DropTable(
                name: "NgonNguLapTrinh");

            migrationBuilder.DropTable(
                name: "TestCase");

            migrationBuilder.DropTable(
                name: "BaiThiDau");

            migrationBuilder.DropTable(
                name: "DoiThu");

            migrationBuilder.DropTable(
                name: "ThanhTich");

            migrationBuilder.DropTable(
                name: "BaiDau");

            migrationBuilder.DropTable(
                name: "DangKyThiDau");

            migrationBuilder.DropTable(
                name: "EloRank");

            migrationBuilder.DropTable(
                name: "CapDoBaiDau");

            migrationBuilder.DropTable(
                name: "VongDau");

            migrationBuilder.DropTable(
                name: "GiaiDau");

            migrationBuilder.DropTable(
                name: "LuatTinhDiem");

            migrationBuilder.DropTable(
                name: "TheThucThiDau");
        }
    }
}
