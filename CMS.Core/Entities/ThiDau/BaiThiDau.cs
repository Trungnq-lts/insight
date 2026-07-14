using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class BaiThiDau : BaseEntity
    {
        public int VongDauID { get; set; }
        public int BaiDauID { get; set; }
        public int ThuTu { get; set; }
        public double TongDiem { get; set; }
        public int SoTestCase { get; set; }
        public virtual VongDau VongDau { get; set; }
        public virtual BaiDau BaiDau { get; set; }
        public virtual IEnumerable<BaiLam> BaiLam { get; set; }
    }
}
