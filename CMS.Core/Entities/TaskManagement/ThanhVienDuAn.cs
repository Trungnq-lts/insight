using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities.TaskManagement
{
    public class ThanhVienDuAn : BaseEntity
    {
        public int? HocVienId { get; set; }
        public virtual HocVien HocVien { get; set; }
        public int? QuyenDuAnId { get; set; }
        public DateTime? NgayThamGia { get; set; }
        public string GhiChu { get; set; }
        public virtual QuyenDuAn QuyenDuAn { get; set; }
        public virtual IEnumerable<PhanViec> PhanViec { get; set; }
        public virtual IEnumerable<LichSuChiTietCongViec> LichSuChiTietCongViec { get; set; }
        public virtual IEnumerable<BaoCao> BaoCao { get; set; }
        public virtual IEnumerable<CongViec> CongViec { get; set; }
    }
}
