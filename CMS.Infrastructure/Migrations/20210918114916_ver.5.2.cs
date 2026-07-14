using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver52 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoiCongViec_NguoiDung_NguoiDungId",
                table: "GoiCongViec");

            migrationBuilder.DropForeignKey(
                name: "FK_HocVien_NguoiDung_NguoiDungId",
                table: "HocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHoc_NhanVien_TroGiangId",
                table: "LopHoc");

            migrationBuilder.DropForeignKey(
                name: "FK_TaiKhoanMXH_NhanVien_NhanVienId",
                table: "TaiKhoanMXH");

            migrationBuilder.DropForeignKey(
                name: "FK_ThongTin_NhanVien_NhanVienId",
                table: "ThongTin");

            migrationBuilder.DropForeignKey(
                name: "FK_TuongTac_NhanVien_NhanVienId",
                table: "TuongTac");

            migrationBuilder.DropTable(
                name: "DiemDanhNhanVien");

            migrationBuilder.DropTable(
                name: "HoatDongNhanVien");

            migrationBuilder.DropTable(
                name: "TheoDoiThongTin");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "NguoiDung");

            migrationBuilder.DropIndex(
                name: "IX_TuongTac_NhanVienId",
                table: "TuongTac");

            migrationBuilder.DropIndex(
                name: "IX_ThongTin_NhanVienId",
                table: "ThongTin");

            migrationBuilder.DropIndex(
                name: "IX_TaiKhoanMXH_NhanVienId",
                table: "TaiKhoanMXH");

            migrationBuilder.DropIndex(
                name: "IX_HocVien_NguoiDungId",
                table: "HocVien");

            migrationBuilder.DropIndex(
                name: "IX_GoiCongViec_NguoiDungId",
                table: "GoiCongViec");

            migrationBuilder.DropColumn(
                name: "NhanVienId",
                table: "TuongTac");

            migrationBuilder.DropColumn(
                name: "NhanVienId",
                table: "ThongTin");

            migrationBuilder.DropColumn(
                name: "NhanVienId",
                table: "TaiKhoanMXH");

            migrationBuilder.DropColumn(
                name: "NguoiDungId",
                table: "HocVien");

            migrationBuilder.DropColumn(
                name: "NguoiDungId",
                table: "GoiCongViec");

            migrationBuilder.AddForeignKey(
                name: "FK_LopHoc_HocVien_TroGiangId",
                table: "LopHoc",
                column: "TroGiangId",
                principalTable: "HocVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LopHoc_HocVien_TroGiangId",
                table: "LopHoc");

            migrationBuilder.AddColumn<int>(
                name: "NhanVienId",
                table: "TuongTac",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NhanVienId",
                table: "ThongTin",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NhanVienId",
                table: "TaiKhoanMXH",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungId",
                table: "HocVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungId",
                table: "GoiCongViec",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "NguoiDung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoaiTaiKhoan = table.Column<int>(type: "int", nullable: true),
                    MatKhau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TaiKhoan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ThoiGianMoKhoa = table.Column<DateTime>(type: "Date", nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDung", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Account = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BietQuaFaceBook = table.Column<bool>(type: "bit", nullable: false),
                    BietQuaGioiThieu = table.Column<bool>(type: "bit", nullable: false),
                    BietQuaWeb = table.Column<bool>(type: "bit", nullable: false),
                    Cmtnd = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LamChieu = table.Column<bool>(type: "bit", nullable: false),
                    LamSang = table.Column<bool>(type: "bit", nullable: false),
                    LamToi = table.Column<bool>(type: "bit", nullable: false),
                    LinkAnhCaNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkAnhMatSau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkAnhMatTruoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkFaceBook = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LinkSkype = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LinkZalo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "Date", nullable: true),
                    NguoiDungId = table.Column<int>(type: "int", nullable: true),
                    QuanHuyenId = table.Column<int>(type: "int", nullable: true),
                    Sdt = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TenNguoiGioiThieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TinhThanhId = table.Column<int>(type: "int", nullable: true),
                    TrungTamId = table.Column<int>(type: "int", nullable: true),
                    TruongDaiHocId = table.Column<int>(type: "int", nullable: true),
                    XaPhuongId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhanVien_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_QuanHuyen_QuanHuyenId",
                        column: x => x.QuanHuyenId,
                        principalTable: "QuanHuyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_TinhThanh_TinhThanhId",
                        column: x => x.TinhThanhId,
                        principalTable: "TinhThanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_TrungTam_TrungTamId",
                        column: x => x.TrungTamId,
                        principalTable: "TrungTam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_TruongDaiHoc_TruongDaiHocId",
                        column: x => x.TruongDaiHocId,
                        principalTable: "TruongDaiHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_XaPhuong_XaPhuongId",
                        column: x => x.XaPhuongId,
                        principalTable: "XaPhuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiemDanhNhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GioDen = table.Column<DateTime>(type: "DateTime", nullable: true),
                    LaCoMat = table.Column<bool>(type: "bit", nullable: false),
                    NgayDiemDanh = table.Column<DateTime>(type: "Date", nullable: true),
                    NhanVienId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiemDanhNhanVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiemDanhNhanVien_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoatDongNhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoiCongViecId = table.Column<int>(type: "int", nullable: true),
                    NgayNhan = table.Column<DateTime>(type: "Date", nullable: true),
                    NhanVienId = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoatDongNhanVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HoatDongNhanVien_GoiCongViec_GoiCongViecId",
                        column: x => x.GoiCongViecId,
                        principalTable: "GoiCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoatDongNhanVien_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TheoDoiThongTin",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(type: "int", nullable: true),
                    NgayDangKy = table.Column<DateTime>(type: "DateTime", nullable: true),
                    NhanVienId = table.Column<int>(type: "int", nullable: true),
                    ThongTinId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TheoDoiThongTin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TheoDoiThongTin_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TheoDoiThongTin_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TheoDoiThongTin_ThongTin_ThongTinId",
                        column: x => x.ThongTinId,
                        principalTable: "ThongTin",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TuongTac_NhanVienId",
                table: "TuongTac",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_ThongTin_NhanVienId",
                table: "ThongTin",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanMXH_NhanVienId",
                table: "TaiKhoanMXH",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_NguoiDungId",
                table: "HocVien",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_GoiCongViec_NguoiDungId",
                table: "GoiCongViec",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanhNhanVien_NhanVienId",
                table: "DiemDanhNhanVien",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_HoatDongNhanVien_GoiCongViecId",
                table: "HoatDongNhanVien",
                column: "GoiCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_HoatDongNhanVien_NhanVienId",
                table: "HoatDongNhanVien",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_NguoiDungId",
                table: "NhanVien",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_QuanHuyenId",
                table: "NhanVien",
                column: "QuanHuyenId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TinhThanhId",
                table: "NhanVien",
                column: "TinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TrungTamId",
                table: "NhanVien",
                column: "TrungTamId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TruongDaiHocId",
                table: "NhanVien",
                column: "TruongDaiHocId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_XaPhuongId",
                table: "NhanVien",
                column: "XaPhuongId");

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiThongTin_HocVienId",
                table: "TheoDoiThongTin",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiThongTin_NhanVienId",
                table: "TheoDoiThongTin",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiThongTin_ThongTinId",
                table: "TheoDoiThongTin",
                column: "ThongTinId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoiCongViec_NguoiDung_NguoiDungId",
                table: "GoiCongViec",
                column: "NguoiDungId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HocVien_NguoiDung_NguoiDungId",
                table: "HocVien",
                column: "NguoiDungId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHoc_NhanVien_TroGiangId",
                table: "LopHoc",
                column: "TroGiangId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaiKhoanMXH_NhanVien_NhanVienId",
                table: "TaiKhoanMXH",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThongTin_NhanVien_NhanVienId",
                table: "ThongTin",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TuongTac_NhanVien_NhanVienId",
                table: "TuongTac",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
