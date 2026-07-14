using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class DanhGiaHocVien : BaseEntity
    {
        public int? TapTrungId { get; set; }
        public int? ChiuKhoId { get; set; }
        public int? DamMeId { get; set; }
        public int? TuHocId { get; set; }
        public int? GioGiacId { get; set; }
        public int? TocDoId { get; set; }
        public int? MaNguonId { get; set; }
        public int? TuDuyId { get; set; }
        public int? HopTacId { get; set; }
        public int? KhaNangTuongTacId { get; set; }
        public int? SuPhamId { get; set; }
        public int HocVienId { get; set; }
        public DateTime ThoiGian { get; set; }
        [MaxLength(200)]
        public string NhanXetTroGiang { get; set; }
        [MaxLength(200)]
        public string NhanXetEdu { get; set; }
        public virtual TapTrung TapTrung { get; set; }
        public virtual ChiuKho ChiuKho { get; set; }
        public virtual DamMe DamMe { get; set; }
        public virtual TuHoc TuHoc { get; set; }
        public virtual GioGiac GioGiac { get; set; }
        public virtual TocDo TocDo { get; set; }
        public virtual MaNguon MaNguon { get; set; }
        public virtual TuDuy TuDuy { get; set; }
        public virtual HopTac HopTac { get; set; }
        public virtual KhaNangTuongTac KhaNangTuongTac { get; set; }
        public virtual SuPham SuPham { get; set; }
        public virtual HocVien hocVien { get; set; }
    }
}
