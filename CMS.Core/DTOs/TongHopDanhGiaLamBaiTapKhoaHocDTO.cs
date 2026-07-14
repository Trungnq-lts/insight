using CMS.Core.Entities;

namespace CMS.Core.DTOs
{
    public class TongHopDanhGiaLamBaiTapKhoaHocDTO
    {
        public KhoaHoc KhoaHoc { get; set; }
        public TongHopDanhGiaLamBaiTapDTO TongHopDanhGiaLamBaiTap { get; set; }
        public DangKyHoc DangKyHoc { get; set; }
    }
}
