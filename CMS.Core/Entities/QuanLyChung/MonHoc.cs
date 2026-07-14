using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class MonHoc : BaseEntity
    {
        [MaxLength(50)]
        public string TenMon { get; set; }
        [MaxLength(20)]
        public string KyHieu { get; set; }
        public float TiLeCanDat { get; set; }
        public string GioiThieu { get; set; }
        public string LinkIcon { get; set; }
        public bool TrangThai { get; set; }
        public int? SoNgayHoanThanh { get; set; }
        public virtual IEnumerable<ChiTietMonHoc> ChiTietMonHoc { get; set; }
        public virtual IEnumerable<DangKyHoc> DangKyHoc { get; set; }
        public virtual IEnumerable<DiemDanhHocVien> DiemDanhHocVien { get; set; }
        public virtual IEnumerable<KhoaMonHoc> KhoaMonHoc { get; set; }
        public virtual IEnumerable<TienDoHoc> TienDoHoc { get; set; }
        public virtual IEnumerable<PhanCongTroGiang> PhanCongTroGiang { get; set; }
    }
}
