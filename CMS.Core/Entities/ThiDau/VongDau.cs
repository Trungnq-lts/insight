using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class VongDau : BaseEntity
    {
        public int GiaiDauID { get; set; }
        public int LuatTinhDiemID { get; set; }
        public int ThuTu { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string MoTa { get; set; }
        public double DiemDauVao { get; set; }
        public double EloDauVao { get; set; }
        public virtual IEnumerable<BaiDau> BaiDau { get; set; }
        public virtual IEnumerable<BaiThiDau> BaiThiDau { get; set; }
        public virtual IEnumerable<DuVongDau> DuVongDau { get; set; }
        public virtual GiaiDau GiaiDau { get; set; }
        public virtual LuatTinhDiem LuatTinhDiem { get; set; }
    }
}
