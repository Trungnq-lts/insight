using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities
{
    public class NhanVienTrungTam : BaseEntity
    {
        public int NhanVienId { get; set; }
        public int TrungTamId { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public int TrangThai { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual TrungTam TrungTam { get; set; }
    }
}
