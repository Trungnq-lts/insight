using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.DTOs
{
    public class TongHopDanhGiaHocVienMonthDTO
    {
        public DanhGiaHocVien DanhGiaHocVien { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
