using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities.TaskManagement
{
    public class TrangThaiDuAn : BaseEntity
    {
        public int? DuAnId { get; set; }
        public virtual DuAn DuAn { get; set; }
        public int? TrangThaiId { get; set; }
        public virtual TrangThai TrangThai { get; set; }
        public DateTime ThoiGianTao { get; set; }
    }
}
