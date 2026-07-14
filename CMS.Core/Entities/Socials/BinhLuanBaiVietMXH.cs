using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class BinhLuanBaiVietMXH : BaseEntity
    {
        public int? TaiKhoanMXHId { get; set; }
        public int? BaiVietMXHId { get; set; }
        public string NoiDungBinhLuan { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public int? SoLuongCamXuc { get; set; }
        public bool Deleted { get; set; }
        public virtual TaiKhoanMXH TaiKhoanMXH { get; set; }
        public virtual BaiVietMXH BaiVietMXH { get; set; }
        public virtual IEnumerable<CamXucBinhLuanMXH> CamXucBinhLuanMXH { get; set; }
    }
}
