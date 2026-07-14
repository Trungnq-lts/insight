using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.DTOs
{
    public class TongHopDanhGiaLamBaiTapMonthDTO
    {
        public KhoaHoc KhoaHoc { get; set; }
        public TongHopDanhGiaLamBaiTapDTO TongHopDanhGiaLamBaiTap { get; set; }
        public DangKyHoc DangKyHoc { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
