using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class BaiLam : BaseEntity
    {
        public int BaiThiDauID { get; set; }
        public int DoiThuID { get; set; }
        public string NoiDungCode { get; set; }
        public DateTime ThoiGianLuuBai { get; set; }
        public int SoTestCasePass { get; set; }
        public double TongThoiGianChay { get; set; }
        public double KetQuaBai { get; set; }
        public virtual BaiThiDau BaiThiDau { get; set; }
        public virtual DoiThu DoiThu { get; set; }
        public virtual IEnumerable<ChayTestCase> ChayTestCase { get; set; }
    }
}
