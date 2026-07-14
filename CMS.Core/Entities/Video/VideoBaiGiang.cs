using CMS.Core.Enums;
using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class VideoBaiGiang : BaseEntity
    {
        public string TenVideo { get; set; }
        public int ThoiLuong { get; set; }
        public HostVideo? DefaultHostId { get; set; }
        public virtual IEnumerable<LinkVideoBaiGiang> LinkVideoBaiGiang { get; set; }
    }
}
