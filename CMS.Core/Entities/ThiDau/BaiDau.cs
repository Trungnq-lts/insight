using CMS.Core.Entities.ThiDau;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class BaiDau : BaseEntity
    {
        public int VongDauID { get; set; }
        public int CapDoBaiDauID { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public string GoiY { get; set; }
        public string LyThuyet { get; set; }
        public string HuongDan { get; set; }
        public string ResultBaiDau { get; set; }
        public int SoTestCase { get; set; }
        public virtual VongDau VongDau { get; set; }
        public virtual CapDoBaiDau CapDoBaiDau { get; set; }
        public virtual IEnumerable<TestCase> TestCase { get; set; }
        public virtual IEnumerable<BaiThiDau> BaiThiDau { get; set; }
        public virtual IEnumerable<CodeMau> CodeMau { get; set; }
        public virtual IEnumerable<Argument> Argument { get; set; }
    }
}
