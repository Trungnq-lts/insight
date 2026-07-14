using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class LinhVucThi : BaseEntity
    {
        public string TenLinhVucThi { get; set; }
        public virtual IEnumerable<DeThi> DeThi { get; set; }
    }
}
