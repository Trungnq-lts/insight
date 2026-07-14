using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class TrangThaiHocVien : BaseEntity
    {
        public int HocVienId { get; set; }
        public int TrangThaiId { get; set; }
        [Column(TypeName = "Date")]
        public DateTime NgayTao { get; set; }
        public string GhiChu { get; set; }

        public virtual HocVien HocVien { get; set; }
        public virtual TrangThai TrangThai { get; set; }
    }
}
