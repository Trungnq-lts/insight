using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class KhoaHoc : BaseEntity
    {
        public int? TrungTamId { get; set; }
        public string TenKhoa { get; set; }
        public string GioiThieu { get; set; }
        public string AnhDaiDien { get; set; }
        [MaxLength(20)]
        public string KyHieu { get; set; }
        public string LinkAnhMinhHoa { get; set; }
        public bool HienThi { get; set; }
        public bool? HienThiTrongDangKy { get; set; }
        public int SoThangHoc { get; set; }
        public virtual IEnumerable<DangKyHoc> DangKyHoc { get; set; }
        public virtual IEnumerable<KhoaMonHoc> KhoaMonHoc { get; set; }
        public virtual TrungTam TrungTam { get; set; }
        public virtual IEnumerable<GoiKhoaHoc> GoiKhoaHoc { get; set; }
        public virtual IEnumerable<HienThiDeThi> HienThiDeThi { get; set; }
        public virtual IEnumerable<PhanCongTroGiang> PhanCongTroGiang { get; set; }
    }
}
