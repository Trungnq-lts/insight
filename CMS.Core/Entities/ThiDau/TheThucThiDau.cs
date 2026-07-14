using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class TheThucThiDau : BaseEntity
    {
        public string TenTheThuc { get; set; }
        public string MoTa { get; set; }
        public virtual IEnumerable<GiaiDau> GiaiDau { get; set; }
    }
}
