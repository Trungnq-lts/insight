using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class MonHocDTO
    {
        public int Id { get; set; }
        public string TenMon { get; set; }
        public string KyHieu { get; set; }
        public float TiLeCanDat { get; set; }
        public string GioiThieu { get; set; }
        public bool TrangThai { get; set; }
        public string LinkIcon { get; set; }
        public int SoThuTuHoc { get; set; }
        public IEnumerable<string> TenKhoaHoc { get; set; }
        public int? CauHoi { get; set; }
        public int? TongSoBaiTap { get; set; }
        public int? SoNgayHoanThanh { get; set; }
        public IEnumerable<ChiTietMonHocDTO> ChiTietMonHoc { get; set; }
        public IEnumerable<DangKyHocDTO> DangKyHoc { get; set; }
        public IEnumerable<DiemDanhHocVienDTO> DiemDanhHocVien { get; set; }
        public IEnumerable<KhoaMonHocDTO> KhoaMonHoc { get; set; }
        public IEnumerable<TienDoHocDTO> TienDoHoc { get; set; }
        public static MonHocDTO FromEntity(MonHoc item)
        {
            return new MonHocDTO()
            {
                Id = item.Id,
                TenMon = item.TenMon,
                KyHieu = item.KyHieu,
                TiLeCanDat = item.TiLeCanDat,
                GioiThieu = item.GioiThieu,
                LinkIcon = item.LinkIcon,
                TrangThai = item.TrangThai,
                SoNgayHoanThanh = item.SoNgayHoanThanh,
                TenKhoaHoc = item.KhoaMonHoc?.Select(x => x.KhoaHoc?.KyHieu),
                TongSoBaiTap = item.ChiTietMonHoc?.Where(x => x.TrangThai.Value).Sum(x => x.TongSoBaiTap),
                TienDoHoc = item.TienDoHoc?.Select(TienDoHocDTO.FromEntity),
            };
        }
        public MonHoc ToEntity()
        {
            return new MonHoc()
            {
                Id = this.Id,
                TenMon = this.TenMon,
                GioiThieu = this.GioiThieu,
                KyHieu = this.KyHieu,
                TiLeCanDat = this.TiLeCanDat,
                LinkIcon = this.LinkIcon,
                TrangThai = this.TrangThai,
                SoNgayHoanThanh = this.SoNgayHoanThanh,
                ChiTietMonHoc = this.ChiTietMonHoc?.Select(x => x.ToEntity()),
                KhoaMonHoc = this.KhoaMonHoc?.Select(x => x.ToEntity()),
                TienDoHoc = this.TienDoHoc?.Select(x => x.ToEntity()),
            };
        }
    }
}