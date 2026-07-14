
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class PhanCongTroGiang : BaseEntity
    {
        public int HocVienId { get; set; }
        public int TroGiangId { get; set; }
        public int? KhoaHocId { get; set; }
        public int? MonHocId { get; set; }
        public DateTime ThoiGianPhanCong { get; set; }
        public DateTime PhanCongDen { get; set; }
        public int TrangThai { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual HocVien TroGiang { get; set; }
        public virtual KhoaHoc KhoaHoc { get; set; }
        public virtual MonHoc MonHoc { get; set; }
        public virtual IEnumerable<DanhGiaHocPhan> DanhGiaHocPhan { get; set; }
    }
}
