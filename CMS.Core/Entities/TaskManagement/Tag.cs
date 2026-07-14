using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities.TaskManagement
{
    public class Tag : BaseEntity
    {
        public string TenTag { get; set; }
        public virtual IEnumerable<TagCongViec> TagCongViec { get; set; }
    }
}
