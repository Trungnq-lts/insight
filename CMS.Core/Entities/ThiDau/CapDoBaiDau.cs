using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities.ThiDau
{
    public class CapDoBaiDau : BaseEntity
    {
        public string TenDoKho { get; set; }
        public int TileNhan { get; set; }
        public virtual IEnumerable<BaiDau> BaiDau { get; set; }
    }
}
