using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class LoaiHocLieu : BaseEntity
    {
        public string TenLoai { get; set; }
        public string MoTa { get; set; }
        public virtual IEnumerable<HocLieuChiTietMon> HocLieuChiTietMon { get; set; }
    }
}
