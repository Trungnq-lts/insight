using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver42 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DaMarketing",
                table: "HocVien",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Guid",
                table: "DeThi",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DaMarketing",
                table: "HocVien");

            migrationBuilder.DropColumn(
                name: "Guid",
                table: "DeThi");
        }
    }
}
