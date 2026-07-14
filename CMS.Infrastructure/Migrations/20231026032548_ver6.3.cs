using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver63 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_ChiuKho_ChiuKhoId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_DamMe_DamMeId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_GioGiac_GioGiacId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_HopTac_HopTacId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_KhaNangTuongTac_KhaNangTuongTacId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_MaNguon_MaNguonId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_SuPham_SuPhamId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TapTrung_TapTrungId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TocDo_TocDoId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TuDuy_TuDuyId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TuHoc_TuHocId",
                table: "DanhGiaHocVien");

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "TuHoc",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "TuDuy",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "TocDo",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "TapTrung",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "SuPham",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "MaNguon",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "KhaNangTuongTac",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "HopTac",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "GioGiac",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TuHocId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "TuDuyId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "TocDoId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "TapTrungId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "SuPhamId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MaNguonId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "KhaNangTuongTacId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "HopTacId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "GioGiacId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DamMeId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ChiuKhoId",
                table: "DanhGiaHocVien",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "DamMe",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDiem",
                table: "ChiuKho",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_ChiuKho_ChiuKhoId",
                table: "DanhGiaHocVien",
                column: "ChiuKhoId",
                principalTable: "ChiuKho",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_DamMe_DamMeId",
                table: "DanhGiaHocVien",
                column: "DamMeId",
                principalTable: "DamMe",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_GioGiac_GioGiacId",
                table: "DanhGiaHocVien",
                column: "GioGiacId",
                principalTable: "GioGiac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_HopTac_HopTacId",
                table: "DanhGiaHocVien",
                column: "HopTacId",
                principalTable: "HopTac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_KhaNangTuongTac_KhaNangTuongTacId",
                table: "DanhGiaHocVien",
                column: "KhaNangTuongTacId",
                principalTable: "KhaNangTuongTac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_MaNguon_MaNguonId",
                table: "DanhGiaHocVien",
                column: "MaNguonId",
                principalTable: "MaNguon",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_SuPham_SuPhamId",
                table: "DanhGiaHocVien",
                column: "SuPhamId",
                principalTable: "SuPham",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TapTrung_TapTrungId",
                table: "DanhGiaHocVien",
                column: "TapTrungId",
                principalTable: "TapTrung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TocDo_TocDoId",
                table: "DanhGiaHocVien",
                column: "TocDoId",
                principalTable: "TocDo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TuDuy_TuDuyId",
                table: "DanhGiaHocVien",
                column: "TuDuyId",
                principalTable: "TuDuy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TuHoc_TuHocId",
                table: "DanhGiaHocVien",
                column: "TuHocId",
                principalTable: "TuHoc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_ChiuKho_ChiuKhoId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_DamMe_DamMeId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_GioGiac_GioGiacId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_HopTac_HopTacId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_KhaNangTuongTac_KhaNangTuongTacId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_MaNguon_MaNguonId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_SuPham_SuPhamId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TapTrung_TapTrungId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TocDo_TocDoId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TuDuy_TuDuyId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaHocVien_TuHoc_TuHocId",
                table: "DanhGiaHocVien");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "TuHoc");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "TuDuy");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "TocDo");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "TapTrung");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "SuPham");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "MaNguon");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "KhaNangTuongTac");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "HopTac");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "GioGiac");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "DamMe");

            migrationBuilder.DropColumn(
                name: "SoDiem",
                table: "ChiuKho");

            migrationBuilder.AlterColumn<int>(
                name: "TuHocId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TuDuyId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TocDoId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TapTrungId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SuPhamId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MaNguonId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "KhaNangTuongTacId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HopTacId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "GioGiacId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DamMeId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ChiuKhoId",
                table: "DanhGiaHocVien",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_ChiuKho_ChiuKhoId",
                table: "DanhGiaHocVien",
                column: "ChiuKhoId",
                principalTable: "ChiuKho",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_DamMe_DamMeId",
                table: "DanhGiaHocVien",
                column: "DamMeId",
                principalTable: "DamMe",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_GioGiac_GioGiacId",
                table: "DanhGiaHocVien",
                column: "GioGiacId",
                principalTable: "GioGiac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_HopTac_HopTacId",
                table: "DanhGiaHocVien",
                column: "HopTacId",
                principalTable: "HopTac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_KhaNangTuongTac_KhaNangTuongTacId",
                table: "DanhGiaHocVien",
                column: "KhaNangTuongTacId",
                principalTable: "KhaNangTuongTac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_MaNguon_MaNguonId",
                table: "DanhGiaHocVien",
                column: "MaNguonId",
                principalTable: "MaNguon",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_SuPham_SuPhamId",
                table: "DanhGiaHocVien",
                column: "SuPhamId",
                principalTable: "SuPham",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TapTrung_TapTrungId",
                table: "DanhGiaHocVien",
                column: "TapTrungId",
                principalTable: "TapTrung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TocDo_TocDoId",
                table: "DanhGiaHocVien",
                column: "TocDoId",
                principalTable: "TocDo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TuDuy_TuDuyId",
                table: "DanhGiaHocVien",
                column: "TuDuyId",
                principalTable: "TuDuy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaHocVien_TuHoc_TuHocId",
                table: "DanhGiaHocVien",
                column: "TuHocId",
                principalTable: "TuHoc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
