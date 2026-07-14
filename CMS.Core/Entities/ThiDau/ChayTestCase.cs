using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class ChayTestCase : BaseEntity
    {
        public int BaiLamID { get; set; }
        public int TestCaseID { get; set; }
        public string KetQua { get; set; }
        public double ThoiGianChay { get; set; }
        public virtual BaiLam BaiLam { get; set; }
        public virtual TestCase TestCase { get; set; }
    }
}
