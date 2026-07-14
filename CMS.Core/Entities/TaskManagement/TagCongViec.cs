using CMS.Core.SharedKernel;

namespace CMS.Core.Entities.TaskManagement
{
    public class TagCongViec : BaseEntity
    {
        public int? CongViecId { get; set; }
        public virtual CongViec CongViec { get; set; }
        public int? TagId { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
