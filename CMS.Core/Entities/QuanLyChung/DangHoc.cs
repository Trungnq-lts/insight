using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class DangHoc : BaseEntity
    {
        public int TienHocPhi { get; set; }
        public string TenDangHoc { get; set; }
        public virtual IEnumerable<DangKyHoc> DangKyHoc { get; set; }

    }
}
