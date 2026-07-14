using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class Argument : BaseEntity
    {
        public int BaiDauID { get; set; }
        public int MucDoUuTien { get; set; }
        public string NoiDung { get; set; }
        public virtual BaiDau BaiDau { get; set; }
    }
}
