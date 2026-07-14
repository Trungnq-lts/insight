using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class DotTuyenSinh : BaseEntity, IActivatable
    {
        public string TenDotTuyenSinh { get; set; }
        [Column(TypeName = "Date")]
        public DateTime TuNgay { get; set; }
        [Column(TypeName = "Date")]
        public DateTime DenNgay { get; set; }
        public bool IsActive { get; set; }
        public virtual IEnumerable<DangKyHoc> DangKyHoc { get; set; }

    }
}
