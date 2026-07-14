using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class BaiVietMXHDTO
    {
        public int Id { get; set; }
        public int? TaiKhoanMXHId { get; set; }
        public bool LaBaiVietCaNhan { get; set; }
        public string NoiDung { get; set; }
        public string LinkAnhBaiViet { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public int? SoLuongCamXuc { get; set; }
        public int TotalBinhLuan { get; set; }
        public TaiKhoanMXHDTO TaiKhoanMXH { get; set; }
        public IEnumerable<BinhLuanBaiVietMXHDTO> BinhLuanBaiVietMXH { get; set; }
        public IEnumerable<CamXucBaiVietMXHDTO> CamXucBaiVietMXH { get; set; }
        public static BaiVietMXHDTO FromEntity(BaiVietMXH item)
        {
            return new BaiVietMXHDTO()
            {
                Id = item.Id,
                TaiKhoanMXHId = item.TaiKhoanMXHId,
                LaBaiVietCaNhan = item.LaBaiVietCaNhan,
                NoiDung = item.NoiDung,
                LinkAnhBaiViet = item.LinkAnhBaiViet,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                SoLuongCamXuc = item.SoLuongCamXuc,
                TaiKhoanMXH = item.TaiKhoanMXH != null ? TaiKhoanMXHDTO.FromEntity(item.TaiKhoanMXH) : null,
                //BinhLuanBaiVietMXH = item.BinhLuanBaiVietMXH?.Select(BinhLuanBaiVietMXHDTO.FromEntity),
                CamXucBaiVietMXH = item.CamXucBaiVietMXH?.Select(CamXucBaiVietMXHDTO.FromEntity),
            };
        }
        public BaiVietMXH ToEntity()
        {
            return new BaiVietMXH()
            {
                Id = this.Id,
                TaiKhoanMXHId = this.TaiKhoanMXHId,
                LaBaiVietCaNhan = this.LaBaiVietCaNhan,
                NoiDung = this.NoiDung,
                LinkAnhBaiViet = this.LinkAnhBaiViet,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
                SoLuongCamXuc = this.SoLuongCamXuc,
                TaiKhoanMXH = this.TaiKhoanMXH?.ToEntity(),
                //BinhLuanBaiVietMXH = this.BinhLuanBaiVietMXH?.Select(x => x.ToEntity()),
                //CamXucBaiVietMXH = this.CamXucBaiVietMXH?.Select(x => x.ToEntity()),
            };
        }
    }
}