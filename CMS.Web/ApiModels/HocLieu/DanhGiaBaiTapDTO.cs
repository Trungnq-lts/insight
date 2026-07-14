using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class DanhGiaBaiTapDTO
    {
        public int Id { get; set; }
        public int? HocVienId { get; set; }
        public int? BaiTapId { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public double? DiemDanhGia { get; set; }
        public DateTime ThoiGianDanhGia { get; set; }
        public HocVienDTO HocVien { get; set; }
        public BaiTapDTO BaiTap { get; set; }
        public static DanhGiaBaiTapDTO FromEntity(DanhGiaBaiTap item)
        {
            return new DanhGiaBaiTapDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                BaiTapId = item.BaiTapId,
                TieuDe = item.TieuDe,
                NoiDung = item.NoiDung,
                DiemDanhGia = item.DiemDanhGia,
                ThoiGianDanhGia = item.ThoiGianDanhGia,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
            };
        }
        public DanhGiaBaiTap ToEntity()
        {
            return new DanhGiaBaiTap()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                BaiTapId = this.BaiTapId,
                TieuDe = this.TieuDe,
                NoiDung = this.NoiDung,
                DiemDanhGia = this.DiemDanhGia,
                ThoiGianDanhGia = this.ThoiGianDanhGia
            };
        }
    }
}