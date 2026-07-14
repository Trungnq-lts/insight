using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class LuatTinhDiem : BaseEntity
    {
        public string TenLuat { get; set; }
        public string MoTa { get; set; }
        public virtual IEnumerable<VongDau> VongDau { get; set; }
    }
}
