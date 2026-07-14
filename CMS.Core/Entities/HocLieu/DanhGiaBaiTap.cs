using CMS.Core.SharedKernel;
using System;
namespace CMS.Core.Entities
{
    public class DanhGiaBaiTap : BaseEntity
    {
        public int? HocVienId { get; set; }
        public int? BaiTapId { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public double? DiemDanhGia { get; set; }
        public DateTime ThoiGianDanhGia { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual BaiTap BaiTap { get; set; }
    }
}
