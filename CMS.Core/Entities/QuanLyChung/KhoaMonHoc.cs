using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class KhoaMonHoc : BaseEntity
    {
        public int KhoaHocId { get; set; }
        public int MonHocId { get; set; }
        public int SoThuTu { get; set; }
        public virtual KhoaHoc KhoaHoc { get; set; }
        public virtual MonHoc MonHoc { get; set; }
        public virtual IEnumerable<DanhGiaHocPhan> DanhGiaHocPhan { get; set; }
    }
}
