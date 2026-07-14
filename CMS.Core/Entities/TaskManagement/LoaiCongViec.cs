using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities.TaskManagement
{
    public class LoaiCongViec : BaseEntity
    {
        [MaxLength(100)]
        public string TenLoaiCongViec { get; set; }
        public virtual IEnumerable<CongViec> CongViec { get; set; }
    }
}
