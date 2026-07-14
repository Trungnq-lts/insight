using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class ChiTietMonHoc : BaseEntity
    {
        public int MonHocId { get; set; }
        public int SoThuTuHoc { get; set; }
        [MaxLength(50)]
        public string TenChiTietMonHoc { get; set; }
        public int? TongSoBaiTap { get; set; }
        public bool? TrangThai { get; set; }
        public int? SoBaiCanDat { get; set; }
        [MaxLength(100)]
        public string HocLieu { get; set; }
        public int? VideoBaiGiangId { get; set; }
        public virtual IEnumerable<BaiTap> BaiTap { get; set; }
        public virtual MonHoc MonHoc { get; set; }
        public virtual VideoBaiGiang VideoBaiGiang { get; set; }
        public virtual IEnumerable<HocLieuChiTietMon> HocLieuChiTietMon { get; set; }
    }
}
