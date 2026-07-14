using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver39 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaiTap_KhaoSat_KhaoSatId",
                table: "BaiTap");

            migrationBuilder.DropForeignKey(
                name: "FK_CauHoi_LoaiCauHoi_LoaiCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropTable(
                name: "CauHoiKhaoSat");

            migrationBuilder.DropTable(
                name: "LoaiCauHoi");

            migrationBuilder.DropTable(
                name: "TaiKhoanDapAnKhaoSat");

            migrationBuilder.DropTable(
                name: "TaiKhoanKhaoSat");

            migrationBuilder.DropTable(
                name: "KhaoSat");

            migrationBuilder.DropTable(
                name: "LoaiKhaoSat");

            migrationBuilder.DropIndex(
                name: "IX_CauHoi_LoaiCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropIndex(
                name: "IX_BaiTap_KhaoSatId",
                table: "BaiTap");

            migrationBuilder.DropColumn(
                name: "LoaiCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropColumn(
                name: "KhaoSatId",
                table: "BaiTap");

            migrationBuilder.AddColumn<int>(
                name: "KhoCauHoiId",
                table: "CauHoi",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MucDoId",
                table: "CauHoi",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeThiId",
                table: "BaiTap",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DuAn",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDuAn = table.Column<string>(maxLength: 500, nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: true),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: true),
                    ThoiGianHetHan = table.Column<DateTime>(nullable: true),
                    MoTa = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuAn", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KhoCauHoi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoCauHoi = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoCauHoi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LinhVucThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLinhVucThi = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhVucThi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiCongViecTask",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiCongViec = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiCongViecTask", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MucDo",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenMucDo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MucDo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quyen",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenQuyen = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quyen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrangThaiTask",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTrangThai = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrangThaiTask", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDeThi = table.Column<string>(nullable: true),
                    LinhVucThiId = table.Column<int>(nullable: true),
                    MoTa = table.Column<string>(nullable: true),
                    ThoiGianHieuLuc = table.Column<DateTime>(nullable: true),
                    NgayTao = table.Column<DateTime>(nullable: true),
                    HienThiSoThuTu = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    IsShowPublic = table.Column<bool>(nullable: false),
                    SoCau = table.Column<int>(nullable: true),
                    ThoiGianLamBai = table.Column<int>(nullable: true),
                    LaVoHanHieuLuc = table.Column<bool>(nullable: false),
                    PhuongThucTao = table.Column<int>(nullable: true),
                    BaoNgayKetQua = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeThi_LinhVucThi_LinhVucThiId",
                        column: x => x.LinhVucThiId,
                        principalTable: "LinhVucThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuyenDuAn",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuAnId = table.Column<int>(nullable: false),
                    QuyenId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuyenDuAn", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuyenDuAn_DuAn_DuAnId",
                        column: x => x.DuAnId,
                        principalTable: "DuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuyenDuAn_Quyen_QuyenId",
                        column: x => x.QuyenId,
                        principalTable: "Quyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrangThaiDuAn",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuAnId = table.Column<int>(nullable: true),
                    TrangThaiId = table.Column<int>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrangThaiDuAn", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrangThaiDuAn_DuAn_DuAnId",
                        column: x => x.DuAnId,
                        principalTable: "DuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrangThaiDuAn_TrangThaiTask_TrangThaiId",
                        column: x => x.TrangThaiId,
                        principalTable: "TrangThaiTask",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaiThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeThiId = table.Column<int>(nullable: false),
                    TaiKhoan = table.Column<string>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: false),
                    ThoiGianHoanThanh = table.Column<DateTime>(nullable: true),
                    NgayCham = table.Column<DateTime>(type: "date", nullable: true),
                    TongDiemCham = table.Column<double>(nullable: true),
                    TongDiemToiDa = table.Column<double>(nullable: true),
                    DaNopBai = table.Column<bool>(nullable: false),
                    DaChamDiem = table.Column<bool>(nullable: false),
                    DaBaoKetQua = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaiThi_DeThi_DeThiId",
                        column: x => x.DeThiId,
                        principalTable: "DeThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaiThi_HocVien_TaiKhoan",
                        column: x => x.TaiKhoan,
                        principalTable: "HocVien",
                        principalColumn: "Account",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CauHinhDoKho",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeThiId = table.Column<int>(nullable: false),
                    MucDoId = table.Column<int>(nullable: true),
                    SoLuongCauHoi = table.Column<int>(nullable: true),
                    Diem = table.Column<double>(nullable: false),
                    DaoDapAn = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHinhDoKho", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CauHinhDoKho_DeThi_DeThiId",
                        column: x => x.DeThiId,
                        principalTable: "DeThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CauHinhDoKho_MucDo_MucDoId",
                        column: x => x.MucDoId,
                        principalTable: "MucDo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDeThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeThiId = table.Column<int>(nullable: false),
                    CauHoiId = table.Column<int>(nullable: false),
                    BatBuocTraLoi = table.Column<bool>(nullable: false),
                    ThuTu = table.Column<int>(nullable: false),
                    HienThiSoThuTu = table.Column<bool>(nullable: true),
                    PhuThuocVaoCauHoiId = table.Column<int>(nullable: true),
                    GiaTriPhuThuoc = table.Column<string>(nullable: true),
                    DiemToiDa = table.Column<double>(nullable: false),
                    DaoDapAn = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDeThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietDeThi_CauHoi_CauHoiId",
                        column: x => x.CauHoiId,
                        principalTable: "CauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietDeThi_DeThi_DeThiId",
                        column: x => x.DeThiId,
                        principalTable: "DeThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HienThiDeThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhoaHocId = table.Column<int>(nullable: true),
                    DeThiId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HienThiDeThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HienThiDeThi_DeThi_DeThiId",
                        column: x => x.DeThiId,
                        principalTable: "DeThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HienThiDeThi_KhoaHoc_KhoaHocId",
                        column: x => x.KhoaHocId,
                        principalTable: "KhoaHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NguonDeThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeThiId = table.Column<int>(nullable: false),
                    KhoCauHoiId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguonDeThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NguonDeThi_DeThi_DeThiId",
                        column: x => x.DeThiId,
                        principalTable: "DeThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NguonDeThi_KhoCauHoi_KhoCauHoiId",
                        column: x => x.KhoCauHoiId,
                        principalTable: "KhoCauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThanhVienDuAn",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: true),
                    QuyenDuAnId = table.Column<int>(nullable: true),
                    NgayThamGia = table.Column<DateTime>(nullable: true),
                    GhiChu = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhVienDuAn", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThanhVienDuAn_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThanhVienDuAn_QuyenDuAn_QuyenDuAnId",
                        column: x => x.QuyenDuAnId,
                        principalTable: "QuyenDuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietBaiThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaiThiId = table.Column<int>(nullable: false),
                    CauHoiId = table.Column<int>(nullable: false),
                    CauTraLoi = table.Column<string>(nullable: true),
                    DiemCham = table.Column<double>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietBaiThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietBaiThi_BaiThi_BaiThiId",
                        column: x => x.BaiThiId,
                        principalTable: "BaiThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietBaiThi_CauHoi_CauHoiId",
                        column: x => x.CauHoiId,
                        principalTable: "CauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDapAnDeThi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChiTietDeThiId = table.Column<int>(nullable: false),
                    DapAnCauHoiId = table.Column<int>(nullable: false),
                    ThuTuMoi = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDapAnDeThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietDapAnDeThi_ChiTietDeThi_ChiTietDeThiId",
                        column: x => x.ChiTietDeThiId,
                        principalTable: "ChiTietDeThi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietDapAnDeThi_DapAnCauHoi_DapAnCauHoiId",
                        column: x => x.DapAnCauHoiId,
                        principalTable: "DapAnCauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CongViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCongViec = table.Column<string>(maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(nullable: false),
                    NgayHetHan = table.Column<DateTime>(nullable: false),
                    TyLeHoanThanh = table.Column<double>(nullable: false),
                    MoTaCongViec = table.Column<string>(nullable: true),
                    DoUuTien = table.Column<string>(maxLength: 50, nullable: true),
                    NgayHoanThanh = table.Column<DateTime>(nullable: true),
                    NgayCapNhat = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    DuAnId = table.Column<int>(nullable: true),
                    TrangThaiId = table.Column<int>(nullable: true),
                    LoaiCongViecId = table.Column<int>(nullable: true),
                    ThanhVienDuAnId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CongViec_DuAn_DuAnId",
                        column: x => x.DuAnId,
                        principalTable: "DuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongViec_LoaiCongViecTask_LoaiCongViecId",
                        column: x => x.LoaiCongViecId,
                        principalTable: "LoaiCongViecTask",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongViec_ThanhVienDuAn_ThanhVienDuAnId",
                        column: x => x.ThanhVienDuAnId,
                        principalTable: "ThanhVienDuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongViec_TrangThaiTask_TrangThaiId",
                        column: x => x.TrangThaiId,
                        principalTable: "TrangThaiTask",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CongViecId = table.Column<int>(nullable: true),
                    TrangThaiId = table.Column<int>(nullable: true),
                    TenChiTietCongViec = table.Column<string>(maxLength: 100, nullable: true),
                    NgayHetHan = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietCongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietCongViec_CongViec_CongViecId",
                        column: x => x.CongViecId,
                        principalTable: "CongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietCongViec_TrangThaiTask_TrangThaiId",
                        column: x => x.TrangThaiId,
                        principalTable: "TrangThaiTask",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhanViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CongViecId = table.Column<int>(nullable: true),
                    ThanhVienDuAnId = table.Column<int>(nullable: true),
                    NgayPhanViec = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhanViec_CongViec_CongViecId",
                        column: x => x.CongViecId,
                        principalTable: "CongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanViec_ThanhVienDuAn_ThanhVienDuAnId",
                        column: x => x.ThanhVienDuAnId,
                        principalTable: "ThanhVienDuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaoCao",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChiTietCongViecId = table.Column<int>(nullable: true),
                    ThanhVienDuAnId = table.Column<int>(nullable: true),
                    NoiDung = table.Column<string>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaoCao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaoCao_ChiTietCongViec_ChiTietCongViecId",
                        column: x => x.ChiTietCongViecId,
                        principalTable: "ChiTietCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BaoCao_ThanhVienDuAn_ThanhVienDuAnId",
                        column: x => x.ThanhVienDuAnId,
                        principalTable: "ThanhVienDuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuChiTietCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrangThaiId = table.Column<int>(nullable: true),
                    ChiTietCongViecId = table.Column<int>(nullable: true),
                    ThanhVienDuAnId = table.Column<int>(nullable: true),
                    NgayCapNhat = table.Column<DateTime>(nullable: true),
                    ThuTu = table.Column<int>(nullable: true),
                    GhiChu = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuChiTietCongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuChiTietCongViec_ChiTietCongViec_ChiTietCongViecId",
                        column: x => x.ChiTietCongViecId,
                        principalTable: "ChiTietCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuChiTietCongViec_ThanhVienDuAn_ThanhVienDuAnId",
                        column: x => x.ThanhVienDuAnId,
                        principalTable: "ThanhVienDuAn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuChiTietCongViec_TrangThaiTask_TrangThaiId",
                        column: x => x.TrangThaiId,
                        principalTable: "TrangThaiTask",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CauHoi_KhoCauHoiId",
                table: "CauHoi",
                column: "KhoCauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoi_MucDoId",
                table: "CauHoi",
                column: "MucDoId");

            migrationBuilder.CreateIndex(
                name: "IX_BaiTap_DeThiId",
                table: "BaiTap",
                column: "DeThiId");

            migrationBuilder.CreateIndex(
                name: "IX_BaiThi_DeThiId",
                table: "BaiThi",
                column: "DeThiId");

            migrationBuilder.CreateIndex(
                name: "IX_BaiThi_TaiKhoan",
                table: "BaiThi",
                column: "TaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_BaoCao_ChiTietCongViecId",
                table: "BaoCao",
                column: "ChiTietCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_BaoCao_ThanhVienDuAnId",
                table: "BaoCao",
                column: "ThanhVienDuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHinhDoKho_DeThiId",
                table: "CauHinhDoKho",
                column: "DeThiId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHinhDoKho_MucDoId",
                table: "CauHinhDoKho",
                column: "MucDoId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietBaiThi_BaiThiId",
                table: "ChiTietBaiThi",
                column: "BaiThiId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietBaiThi_CauHoiId",
                table: "ChiTietBaiThi",
                column: "CauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietCongViec_CongViecId",
                table: "ChiTietCongViec",
                column: "CongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietCongViec_TrangThaiId",
                table: "ChiTietCongViec",
                column: "TrangThaiId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDapAnDeThi_ChiTietDeThiId",
                table: "ChiTietDapAnDeThi",
                column: "ChiTietDeThiId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDapAnDeThi_DapAnCauHoiId",
                table: "ChiTietDapAnDeThi",
                column: "DapAnCauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDeThi_CauHoiId",
                table: "ChiTietDeThi",
                column: "CauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDeThi_DeThiId",
                table: "ChiTietDeThi",
                column: "DeThiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongViec_DuAnId",
                table: "CongViec",
                column: "DuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_CongViec_LoaiCongViecId",
                table: "CongViec",
                column: "LoaiCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_CongViec_ThanhVienDuAnId",
                table: "CongViec",
                column: "ThanhVienDuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_CongViec_TrangThaiId",
                table: "CongViec",
                column: "TrangThaiId");

            migrationBuilder.CreateIndex(
                name: "IX_DeThi_LinhVucThiId",
                table: "DeThi",
                column: "LinhVucThiId");

            migrationBuilder.CreateIndex(
                name: "IX_HienThiDeThi_DeThiId",
                table: "HienThiDeThi",
                column: "DeThiId");

            migrationBuilder.CreateIndex(
                name: "IX_HienThiDeThi_KhoaHocId",
                table: "HienThiDeThi",
                column: "KhoaHocId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuChiTietCongViec_ChiTietCongViecId",
                table: "LichSuChiTietCongViec",
                column: "ChiTietCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuChiTietCongViec_ThanhVienDuAnId",
                table: "LichSuChiTietCongViec",
                column: "ThanhVienDuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuChiTietCongViec_TrangThaiId",
                table: "LichSuChiTietCongViec",
                column: "TrangThaiId");

            migrationBuilder.CreateIndex(
                name: "IX_NguonDeThi_DeThiId",
                table: "NguonDeThi",
                column: "DeThiId");

            migrationBuilder.CreateIndex(
                name: "IX_NguonDeThi_KhoCauHoiId",
                table: "NguonDeThi",
                column: "KhoCauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_PhanViec_CongViecId",
                table: "PhanViec",
                column: "CongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_PhanViec_ThanhVienDuAnId",
                table: "PhanViec",
                column: "ThanhVienDuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyenDuAn_DuAnId",
                table: "QuyenDuAn",
                column: "DuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyenDuAn_QuyenId",
                table: "QuyenDuAn",
                column: "QuyenId");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhVienDuAn_HocVienId",
                table: "ThanhVienDuAn",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhVienDuAn_QuyenDuAnId",
                table: "ThanhVienDuAn",
                column: "QuyenDuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_TrangThaiDuAn_DuAnId",
                table: "TrangThaiDuAn",
                column: "DuAnId");

            migrationBuilder.CreateIndex(
                name: "IX_TrangThaiDuAn_TrangThaiId",
                table: "TrangThaiDuAn",
                column: "TrangThaiId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaiTap_DeThi_DeThiId",
                table: "BaiTap",
                column: "DeThiId",
                principalTable: "DeThi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CauHoi_KhoCauHoi_KhoCauHoiId",
                table: "CauHoi",
                column: "KhoCauHoiId",
                principalTable: "KhoCauHoi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CauHoi_MucDo_MucDoId",
                table: "CauHoi",
                column: "MucDoId",
                principalTable: "MucDo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaiTap_DeThi_DeThiId",
                table: "BaiTap");

            migrationBuilder.DropForeignKey(
                name: "FK_CauHoi_KhoCauHoi_KhoCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropForeignKey(
                name: "FK_CauHoi_MucDo_MucDoId",
                table: "CauHoi");

            migrationBuilder.DropTable(
                name: "BaoCao");

            migrationBuilder.DropTable(
                name: "CauHinhDoKho");

            migrationBuilder.DropTable(
                name: "ChiTietBaiThi");

            migrationBuilder.DropTable(
                name: "ChiTietDapAnDeThi");

            migrationBuilder.DropTable(
                name: "HienThiDeThi");

            migrationBuilder.DropTable(
                name: "LichSuChiTietCongViec");

            migrationBuilder.DropTable(
                name: "NguonDeThi");

            migrationBuilder.DropTable(
                name: "PhanViec");

            migrationBuilder.DropTable(
                name: "TrangThaiDuAn");

            migrationBuilder.DropTable(
                name: "MucDo");

            migrationBuilder.DropTable(
                name: "BaiThi");

            migrationBuilder.DropTable(
                name: "ChiTietDeThi");

            migrationBuilder.DropTable(
                name: "ChiTietCongViec");

            migrationBuilder.DropTable(
                name: "KhoCauHoi");

            migrationBuilder.DropTable(
                name: "DeThi");

            migrationBuilder.DropTable(
                name: "CongViec");

            migrationBuilder.DropTable(
                name: "LinhVucThi");

            migrationBuilder.DropTable(
                name: "LoaiCongViecTask");

            migrationBuilder.DropTable(
                name: "ThanhVienDuAn");

            migrationBuilder.DropTable(
                name: "TrangThaiTask");

            migrationBuilder.DropTable(
                name: "QuyenDuAn");

            migrationBuilder.DropTable(
                name: "DuAn");

            migrationBuilder.DropTable(
                name: "Quyen");

            migrationBuilder.DropIndex(
                name: "IX_CauHoi_KhoCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropIndex(
                name: "IX_CauHoi_MucDoId",
                table: "CauHoi");

            migrationBuilder.DropIndex(
                name: "IX_BaiTap_DeThiId",
                table: "BaiTap");

            migrationBuilder.DropColumn(
                name: "KhoCauHoiId",
                table: "CauHoi");

            migrationBuilder.DropColumn(
                name: "MucDoId",
                table: "CauHoi");

            migrationBuilder.DropColumn(
                name: "DeThiId",
                table: "BaiTap");

            migrationBuilder.AddColumn<int>(
                name: "LoaiCauHoiId",
                table: "CauHoi",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KhaoSatId",
                table: "BaiTap",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LoaiCauHoi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiCauHoi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiCauHoi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiKhaoSat = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiKhaoSat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HienThiSoThuTu = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LoaiKhaoSatId = table.Column<int>(type: "int", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenKhaoSat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhaoSat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KhaoSat_LoaiKhaoSat_LoaiKhaoSatId",
                        column: x => x.LoaiKhaoSatId,
                        principalTable: "LoaiKhaoSat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CauHoiKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatBuocTraLoi = table.Column<bool>(type: "bit", nullable: false),
                    CauHoiId = table.Column<int>(type: "int", nullable: false),
                    GiaTriPhuThuoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HienThiSoThuTu = table.Column<bool>(type: "bit", nullable: true),
                    KhaoSatId = table.Column<int>(type: "int", nullable: false),
                    PhuThuocVaoCauHoiId = table.Column<int>(type: "int", nullable: true),
                    ThuTu = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHoiKhaoSat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CauHoiKhaoSat_CauHoi_CauHoiId",
                        column: x => x.CauHoiId,
                        principalTable: "CauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CauHoiKhaoSat_KhaoSat_KhaoSatId",
                        column: x => x.KhaoSatId,
                        principalTable: "KhaoSat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoanKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhaoSatId = table.Column<int>(type: "int", nullable: false),
                    TaiKhoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoanKhaoSat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaiKhoanKhaoSat_KhaoSat_KhaoSatId",
                        column: x => x.KhaoSatId,
                        principalTable: "KhaoSat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoanDapAnKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CauHoiId = table.Column<int>(type: "int", nullable: false),
                    CauTraLoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaiKhoanKhaoSatId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoanDapAnKhaoSat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaiKhoanDapAnKhaoSat_CauHoi_CauHoiId",
                        column: x => x.CauHoiId,
                        principalTable: "CauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaiKhoanDapAnKhaoSat_TaiKhoanKhaoSat_TaiKhoanKhaoSatId",
                        column: x => x.TaiKhoanKhaoSatId,
                        principalTable: "TaiKhoanKhaoSat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CauHoi_LoaiCauHoiId",
                table: "CauHoi",
                column: "LoaiCauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_BaiTap_KhaoSatId",
                table: "BaiTap",
                column: "KhaoSatId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiKhaoSat_CauHoiId",
                table: "CauHoiKhaoSat",
                column: "CauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiKhaoSat_KhaoSatId",
                table: "CauHoiKhaoSat",
                column: "KhaoSatId");

            migrationBuilder.CreateIndex(
                name: "IX_KhaoSat_LoaiKhaoSatId",
                table: "KhaoSat",
                column: "LoaiKhaoSatId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanDapAnKhaoSat_CauHoiId",
                table: "TaiKhoanDapAnKhaoSat",
                column: "CauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanDapAnKhaoSat_TaiKhoanKhaoSatId",
                table: "TaiKhoanDapAnKhaoSat",
                column: "TaiKhoanKhaoSatId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanKhaoSat_KhaoSatId",
                table: "TaiKhoanKhaoSat",
                column: "KhaoSatId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaiTap_KhaoSat_KhaoSatId",
                table: "BaiTap",
                column: "KhaoSatId",
                principalTable: "KhaoSat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CauHoi_LoaiCauHoi_LoaiCauHoiId",
                table: "CauHoi",
                column: "LoaiCauHoiId",
                principalTable: "LoaiCauHoi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
