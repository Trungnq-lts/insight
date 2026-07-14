using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class LichSuThiDau : BaseEntity
    {
        public int DoiThuID { get; set; }
        public int GiaiDauID { get; set; }
        public int EloThuong { get; set; }
        public int EloGiaiDau { get; set; }
        public virtual DoiThu DoiThu { get; set; }
        public virtual GiaiDau GiaiDau { get; set; }
        public virtual IEnumerable<ThanhTichDatDuoc> ThanhTichDatDuoc { get; set; }
    }
}
