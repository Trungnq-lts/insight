using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class ThongTin : BaseEntity
    {
        public int? TrungTamId { get; set; }
        public int? HocVienId { get; set; }
        public int? MucThongTinId { get; set; }
        [MaxLength(200)]
        public string TieuDe { get; set; }
        public string MetaImage { get; set; }
        public string? LinkYoutube { get; set; }
        public string NoiDung { get; set; }
        public string NguoiTao { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public DateTime ThoiGianCapNhat { get; set; }
        public bool TrangThai { get; set; }
        public bool LaNoiBat { get; set; }
        public bool LaThongBao { get; set; }
        [Column(TypeName = "DateTime")]
        public DateTime? NgayDang { get; set; }
        [Column(TypeName = "DateTime")]
        public DateTime? NgayHetHan { get; set; }
        public virtual IEnumerable<TuongTac> TuongTac { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual TrungTam TrungTam { get; set; }
        public virtual MucThongTin MucThongTin { get; set; }
    }
}