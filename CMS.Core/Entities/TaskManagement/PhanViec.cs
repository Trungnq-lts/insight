using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities.TaskManagement
{
    public class PhanViec : BaseEntity
    {
        public int? CongViecId { get; set; }
        public virtual CongViec CongViec { get; set; }
        public int? ThanhVienDuAnId { get; set; }
        public virtual ThanhVienDuAn ThanhVienDuAn { get; set; }
        public DateTime NgayPhanViec { get; set; }
    }
}
