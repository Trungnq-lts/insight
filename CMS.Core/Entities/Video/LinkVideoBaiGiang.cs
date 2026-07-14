using CMS.Core.Enums;
using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class LinkVideoBaiGiang : BaseEntity
    {
        public int VideoBaiGiangId { get; set; }
        public string Key { get; set; }
        public HostVideo HostId { get; set; }
        public string Server { get; set; }
    }
}
