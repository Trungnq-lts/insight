using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class TestCase : BaseEntity
    {
        public int BaiDauID { get; set; }
        public int CapDoTestCaseID { get; set; }
        public int ThuTu { get; set; }
        public string Input { get; set; }
        public string Output { get; set; }
        public double ThoiGianGioiHan { get; set; }
        public virtual BaiDau BaiDau { get; set; }
        public virtual CapDoTestCase CapDoTestCase { get; set; }
        public virtual IEnumerable<ChayTestCase> ChayTestCase { get; set; }
    }
}
