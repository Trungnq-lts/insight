using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class TienDoHocDTO
    {
        public int Id { get; set; }
        public int MonHienTaiId { get; set; }
        public int DangKyHocId { get; set; }
        public int HocVienId { get; set; }
        public bool HocXong { get; set; }
        public float? TyLeThanhTich { get; set; }
        public DateTime? ThoiGianBatDau { get; set; }
        public DateTime? ThoiGianGioiHan { get; set; }
        public DateTime? ThoiGianHoanThanh { get; set; }
        public int? SoLanDaGiaHan { get; set; }
        public MonHocDTO MonHienTai { get; set; }
        public static TienDoHocDTO FromEntity(TienDoHoc item)
        {
            return new TienDoHocDTO()
            {
                Id = item.Id,
                DangKyHocId = item.DangKyHocId,
                MonHienTaiId = item.MonHienTaiId,
                HocVienId = item.HocVienId,
                HocXong = item.HocXong,
                TyLeThanhTich = item.TyLeThanhTich,
                ThoiGianBatDau = item.ThoiGianBatDau,
                ThoiGianGioiHan = item.ThoiGianGioiHan,
                ThoiGianHoanThanh = item.ThoiGianHoanThanh,
                SoLanDaGiaHan = item.SoLanDaGiaHan,
                //MonHienTai = item.MonHienTai != null ? MonHocDTO.FromEntity(item.MonHienTai) : null,
            };
        }
        public TienDoHoc ToEntity()
        {
            return new TienDoHoc()
            {
                Id = this.Id,
                DangKyHocId = this.DangKyHocId,
                MonHienTaiId = this.MonHienTaiId,
                HocVienId = this.HocVienId,
                HocXong = this.HocXong,
                TyLeThanhTich = this.TyLeThanhTich,
                ThoiGianBatDau = this.ThoiGianBatDau,
                ThoiGianGioiHan = this.ThoiGianGioiHan,
                ThoiGianHoanThanh = this.ThoiGianHoanThanh,
                SoLanDaGiaHan = this.SoLanDaGiaHan,
                //MonHienTai = this.MonHienTai?.ToEntity(),
            };
        }
    }
}