using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities.TaskManagement
{
    public class Quyen : BaseEntity
    {
        [MaxLength(100)]
        public string TenQuyen { get; set; }
        public virtual IEnumerable<QuyenDuAn> QuyenDuAn { get; set; }
    }
}
