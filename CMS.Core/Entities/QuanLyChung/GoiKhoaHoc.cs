using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class GoiKhoaHoc : BaseEntity
    {
        public int? KhoaHocId { get; set; }
        public int? GoiChuongTrinhId { get; set; }
        public string MoTa { get; set; }
        public int GiaThanh { get; set; }
        public int ThuTu { get; set; }
        public virtual KhoaHoc KhoaHoc { get; set; }
        public virtual GoiChuongTrinh GoiChuongTrinh { get; set; }
    }
}
