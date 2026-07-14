using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class KhoCauHoi : BaseEntity
    {
        public string TenKhoCauHoi { get; set; }
        public string KyHieuKho { get; set; }
        public virtual IEnumerable<CauHoi> CauHoi { get; set; }
    }
}
