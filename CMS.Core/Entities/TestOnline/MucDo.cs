using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class MucDo : BaseEntity
    {
        public string TenMucDo { get; set; }
        public virtual IEnumerable<CauHoi> CauHoi { get; set; }
    }
}
