using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class KhoaHocDTO
    {
        public int Id { get; set; }
        public int? TrungTamId { get; set; }
        public string TenKhoa { get; set; }
        public string AnhDaiDien { get; set; }
        public IEnumerable<string> TenMonHoc { get; set; }
        public IEnumerable<int> SoThuTu { get; set; }
        // public int? MonHocId { get; set; }
        public string GioiThieu { get; set; }
        public string LinkAnhMinhHoa { get; set; }
        public string KyHieu { get; set; }
        public bool HienThi { get; set; }
        public bool? HienThiTrongDangKy { get; set; }
        public IEnumerable<DangKyHocDTO> DangKyHoc { get; set; }
        public IEnumerable<KhoaMonHocDTO> KhoaMonHoc { get; set; }
        public TrungTamDTO TrungTam { get; set; }
        public IEnumerable<GoiKhoaHocDTO> GoiKhoaHoc { get; set; }
        public static KhoaHocDTO FromEntity(KhoaHoc item)
        {
            return new KhoaHocDTO()
            {
                Id = item.Id,
                TrungTamId = item.TrungTamId,
                TenKhoa = item.TenKhoa,
                AnhDaiDien = item.AnhDaiDien,
                TenMonHoc = item.KhoaMonHoc?.Select(x => x.MonHoc?.TenMon),
                GioiThieu = item.GioiThieu,
                LinkAnhMinhHoa = item.LinkAnhMinhHoa,
                SoThuTu = item.KhoaMonHoc?.Select(x => x.SoThuTu),
                KyHieu = item.KyHieu,
                HienThi = item.HienThi,
                HienThiTrongDangKy = item.HienThiTrongDangKy,
                DangKyHoc = item.DangKyHoc?.Select(DangKyHocDTO.FromEntity),
                KhoaMonHoc = item.KhoaMonHoc?.Select(KhoaMonHocDTO.FromEntity),
                TrungTam = item.TrungTam != null ? TrungTamDTO.FromEntity(item.TrungTam) : null,
            };
        }
        public KhoaHoc ToEntity()
        {
            return new KhoaHoc()
            {
                Id = this.Id,
                TrungTamId = this.TrungTamId,
                TenKhoa = this.TenKhoa,
                AnhDaiDien = this.AnhDaiDien,
                KyHieu = this.KyHieu,
                GioiThieu = this.GioiThieu,
                LinkAnhMinhHoa = this.LinkAnhMinhHoa,
                HienThi = this.HienThi,
                HienThiTrongDangKy = this.HienThiTrongDangKy,
                KhoaMonHoc = this.KhoaMonHoc?.Select(x => x.ToEntity()),
            };
        }
    }
}