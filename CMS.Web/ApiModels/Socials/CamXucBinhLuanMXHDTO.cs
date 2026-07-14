using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class CamXucBinhLuanMXHDTO
    {
        public int Id { get; set; }
        public int? TaiKhoanMXHId { get; set; }
        public int? BinhLuanBaiVietMXHId { get; set; }
        public int? LoaiCamXuc { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public TaiKhoanMXHDTO TaiKhoanMXH { get; set; }
        public BinhLuanBaiVietMXHDTO BinhLuanBaiVietMXH { get; set; }
        public static CamXucBinhLuanMXHDTO FromEntity(CamXucBinhLuanMXH item)
        {
            return new CamXucBinhLuanMXHDTO()
            {
                Id = item.Id,
                TaiKhoanMXHId = item.TaiKhoanMXHId,
                BinhLuanBaiVietMXHId = item.BinhLuanBaiVietMXHId,
                LoaiCamXuc = item.LoaiCamXuc,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                TaiKhoanMXH = item.TaiKhoanMXH != null ? TaiKhoanMXHDTO.FromEntity(item.TaiKhoanMXH) : null,
                //BinhLuanBaiVietMXH = item.BinhLuanBaiVietMXH != null? BinhLuanBaiVietMXHDTO.FromEntity(item.BinhLuanBaiVietMXH) : null,
            };
        }
        public CamXucBinhLuanMXH ToEntity()
        {
            return new CamXucBinhLuanMXH()
            {
                Id = this.Id,
                TaiKhoanMXHId = this.TaiKhoanMXHId,
                BinhLuanBaiVietMXHId = this.BinhLuanBaiVietMXHId,
                LoaiCamXuc = this.LoaiCamXuc,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
                TaiKhoanMXH = this.TaiKhoanMXH?.ToEntity(),
                //BinhLuanBaiVietMXH = this.BinhLuanBaiVietMXH?.ToEntity(),
            };
        }
    }
}