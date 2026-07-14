using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class CamXucBaiVietMXHDTO
    {
        public int Id { get; set; }
        public int? TaiKhoanMXHId { get; set; }
        public int? BaiVietMXHId { get; set; }
        public int? LoaiCamXuc { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public TaiKhoanMXHDTO TaiKhoanMXH { get; set; }
        public BaiVietMXHDTO BaiVietMXH { get; set; }
        public static CamXucBaiVietMXHDTO FromEntity(CamXucBaiVietMXH item)
        {
            return new CamXucBaiVietMXHDTO()
            {
                Id = item.Id,
                TaiKhoanMXHId = item.TaiKhoanMXHId,
                BaiVietMXHId = item.BaiVietMXHId,
                LoaiCamXuc = item.LoaiCamXuc,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                TaiKhoanMXH = item.TaiKhoanMXH != null ? TaiKhoanMXHDTO.FromEntity(item.TaiKhoanMXH) : null,
                //BaiVietMXH = item.BaiVietMXH != null? BaiVietMXHDTO.FromEntity(item.BaiVietMXH) : null,
            };
        }
        public CamXucBaiVietMXH ToEntity()
        {
            return new CamXucBaiVietMXH()
            {
                Id = this.Id,
                TaiKhoanMXHId = this.TaiKhoanMXHId,
                BaiVietMXHId = this.BaiVietMXHId,
                LoaiCamXuc = this.LoaiCamXuc,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
                TaiKhoanMXH = this.TaiKhoanMXH?.ToEntity(),
                //BaiVietMXH = this.BaiVietMXH?.ToEntity(),
            };
        }
    }
}