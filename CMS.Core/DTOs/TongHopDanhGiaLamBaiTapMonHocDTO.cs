using CMS.Core.Entities;

namespace CMS.Core.DTOs
{
    public class TongHopDanhGiaLamBaiTapMonHocDTO
    {
        public KhoaHoc KhoaHoc { get; set; }
        public TongHopDanhGiaLamBaiTapDTO TongHopDanhGiaLamBaiTap { get; set; }
        public DangKyHoc DangKyHoc { get; set; }
        public MonHoc MonHoc { get; set; }
        public bool IsHocXong { get; set; }
        public float? ThanhTich { get; set; }
    }
}
