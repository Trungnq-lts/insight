using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class ThanhTich: BaseEntity
    {
        public string TenThanhTich { get; set; }
        public int ThuHangTu { get; set; }
        public int ThuHangDen { get; set; }
        public virtual IEnumerable<ThanhTichGiaiDau> ThanhTichGiaiDau { get; set; }
    }
}
