using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class HienThiDeThi : BaseEntity
    {
        public int? KhoaHocId { get; set; }
        public int DeThiId { get; set; }
        public virtual KhoaHoc KhoaHoc { get; set; }
        public virtual DeThi DeThi { get; set; }
    }
}
