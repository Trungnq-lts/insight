using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class LopHoc : BaseEntity, IActivatable
    {
        public string TenLopHoc { get; set; }
        [Column(TypeName = "Date")]
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public int TroGiangId { get; set; }
        public bool IsActive { get; set; }
        public virtual HocVien TroGiang { get; set; }
        public virtual IEnumerable<DangKyHoc> DangKyHoc { get; set; }
    }
}
