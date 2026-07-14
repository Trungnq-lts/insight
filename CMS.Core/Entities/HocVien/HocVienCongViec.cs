using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class HocVienCongViec : BaseEntity
    {
        public int DangKiHocId { get; set; }
        public DateTime NgayTotNghiep { get; set; }
        [MaxLength(200)]
        public string CongTyLamViec { get; set; }
        public bool DaPhongVan { get; set; }
        public bool DaLamCV { get; set; }
        public bool DaThucTap { get; set; }
        public bool DaXinDuocViec { get; set; }
        public virtual DangKyHoc DangKyHoc { get; set; }
    }
}
