using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class EloRank : BaseEntity
    {
        public string TenCapDo { get; set; }
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }
        public int GiaTriTu { get; set; }
        public int GiaTriDen { get; set; }
        public virtual IEnumerable<DoiThu> DoiThu { get; set; }
    }
}
