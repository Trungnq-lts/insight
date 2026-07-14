using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class DuVongDau : BaseEntity
    {
        public int VongDauID { get; set; }
        public int DoiThuID { get; set; }
        public int NgonNguLapTrinhID { get; set; }
        public DateTime ThoiGianVao { get; set; }
        public DateTime ThoiGianDen { get; set; }
        public double DiemSoTong { get; set; }
        public int SoBaiLam { get; set; }
        public int TongSoBai { get; set; }
        public virtual VongDau VongDau { get; set; }
        public virtual DoiThu DoiThu { get; set; }
        public virtual NgonNguLapTrinh NgonNguLapTrinh { get; set; }
    }
}
