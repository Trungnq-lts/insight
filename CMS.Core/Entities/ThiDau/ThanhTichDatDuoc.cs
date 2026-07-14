using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class ThanhTichDatDuoc : BaseEntity
    {
        public int ThanhTichGaiDauID { get; set; }
        public int LichSuThiDauID { get; set; }
        public string ThuHangDatDuoc { get; set; }
        public virtual ThanhTichGiaiDau ThanhTichGiaiDau { get; set; }
        public virtual LichSuThiDau LichSuThiDau { get; set; }
    }
}
