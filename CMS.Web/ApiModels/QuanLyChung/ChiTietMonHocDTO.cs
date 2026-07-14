using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class ChiTietMonHocDTO
    {
        public int Id { get; set; }
        public int MonHocId { get; set; }
        public int SoThuTuHoc { get; set; }
        public string TenChiTietMonHoc { get; set; }
        public int? TongSoBaiTap { get; set; }
        public bool? TrangThai { get; set; }
        public int? SoBaiCanDat { get; set; }
        public string HocLieu { get; set; }
        public string kyHieu { get; set; }
        public int? VideoBaiGiangId { get; set; }
        public IEnumerable<BaiTapDTO> BaiTap { get; set; }
        public MonHocDTO MonHoc { get; set; }
        public VideoBaiGiangDTO VideoBaiGiang { get; set; }
        public IEnumerable<HocLieuChiTietMonDTO> HocLieuChiTietMon { get; set; }
        public static ChiTietMonHocDTO FromEntity(ChiTietMonHoc item)
        {
            return new ChiTietMonHocDTO()
            {
                Id = item.Id,
                MonHocId = item.MonHocId,
                SoThuTuHoc = item.SoThuTuHoc,
                kyHieu = item.MonHoc?.KyHieu,
                TenChiTietMonHoc = item.TenChiTietMonHoc,
                TongSoBaiTap = item.TongSoBaiTap,
                SoBaiCanDat = item.SoBaiCanDat,
                HocLieu = item.HocLieu,
                TrangThai = item.TrangThai,
                VideoBaiGiangId = item.VideoBaiGiangId,
                BaiTap = item.BaiTap?.Select(BaiTapDTO.FromEntity),
                MonHoc = item.MonHoc != null ? MonHocDTO.FromEntity(item.MonHoc) : null,
                VideoBaiGiang = item.VideoBaiGiang != null ? VideoBaiGiangDTO.FromEntity(item.VideoBaiGiang) : null,
                HocLieuChiTietMon = item.HocLieuChiTietMon?.Select(HocLieuChiTietMonDTO.FromEntity)
            };
        }
        public ChiTietMonHoc ToEntity()
        {
            return new ChiTietMonHoc()
            {
                Id = this.Id,
                MonHocId = this.MonHocId,
                SoThuTuHoc = this.SoThuTuHoc,
                TenChiTietMonHoc = this.TenChiTietMonHoc,
                TongSoBaiTap = this.TongSoBaiTap,
                SoBaiCanDat = this.SoBaiCanDat,
                HocLieu = this.HocLieu,
                TrangThai = this.TrangThai,
                VideoBaiGiangId = this.VideoBaiGiangId,
                BaiTap = this.BaiTap?.Select(x => x.ToEntity()),
                MonHoc = this.MonHoc?.ToEntity(),
                VideoBaiGiang = this.VideoBaiGiang?.ToEntity(),
                HocLieuChiTietMon = this.HocLieuChiTietMon?.Select(x => x.ToEntity())
            };
        }
    }
}