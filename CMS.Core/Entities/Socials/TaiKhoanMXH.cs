using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class TaiKhoanMXH : BaseEntity
    {
        public int? HocVienId { get; set; }
        public string TenTaiKhoan { get; set; }
        public string LinkAnhDaiDien { get; set; }
        public string LinkAnhBia { get; set; }
        public string BietDanh { get; set; }
        public string TieuSuCaNhan { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual IEnumerable<BaiVietMXH> BaiVietMXH { get; set; }
        public virtual IEnumerable<BinhLuanBaiVietMXH> BinhLuanBaiVietMXH { get; set; }
        public virtual IEnumerable<CamXucBaiVietMXH> CamXucBaiVietMXH { get; set; }
        public virtual IEnumerable<CamXucBinhLuanMXH> CamXucBinhLuanMXH { get; set; }
    }
}
