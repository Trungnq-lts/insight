using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class HocLieuChiTietMon : BaseEntity
    {
        public int LoaiHocLieuId { get; set; }
        public int ChiTietMonHocId { get; set; }
        public string LinkFile { get; set; }
        public virtual LoaiHocLieu LoaiHocLieu { get; set; }
        public virtual ChiTietMonHoc ChiTietMonHoc { get; set; }
    }
}
