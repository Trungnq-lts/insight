using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities
{
    public class CamXucBaiVietMXH : BaseEntity
    {
        public int? TaiKhoanMXHId { get; set; }
        public int? BaiVietMXHId { get; set; }
        public int? LoaiCamXuc { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public virtual TaiKhoanMXH TaiKhoanMXH { get; set; }
        public virtual BaiVietMXH BaiVietMXH { get; set; }
    }
}
