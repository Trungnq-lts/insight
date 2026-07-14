using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class TinhThanh : BaseEntity
    {
        [MaxLength(200)]
        public string TenTinhThanh { get; set; }
        public virtual IEnumerable<QuanHuyen> QuanHuyen { get; set; }
        public virtual IEnumerable<HocVien> HocVien { get; set; }
    }
}
