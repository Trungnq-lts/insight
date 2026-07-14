using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities.TaskManagement
{
    public class BaoCao : BaseEntity
    {
        public int? ChiTietCongViecId { get; set; }
        public virtual ChiTietCongViec ChiTietCongViec { get; set; }
        public int? ThanhVienDuAnId { get; set; }
        public virtual ThanhVienDuAn ThanhVienDuAn { get; set; }
        public string NoiDung { get; set; }
        public DateTime ThoiGianTao { get; set; }
    }
}
