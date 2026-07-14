using CMS.Core.Entities;
using System;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class DangKyHocDTO
    {
        public int Id { get; set; }
        public int HocVienId { get; set; }
        public int TrungTamId { get; set; }
        public int KhoaHocId { get; set; }
        public DateTime NgayDangKy { get; set; }
        public int? DangHocId { get; set; }
        public int? MonHienTaiId { get; set; }
        public bool HocXong { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public DateTime? NgayDuKienHoanThanh { get; set; }
        public string TenKhoa { get; set; }
        public string AnhDaiDien { get; set; }
        public string KyHieu { get; set; }
        public bool DongHocPhi { get; set; }
        public float? SoTienDaDong { get; set; }
        public bool IsActive { get; set; }
        public string GhiChu { get; set; }
        public int? DotTuyenSinhId { get; set; }
        public int? LopHocId { get; set; }
        public string TenLopHoc { get; set; }
        public string TenKhoaHoc { get; set; }
        public string LinkAnhMinhHoaKhoaHoc { get; set; }
        public DateTime? NgayHenDong { get; set; }
        public DateTime? NgayDongHocPhi { get; set; }
        public int? GiaGoiChuongTrinh { get; set; }
        public bool? LaChinhThuc { get; set; }
        public bool? LaOnline { get; set; }
        public int TyLeHoanThanh { get; set; }
        public int? SoMonHoc { get; set; }
        public DangHocDTO DangHoc { get; set; }
        public HocVienDTO HocVien { get; set; }
        public TrungTamDTO TrungTam { get; set; }
        public KhoaHocDTO KhoaHoc { get; set; }
        public MonHocDTO MonHienTai { get; set; }
        public static DangKyHocDTO FromEntity(DangKyHoc item)
        {
            return new DangKyHocDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                TrungTamId = item.TrungTamId,
                KhoaHocId = item.KhoaHocId,
                DangHocId = item.DangHocId,
                MonHienTaiId = item.MonHienTaiId,
                HocXong = item.HocXong,
                SoTienDaDong = item.SoTienDaDong,
                NgayDangKy = item.NgayDangKy,
                DongHocPhi = item.DongHocPhi,
                NgayHenDong = item.NgayHenDong,
                NgayHoanThanh = item.NgayHoanThanh,
                IsActive = item.IsActive,
                GhiChu = item.GhiChu,
                DotTuyenSinhId = item.DotTuyenSinhId,
                LopHocId = item.LopHocId,
                TenKhoaHoc = item.KhoaHoc?.TenKhoa,
                LinkAnhMinhHoaKhoaHoc = item.KhoaHoc?.LinkAnhMinhHoa,
                TenLopHoc = item.LopHoc?.TenLopHoc,
                // HocVien = item.HocVien != null? HocVienDTO.FromEntity(item.HocVien) : null,
                DangHoc = item.DangHoc != null ? DangHocDTO.FromEntity(item.DangHoc) : null,
                TrungTam = item.TrungTam != null ? TrungTamDTO.FromEntity(item.TrungTam) : null,
                KyHieu = item.KhoaHoc?.KyHieu,
                MonHienTai = item.MonHienTai != null ? MonHocDTO.FromEntity(item.MonHienTai) : null,
                TenKhoa = item.KhoaHoc?.TenKhoa,
                AnhDaiDien = item.KhoaHoc?.AnhDaiDien,
                SoMonHoc = item.KhoaHoc?.KhoaMonHoc?.Count(),
                NgayDongHocPhi = item.NgayDongHocPhi,
                NgayDuKienHoanThanh = item.NgayDuKienHoanThanh,
                GiaGoiChuongTrinh = item.GiaGoiChuongTrinh,
                LaChinhThuc = item.LaChinhThuc,
                LaOnline = item.LaOnline,
            };
        }
        public DangKyHoc ToEntity()
        {
            return new DangKyHoc()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                TrungTamId = this.TrungTamId,
                KhoaHocId = this.KhoaHocId,
                DangHocId = this.DangHocId,
                MonHienTaiId = this.MonHienTaiId,
                HocXong = this.HocXong,
                SoTienDaDong = this.SoTienDaDong,
                NgayDangKy = this.NgayDangKy,
                DongHocPhi = this.DongHocPhi,
                NgayHenDong = this.NgayHenDong,
                NgayHoanThanh = this.NgayHoanThanh,
                NgayDongHocPhi = this.NgayDongHocPhi,
                NgayDuKienHoanThanh = this.NgayDuKienHoanThanh,
                IsActive = this.IsActive,
                GhiChu = this.GhiChu,
                DotTuyenSinhId = this.DotTuyenSinhId,
                LopHocId = this.LopHocId,
                HocVien = this.HocVien?.ToEntity(),
                TrungTam = this.TrungTam?.ToEntity(),
                KhoaHoc = this.KhoaHoc?.ToEntity(),
                MonHienTai = this.MonHienTai?.ToEntity(),
                GiaGoiChuongTrinh = this.GiaGoiChuongTrinh,
                LaChinhThuc = this.LaChinhThuc,
                LaOnline = this.LaOnline,
            };
        }
    }
}