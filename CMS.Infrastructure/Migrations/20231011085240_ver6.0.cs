using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver60 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NoiQuyTrungTamFile",
                table: "TrungTam",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienCa1",
                table: "TrungTam",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienCa2",
                table: "TrungTam",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienCa3",
                table: "TrungTam",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongHocVienOnline",
                table: "TrungTam",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongTroGiang",
                table: "TrungTam",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KhoaHocId",
                table: "PhanCongTroGiang",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MonHocId",
                table: "PhanCongTroGiang",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PhanCongDen",
                table: "PhanCongTroGiang",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianPhanCong",
                table: "PhanCongTroGiang",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TrangThai",
                table: "PhanCongTroGiang",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "DaDanhGia",
                table: "LamBaiTap",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SoThangHoc",
                table: "KhoaHoc",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ChatBot",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaChatBot = table.Column<string>(maxLength: 200, nullable: true),
                    HocVienId = table.Column<int>(nullable: false),
                    TrangThai = table.Column<int>(nullable: false),
                    SoLuotDaDung = table.Column<int>(nullable: false),
                    NgayTao = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatBot", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatBot_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChiuKho",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiuKho", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DamMe",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DamMe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DanhGiaHocPhan",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhanCongTroGiangId = table.Column<int>(nullable: false),
                    KhoaMonHocId = table.Column<int>(nullable: false),
                    DanhGia = table.Column<string>(maxLength: 200, nullable: true),
                    Diem = table.Column<int>(nullable: false),
                    ThoiGianDanhGia = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGiaHocPhan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocPhan_KhoaMonHoc_KhoaMonHocId",
                        column: x => x.KhoaMonHocId,
                        principalTable: "KhoaMonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocPhan_PhanCongTroGiang_PhanCongTroGiangId",
                        column: x => x.PhanCongTroGiangId,
                        principalTable: "PhanCongTroGiang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GioGiac",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GioGiac", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HocVienCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DangKiHocId = table.Column<int>(nullable: false),
                    NgayTotNghiep = table.Column<DateTime>(nullable: false),
                    CongTyLamViec = table.Column<string>(maxLength: 200, nullable: true),
                    DaPhongVan = table.Column<bool>(nullable: false),
                    DaLamCV = table.Column<bool>(nullable: false),
                    DaThucTap = table.Column<bool>(nullable: false),
                    DaXinDuocViec = table.Column<bool>(nullable: false),
                    DangKyHocId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocVienCongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HocVienCongViec_DangKyHoc_DangKyHocId",
                        column: x => x.DangKyHocId,
                        principalTable: "DangKyHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HopTac",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HopTac", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KhaNangTuongTac",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhaNangTuongTac", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiCanhCao",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiCanhCao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaNguon",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaNguon", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MauCanhBao",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatorId = table.Column<int>(nullable: false),
                    UpdaterId = table.Column<int>(nullable: false),
                    CreateTime = table.Column<DateTime>(nullable: false),
                    UpdateTime = table.Column<DateTime>(nullable: false),
                    TenMau = table.Column<string>(nullable: true),
                    GhiChu = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MauCanhBao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NhanVienTrungTam",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(nullable: false),
                    TrungTamId = table.Column<int>(nullable: false),
                    ThoiGianTao = table.Column<DateTime>(nullable: false),
                    TrangThai = table.Column<int>(nullable: false),
                    HocVienId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVienTrungTam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhanVienTrungTam_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVienTrungTam_TrungTam_TrungTamId",
                        column: x => x.TrungTamId,
                        principalTable: "TrungTam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuPham",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuPham", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TapTrung",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TapTrung", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TocDo",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TocDo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TuDuy",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TuDuy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TuHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TuHoc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChatBotFeedBack",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChatBotId = table.Column<int>(nullable: false),
                    CauHoi = table.Column<string>(nullable: true),
                    CauTraLoi = table.Column<string>(nullable: true),
                    DiemDanhGia = table.Column<int>(nullable: false),
                    NgayDanhGia = table.Column<DateTime>(nullable: false),
                    MoTa = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatBotFeedBack", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatBotFeedBack_ChatBot_ChatBotId",
                        column: x => x.ChatBotId,
                        principalTable: "ChatBot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CanhCao",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhanCongTroGiangId = table.Column<int>(nullable: false),
                    LoaiCanhCaoId = table.Column<int>(nullable: false),
                    ThoiGianTao = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanhCao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CanhCao_LoaiCanhCao_LoaiCanhCaoId",
                        column: x => x.LoaiCanhCaoId,
                        principalTable: "LoaiCanhCao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CanhCao_PhanCongTroGiang_PhanCongTroGiangId",
                        column: x => x.PhanCongTroGiangId,
                        principalTable: "PhanCongTroGiang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DanhGiaHocVien",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TapTrungId = table.Column<int>(nullable: false),
                    ChiuKhoId = table.Column<int>(nullable: false),
                    DamMeId = table.Column<int>(nullable: false),
                    TuHocId = table.Column<int>(nullable: false),
                    GioGiacId = table.Column<int>(nullable: false),
                    TocDoId = table.Column<int>(nullable: false),
                    MaNguonId = table.Column<int>(nullable: false),
                    TuDuyId = table.Column<int>(nullable: false),
                    HopTacId = table.Column<int>(nullable: false),
                    KhaNangTuongTacId = table.Column<int>(nullable: false),
                    SuPhamId = table.Column<int>(nullable: false),
                    HocVienId = table.Column<int>(nullable: false),
                    ThoiGian = table.Column<DateTime>(nullable: false),
                    NhanXetTroGiang = table.Column<string>(maxLength: 200, nullable: true),
                    NhanXetEdu = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGiaHocVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_ChiuKho_ChiuKhoId",
                        column: x => x.ChiuKhoId,
                        principalTable: "ChiuKho",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_DamMe_DamMeId",
                        column: x => x.DamMeId,
                        principalTable: "DamMe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_GioGiac_GioGiacId",
                        column: x => x.GioGiacId,
                        principalTable: "GioGiac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_HopTac_HopTacId",
                        column: x => x.HopTacId,
                        principalTable: "HopTac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_KhaNangTuongTac_KhaNangTuongTacId",
                        column: x => x.KhaNangTuongTacId,
                        principalTable: "KhaNangTuongTac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_MaNguon_MaNguonId",
                        column: x => x.MaNguonId,
                        principalTable: "MaNguon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_SuPham_SuPhamId",
                        column: x => x.SuPhamId,
                        principalTable: "SuPham",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_TapTrung_TapTrungId",
                        column: x => x.TapTrungId,
                        principalTable: "TapTrung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_TocDo_TocDoId",
                        column: x => x.TocDoId,
                        principalTable: "TocDo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_TuDuy_TuDuyId",
                        column: x => x.TuDuyId,
                        principalTable: "TuDuy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaHocVien_TuHoc_TuHocId",
                        column: x => x.TuHocId,
                        principalTable: "TuHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DanhGiaLamBaiTap",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LamBaiTapId = table.Column<int>(nullable: false),
                    DanhGiaHocVienId = table.Column<int>(nullable: false),
                    Logic = table.Column<double>(nullable: false),
                    MoTaLogic = table.Column<string>(nullable: true),
                    TuDuy = table.Column<double>(nullable: false),
                    MoTaTuDuy = table.Column<string>(nullable: true),
                    TuongTacNguoiDung = table.Column<double>(nullable: false),
                    MoTaTuongTacNguoiDung = table.Column<string>(nullable: true),
                    XuLyLoi = table.Column<double>(nullable: false),
                    MoTaXuLyLoi = table.Column<string>(nullable: true),
                    HieuSuat = table.Column<double>(nullable: false),
                    MoTaHieuSuat = table.Column<string>(nullable: true),
                    DiemTrungBinh = table.Column<double>(nullable: false),
                    TongKet = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGiaLamBaiTap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhGiaLamBaiTap_DanhGiaHocVien_DanhGiaHocVienId",
                        column: x => x.DanhGiaHocVienId,
                        principalTable: "DanhGiaHocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaLamBaiTap_LamBaiTap_LamBaiTapId",
                        column: x => x.LamBaiTapId,
                        principalTable: "LamBaiTap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongTroGiang_KhoaHocId",
                table: "PhanCongTroGiang",
                column: "KhoaHocId");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongTroGiang_MonHocId",
                table: "PhanCongTroGiang",
                column: "MonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_CanhCao_LoaiCanhCaoId",
                table: "CanhCao",
                column: "LoaiCanhCaoId");

            migrationBuilder.CreateIndex(
                name: "IX_CanhCao_PhanCongTroGiangId",
                table: "CanhCao",
                column: "PhanCongTroGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatBot_HocVienId",
                table: "ChatBot",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatBotFeedBack_ChatBotId",
                table: "ChatBotFeedBack",
                column: "ChatBotId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocPhan_KhoaMonHocId",
                table: "DanhGiaHocPhan",
                column: "KhoaMonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocPhan_PhanCongTroGiangId",
                table: "DanhGiaHocPhan",
                column: "PhanCongTroGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_ChiuKhoId",
                table: "DanhGiaHocVien",
                column: "ChiuKhoId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_DamMeId",
                table: "DanhGiaHocVien",
                column: "DamMeId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_GioGiacId",
                table: "DanhGiaHocVien",
                column: "GioGiacId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_HocVienId",
                table: "DanhGiaHocVien",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_HopTacId",
                table: "DanhGiaHocVien",
                column: "HopTacId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_KhaNangTuongTacId",
                table: "DanhGiaHocVien",
                column: "KhaNangTuongTacId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_MaNguonId",
                table: "DanhGiaHocVien",
                column: "MaNguonId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_SuPhamId",
                table: "DanhGiaHocVien",
                column: "SuPhamId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_TapTrungId",
                table: "DanhGiaHocVien",
                column: "TapTrungId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_TocDoId",
                table: "DanhGiaHocVien",
                column: "TocDoId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_TuDuyId",
                table: "DanhGiaHocVien",
                column: "TuDuyId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaHocVien_TuHocId",
                table: "DanhGiaHocVien",
                column: "TuHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaLamBaiTap_DanhGiaHocVienId",
                table: "DanhGiaLamBaiTap",
                column: "DanhGiaHocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaLamBaiTap_LamBaiTapId",
                table: "DanhGiaLamBaiTap",
                column: "LamBaiTapId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVienCongViec_DangKyHocId",
                table: "HocVienCongViec",
                column: "DangKyHocId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVienTrungTam_HocVienId",
                table: "NhanVienTrungTam",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVienTrungTam_TrungTamId",
                table: "NhanVienTrungTam",
                column: "TrungTamId");

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongTroGiang_KhoaHoc_KhoaHocId",
                table: "PhanCongTroGiang",
                column: "KhoaHocId",
                principalTable: "KhoaHoc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongTroGiang_MonHoc_MonHocId",
                table: "PhanCongTroGiang",
                column: "MonHocId",
                principalTable: "MonHoc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongTroGiang_KhoaHoc_KhoaHocId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongTroGiang_MonHoc_MonHocId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropTable(
                name: "CanhCao");

            migrationBuilder.DropTable(
                name: "ChatBotFeedBack");

            migrationBuilder.DropTable(
                name: "DanhGiaHocPhan");

            migrationBuilder.DropTable(
                name: "DanhGiaLamBaiTap");

            migrationBuilder.DropTable(
                name: "HocVienCongViec");

            migrationBuilder.DropTable(
                name: "MauCanhBao");

            migrationBuilder.DropTable(
                name: "NhanVienTrungTam");

            migrationBuilder.DropTable(
                name: "LoaiCanhCao");

            migrationBuilder.DropTable(
                name: "ChatBot");

            migrationBuilder.DropTable(
                name: "DanhGiaHocVien");

            migrationBuilder.DropTable(
                name: "ChiuKho");

            migrationBuilder.DropTable(
                name: "DamMe");

            migrationBuilder.DropTable(
                name: "GioGiac");

            migrationBuilder.DropTable(
                name: "HopTac");

            migrationBuilder.DropTable(
                name: "KhaNangTuongTac");

            migrationBuilder.DropTable(
                name: "MaNguon");

            migrationBuilder.DropTable(
                name: "SuPham");

            migrationBuilder.DropTable(
                name: "TapTrung");

            migrationBuilder.DropTable(
                name: "TocDo");

            migrationBuilder.DropTable(
                name: "TuDuy");

            migrationBuilder.DropTable(
                name: "TuHoc");

            migrationBuilder.DropIndex(
                name: "IX_PhanCongTroGiang_KhoaHocId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropIndex(
                name: "IX_PhanCongTroGiang_MonHocId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropColumn(
                name: "NoiQuyTrungTamFile",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienCa1",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienCa2",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienCa3",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "SoLuongHocVienOnline",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "SoLuongTroGiang",
                table: "TrungTam");

            migrationBuilder.DropColumn(
                name: "KhoaHocId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropColumn(
                name: "MonHocId",
                table: "PhanCongTroGiang");

            migrationBuilder.DropColumn(
                name: "PhanCongDen",
                table: "PhanCongTroGiang");

            migrationBuilder.DropColumn(
                name: "ThoiGianPhanCong",
                table: "PhanCongTroGiang");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "PhanCongTroGiang");

            migrationBuilder.DropColumn(
                name: "DaDanhGia",
                table: "LamBaiTap");

            migrationBuilder.DropColumn(
                name: "SoThangHoc",
                table: "KhoaHoc");
        }
    }
}
