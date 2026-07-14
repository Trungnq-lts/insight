using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class TrangThai : BaseEntity
    {
        public string TenTrangThai { get; set; }
        public virtual IEnumerable<TrangThaiHocVien> TrangThaiHocVien { get; set; }
    }
}
