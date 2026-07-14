using CMS.Core.Enums;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class LamBaiTap : BaseEntity
    {
        public int HocVienId { get; set; }
        public int BaiTapId { get; set; }
        public int SoLanSai { get; set; }
        public TinhTrangLamBaiTap TinhTrang { get; set; }
        public bool HoanThanh { get; set; }
        public bool DaDanhGia { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public int DangKyHocId { get; set; }
        public virtual IEnumerable<ChiTietTepLam> ChiTietTepLam { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual BaiTap BaiTap { get; set; }
        public virtual DangKyHoc DangKyHoc { get; set; }
        public virtual IEnumerable<DanhGiaLamBaiTap> DanhGiaLamBaiTap { get; set; }
    }
}