using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities
{
    public class LichSuTruyCap : BaseEntity
    {
        public int HocVienId { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string ClientIpAddress { get; set; }
        public string Browser { get; set; }
        public virtual HocVien HocVien { get; set; }
    }
}
