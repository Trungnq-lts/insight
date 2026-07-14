using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class GiamSatDiemDanhDTO
    {
        public int Id { get; set; }
        public DateTime NgayDiemDanh { get; set; }
        public int SoLuongHocVienTroGiangCheckCaSang { get; set; }
        public int SoLuongHocVienOnlineCaSang { get; set; }
        public int SoLuongHocVienTroGiangCheckCaChieu { get; set; }
        public int SoLuongHocVienOnlineCaChieu { get; set; }
        public int SoLuongHocVienTroGiangCheckCaToi { get; set; }
        public int SoLuongHocVienOnlineCaToi { get; set; }
        public static GiamSatDiemDanhDTO FromEntity(GiamSatDiemDanh item)
        {
            return new GiamSatDiemDanhDTO()
            {
                Id = item.Id,
                NgayDiemDanh = item.NgayDiemDanh,
                SoLuongHocVienTroGiangCheckCaSang = item.SoLuongHocVienTroGiangCheckCaSang,
                SoLuongHocVienOnlineCaSang = item.SoLuongHocVienOnlineCaSang,
                SoLuongHocVienTroGiangCheckCaChieu = item.SoLuongHocVienTroGiangCheckCaChieu,
                SoLuongHocVienOnlineCaChieu = item.SoLuongHocVienOnlineCaChieu,
                SoLuongHocVienTroGiangCheckCaToi = item.SoLuongHocVienTroGiangCheckCaToi,
                SoLuongHocVienOnlineCaToi = item.SoLuongHocVienOnlineCaToi,
            };
        }
        public GiamSatDiemDanh ToEntity()
        {
            return new GiamSatDiemDanh()
            {
                Id = this.Id,
                NgayDiemDanh = this.NgayDiemDanh,
                SoLuongHocVienTroGiangCheckCaSang = this.SoLuongHocVienTroGiangCheckCaSang,
                SoLuongHocVienOnlineCaSang = this.SoLuongHocVienOnlineCaSang,
                SoLuongHocVienTroGiangCheckCaChieu = this.SoLuongHocVienTroGiangCheckCaChieu,
                SoLuongHocVienOnlineCaChieu = this.SoLuongHocVienOnlineCaChieu,
                SoLuongHocVienTroGiangCheckCaToi = this.SoLuongHocVienTroGiangCheckCaToi,
                SoLuongHocVienOnlineCaToi = this.SoLuongHocVienOnlineCaToi,
            };
        }
    }
}