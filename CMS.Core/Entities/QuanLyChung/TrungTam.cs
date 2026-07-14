using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class TrungTam : BaseEntity
    {
        [MaxLength(100)]
        public string TenTrungTam { get; set; }
        [MaxLength(500)]
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string MoTaNganhNghe { get; set; }
        public string LinkAnhDaiDien { get; set; }
        public string GioiThieu { get; set; }
        [MaxLength(200)]
        public string LinkFaceBook { get; set; }
        [MaxLength(200)]
        public string LinkSkype { get; set; }
        [MaxLength(200)]
        public string LinkYoutube { get; set; }
        [MaxLength(200)]
        public string LinkWebsite { get; set; }
        [MaxLength(200)]
        public string LinkKhac { get; set; }
        public int SoLuongHocVienOnline { get; set; }
        public int SoLuongHocVienCa1 { get; set; }
        public int SoLuongHocVienCa2 { get; set; }
        public int SoLuongHocVienCa3 { get; set; }
        public int SoLuongTroGiang { get; set; }
        [MaxLength(200)]
        public string NoiQuyTrungTamFile { get; set; }
        public virtual IEnumerable<DangKyHoc> DangKyHoc { get; set; }
        public virtual IEnumerable<KhoaHoc> KhoaHoc { get; set; }
        public virtual IEnumerable<ThongTin> ThongTin { get; set; }
        public virtual IEnumerable<NhanVienTrungTam> NhanVienTrungTam { get; set; }
    }
}
