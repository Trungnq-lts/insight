using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class KetQuaBaiThi : BaseEntity
    {
        public int BaiThiId { get; set; }
        [Column(TypeName = "date")]
        public DateTime NgayCham { get; set; }
        public double? TongDiemCham { get; set; }
        public double? TongDiemToiDa { get; set; }
        public virtual BaiThi BaiThi { get; set; }
    }
}
