using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities
{
    public class TienDoHoc : BaseEntity
    {
        public int HocVienId { get; set; }
        public int DangKyHocId { get; set; }
        public int MonHienTaiId { get; set; }
        public bool HocXong { get; set; }
        public float? TyLeThanhTich { get; set; }
        public DateTime? ThoiGianBatDau { get; set; }
        public DateTime? ThoiGianGioiHan { get; set; }
        public DateTime? ThoiGianHoanThanh { get; set; }
        public int? SoLanDaGiaHan { get; set; }
        public virtual MonHoc MonHienTai { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual DangKyHoc DangKyHoc { get; set; }
    }
}