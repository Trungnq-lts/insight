using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class ThanhTichGiaiDau : BaseEntity
    {
        public int ThanhTichID { get; set; }
        public int GiaiDauID { get; set; }
        public virtual ThanhTich ThanhTich { get; set; }
        public virtual GiaiDau GiaiDau { get; set; }
        public virtual IEnumerable<ThanhTichDatDuoc> ThanhTichDatDuoc { get; set; }
    }
}
