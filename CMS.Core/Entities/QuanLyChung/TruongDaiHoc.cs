using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class TruongDaiHoc : BaseEntity
    {
        [MaxLength(200)]
        public string TenTruongDaiHoc { get; set; }
        public virtual IEnumerable<HocVien> HocVien { get; set; }
    }
}
