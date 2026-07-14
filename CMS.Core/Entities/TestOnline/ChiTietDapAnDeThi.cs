using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class ChiTietDapAnDeThi : BaseEntity
    {
        public int ChiTietDeThiId { get; set; }
        public int DapAnCauHoiId { get; set; }
        public int ThuTuMoi { get; set; }
        public virtual ChiTietDeThi ChiTietDeThi { get; set; }
        public virtual DapAnCauHoi DapAnCauHoi { get; set; }
    }
}
