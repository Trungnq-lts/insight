using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities.TaskManagement
{
    public class TrangThai : BaseEntity
    {
        [MaxLength(100)]
        public string TenTrangThai { get; set; }
        public virtual IEnumerable<TrangThaiDuAn> TrangThaiDuAn { get; set; }
        public virtual IEnumerable<LichSuChiTietCongViec> LichSuChiTietCongViec { get; set; }
        public virtual IEnumerable<ChiTietCongViec> ChiTietCongViec { get; set; }
        public virtual IEnumerable<CongViec> CongViec { get; set; }
    }
}
