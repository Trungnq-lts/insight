using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class XaPhuong : BaseEntity
    {
        public int QuanHuyenId { get; set; }
        [MaxLength(100)]
        public string TenXaPhuong { get; set; }
        public virtual QuanHuyen QuanHuyen { get; set; }
        public virtual IEnumerable<HocVien> HocVien { get; set; }
    }
}
