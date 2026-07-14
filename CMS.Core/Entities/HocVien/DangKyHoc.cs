using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class DangKyHoc : BaseEntity, IActivatable
    {
        public int HocVienId { get; set; }

        public int TrungTamId { get; set; }

        public int KhoaHocId { get; set; }

        public int? DangHocId { get; set; }

        public int? MonHienTaiId { get; set; }

        public bool HocXong { get; set; }

        public DateTime NgayDangKy { get; set; }
        [Column(TypeName = "Date")]
        public DateTime? NgayHoanThanh { get; set; }
        [Column(TypeName = "Date")]
        public DateTime? NgayDuKienHoanThanh { get; set; }

        public bool DongHocPhi { get; set; }
        public float? SoTienDaDong { get; set; }
        [Column(TypeName = "Date")]
        public DateTime? NgayHenDong { get; set; }
        [Column(TypeName = "Date")]
        public DateTime? NgayDongHocPhi { get; set; }
        public bool IsActive { get; set; }
        public string GhiChu { get; set; }
        public int? DotTuyenSinhId { get; set; }
        public int? LopHocId { get; set; }
        public int? GiaGoiChuongTrinh { get; set; }
        public bool? LaChinhThuc { get; set; }
        public bool? LaOnline { get; set; }
        public virtual DotTuyenSinh DotTuyenSinh { get; set; }
        public virtual LopHoc LopHoc { get; set; }
        public virtual DangHoc DangHoc { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual TrungTam TrungTam { get; set; }
        public virtual KhoaHoc KhoaHoc { get; set; }
        public virtual MonHoc MonHienTai { get; set; }
        public virtual IEnumerable<TienDoHoc> TienDoHoc { get; set; }
    }
}