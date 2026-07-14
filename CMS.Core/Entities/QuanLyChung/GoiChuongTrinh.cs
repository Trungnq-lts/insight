using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class GoiChuongTrinh : BaseEntity
    {
        public string TenGoiChuongTrinh { get; set; }
        public virtual IEnumerable<GoiKhoaHoc> GoiKhoaHoc { get; set; }
    }
}
