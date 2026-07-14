using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class TrungTamDTO
    {
        public int Id { get; set; }
        public string TenTrungTam { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string MoTaNganhNghe { get; set; }
        public string LinkAnhDaiDien { get; set; }
        public string GioiThieu { get; set; }
        public string LinkFaceBook { get; set; }
        public string LinkSkype { get; set; }
        public string LinkYoutube { get; set; }
        public string LinkWebsite { get; set; }
        public string LinkKhac { get; set; }
        public int TongSoHocVien { get; set; }
        //public IEnumerable<DangKyHocDTO> DangKyHoc { get; set; }
        //public IEnumerable<KhoaHocDTO> KhoaHoc { get; set; }
        //public IEnumerable<NhanVienDTO> NhanVien { get; set; }
        //public IEnumerable<ThongTinDTO> ThongTin { get; set; }
        public static TrungTamDTO FromEntity(TrungTam item)
        {
            return new TrungTamDTO()
            {
                Id = item.Id,
                TenTrungTam = item.TenTrungTam,
                DiaChi = item.DiaChi,
                SoDienThoai = item.SoDienThoai,
                MoTaNganhNghe = item.MoTaNganhNghe,
                LinkAnhDaiDien = item.LinkAnhDaiDien,
                GioiThieu = item.GioiThieu,
                LinkFaceBook = item.LinkFaceBook,
                LinkSkype = item.LinkSkype,
                LinkYoutube = item.LinkYoutube,
                LinkWebsite = item.LinkWebsite,
                LinkKhac = item.LinkKhac,
            };
        }
        public TrungTam ToEntity()
        {
            return new TrungTam()
            {
                Id = this.Id,
                TenTrungTam = this.TenTrungTam,
                DiaChi = this.DiaChi,
                SoDienThoai = this.SoDienThoai,
                MoTaNganhNghe = this.MoTaNganhNghe,
                LinkAnhDaiDien = this.LinkAnhDaiDien,
                GioiThieu = this.GioiThieu,
                LinkFaceBook = this.LinkFaceBook,
                LinkSkype = this.LinkSkype,
                LinkYoutube = this.LinkYoutube,
                LinkWebsite = this.LinkWebsite,
                LinkKhac = this.LinkKhac,
            };
        }
    }
}