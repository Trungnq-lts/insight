using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class BaiVietMXH : BaseEntity
    {
        public int? TaiKhoanMXHId { get; set; }
        public bool LaBaiVietCaNhan { get; set; }
        public string NoiDung { get; set; }
        public string LinkAnhBaiViet { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public int? SoLuongCamXuc { get; set; }
        public virtual TaiKhoanMXH TaiKhoanMXH { get; set; }
        public virtual IEnumerable<BinhLuanBaiVietMXH> BinhLuanBaiVietMXH { get; set; }
        public virtual IEnumerable<CamXucBaiVietMXH> CamXucBaiVietMXH { get; set; }
    }
}
