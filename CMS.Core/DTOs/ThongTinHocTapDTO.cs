using System;

namespace CMS.Core.DTOs
{
    public class ThongTinHocTapDTO
    {
        public TimeSpan ThoiGianDaHoc { get; set; }
        public int SoBuoiDaHoc { get; set; }
        public int SoBuoiNghi { get; set; }
        public int SoBaiTapDaLam { get; set; }
        public int SoBaiTapDaLamHomNay { get; set; }
        public string TenMonHocHienTai { get; set; }
    }
}
