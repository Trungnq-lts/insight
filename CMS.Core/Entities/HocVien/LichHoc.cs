using CMS.Core.Enums;
using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class LichHoc : BaseEntity, IActivatable
    {
        public int HocVienId { get; set; }
        public int Thu { get; set; }
        public CaHoc Ca { get; set; }
        public DateTime ThoiGianDangKy { get; set; }
        public DateTime ThoiGianCapNhat { get; set; }
        public bool IsActive { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual IEnumerable<DiemDanhHocVien> DiemDanhHocVien { get; set; }
    }
}
