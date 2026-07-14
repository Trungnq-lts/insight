using CMS.Core.Entities;
using CMS.Core.Enums;
using System;
namespace CMS.Web.ApiModels
{
    public class DiemDanhHocVienDTO
    {
        public int Id { get; set; }
        public int LichHocId { get; set; }
        public int? MonHocId { get; set; }
        public string TenMon { get; set; }
        public int TrangThaiDiemDanh { get; set; }
        public DateTime? ThoiGianDiemDanh { get; set; }
        public CaHoc CaHoc { get; set; }
        public string LyDoNghi { get; set; }
        public string GhiChu { get; set; }
        public int NguoiTaoId { get; set; }
        public int? NguoiCapNhatId { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public bool IsOnline { get; set; }
        public string LinkAnhChungNhan { get; set; }
        public int? HocVienId { get; set; }
        public string TenHocVien { get; set; }
        public string LinkAnhDaiDienHocVien { get; set; }
        public LichHocDTO LichHoc { get; set; }
        public HocVienDTO NguoiTao { get; set; }
        public HocVienDTO NguoiCapNhat { get; set; }
        //public MonHocDTO MonHoc { get; set; }
        public static DiemDanhHocVienDTO FromEntity(DiemDanhHocVien item)
        {
            return new DiemDanhHocVienDTO()
            {
                Id = item.Id,
                LichHocId = item.LichHocId,
                MonHocId = item.MonHocId,
                TrangThaiDiemDanh = item.TrangThaiDiemDanh,
                ThoiGianDiemDanh = item.ThoiGianDiemDanh,
                CaHoc = item.CaHoc,
                LyDoNghi = item.LyDoNghi,
                GhiChu = item.GhiChu,
                NguoiTaoId = item.NguoiTaoId,
                NguoiCapNhatId = item.NguoiCapNhatId,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                IsOnline = item.IsOnline,
                LinkAnhChungNhan = item.LinkAnhChungNhan,
                NguoiTao = item.NguoiTao != null ? HocVienDTO.FromEntity(item.NguoiTao) : null,
                NguoiCapNhat = item.NguoiCapNhat != null ? HocVienDTO.FromEntity(item.NguoiCapNhat) : null,
                HocVienId = item.LichHoc?.HocVienId,
                TenHocVien = item.LichHoc != null && item.LichHoc.HocVien != null ? item.LichHoc.HocVien.HoTen : null,
                LinkAnhDaiDienHocVien = item.LichHoc != null && item.LichHoc.HocVien != null ? item.LichHoc.HocVien.LinkAnhCaNhan : null
            };
        }
        public DiemDanhHocVien ToEntity()
        {
            return new DiemDanhHocVien()
            {
                Id = this.Id,
                MonHocId = this.MonHocId,
                TrangThaiDiemDanh = this.TrangThaiDiemDanh,
                ThoiGianDiemDanh = this.ThoiGianDiemDanh,
                CaHoc = this.CaHoc,
                LyDoNghi = this.LyDoNghi,
                GhiChu = this.GhiChu,
                IsOnline = this.IsOnline,
                LinkAnhChungNhan = this.LinkAnhChungNhan,
            };
        }
    }
}