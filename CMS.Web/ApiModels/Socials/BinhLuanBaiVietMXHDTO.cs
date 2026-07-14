using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class BinhLuanBaiVietMXHDTO
    {
        public int Id { get; set; }
        public int? TaiKhoanMXHId { get; set; }
        public int? BaiVietMXHId { get; set; }
        public string NoiDungBinhLuan { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public int? SoLuongCamXuc { get; set; }
        public bool Deleted { get; set; }
        public TaiKhoanMXHDTO TaiKhoanMXH { get; set; }
        public BaiVietMXHDTO BaiVietMXH { get; set; }
        public IEnumerable<CamXucBinhLuanMXHDTO> CamXucBinhLuanMXH { get; set; }
        public static BinhLuanBaiVietMXHDTO FromEntity(BinhLuanBaiVietMXH item)
        {
            return new BinhLuanBaiVietMXHDTO()
            {
                Id = item.Id,
                TaiKhoanMXHId = item.TaiKhoanMXHId,
                BaiVietMXHId = item.BaiVietMXHId,
                NoiDungBinhLuan = item.NoiDungBinhLuan,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                SoLuongCamXuc = item.SoLuongCamXuc,
                Deleted = item.Deleted,
                TaiKhoanMXH = item.TaiKhoanMXH != null ? TaiKhoanMXHDTO.FromEntity(item.TaiKhoanMXH) : null,
                //BaiVietMXH = item.BaiVietMXH != null? BaiVietMXHDTO.FromEntity(item.BaiVietMXH) : null,
                CamXucBinhLuanMXH = item.CamXucBinhLuanMXH?.Select(CamXucBinhLuanMXHDTO.FromEntity),
            };
        }
        public BinhLuanBaiVietMXH ToEntity()
        {
            return new BinhLuanBaiVietMXH()
            {
                Id = this.Id,
                TaiKhoanMXHId = this.TaiKhoanMXHId,
                BaiVietMXHId = this.BaiVietMXHId,
                NoiDungBinhLuan = this.NoiDungBinhLuan,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
                SoLuongCamXuc = this.SoLuongCamXuc,
                Deleted = this.Deleted,
                //TaiKhoanMXH = this.TaiKhoanMXH?.ToEntity(),
                //BaiVietMXH = this.BaiVietMXH?.ToEntity(),
                //CamXucBinhLuanMXH = this.CamXucBinhLuanMXH?.Select(x => x.ToEntity()),
            };
        }
    }
}