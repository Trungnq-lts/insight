using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class LyDoHocVienThamGia : BaseEntity
    {
        public int HocVienId { get; set; }
        public int LyDoThamGiaId { get; set; }
        public string Mota { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual LyDoThamGia LyDoThamGia { get; set; }
    }
}
