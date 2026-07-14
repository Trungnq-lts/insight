using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class CapDoTestCase : BaseEntity
    {
        public string TenDoKho { get; set; }
        public int TitleNhan { get; set; }
        public virtual IEnumerable<TestCase> TestCase { get; set; }
    }
}
