using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class CodeMau : BaseEntity
    {
        public int NgonNguLapTrinhID { get; set; }
        public int BaiDauID { get; set; }
        public string CodeDefault { get; set; }
        public NgonNguLapTrinh NgonNguLapTrinh { get; set; }
        public BaiDau BaiDau { get; set; }
    }
}
