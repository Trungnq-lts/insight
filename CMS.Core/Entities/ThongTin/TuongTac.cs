using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class TuongTac : BaseEntity
    {
        public int? ThongTinId { get; set; }
        public int? HocVienId { get; set; }
        public string NoiDungBinhLuan { get; set; }
        public bool isDelete { get; set; }
        [Column(TypeName = "DateTime")]
        public DateTime ThoiGianTao { get; set; }
        [Column(TypeName = "DateTime")]
        public DateTime ThoiGianCapNhat { get; set; }
        public virtual ThongTin ThongTin { get; set; }
        public virtual HocVien HocVien { get; set; }
    }
}
