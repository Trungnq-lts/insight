using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class HocVienLamBaiTapDTO
    {
        public int BaiTapId { get; set; }
        public int? BaiTapIdPrev { get; set; }
        public int? BaiTapIdNext { get; set; }
        public int ChiTietMonHocId { get; set; }
        public int? DeThiId { get; set; }
        public string KyHieuBaiTap { get; set; }
        public string TieuDe { get; set; }
        public string DeBai { get; set; }
        public string TenChiTietMonHoc { get; set; }
        public string LinkVideoHuongDanLam { get; set; }
        public int? MucDo { get; set; }
        public double? DiemDanhGiaTrungBinh { get; set; }
        public bool ShowBaiGiaiMau { get; set; }
        public LamBaiTapDTO LamBaiTap { get; set; }
        public IEnumerable<TepYeuCauDTO> TepYeuCau { get; set; }
        public static HocVienLamBaiTapDTO FromEntity(BaiTap item, bool includeBaiGiaiMau = true)
        {
            if (item == null)
                return null;
            return new HocVienLamBaiTapDTO()
            {
                BaiTapId = item.Id,
                DeThiId = item.DeThiId,
                ChiTietMonHocId = item.ChiTietMonHocId,
                KyHieuBaiTap = item.KyHieuBaiTap,
                DeBai = item.DeBai,
                MucDo = item.MucDo,
                DiemDanhGiaTrungBinh = item.DiemDanhGiaTrungBinh,
                TenChiTietMonHoc = item.ChiTietMonHoc?.TenChiTietMonHoc,
                TieuDe = item.TieuDe,
                LinkVideoHuongDanLam = item.LinkVideoHuongDanLam,
                ShowBaiGiaiMau = item.ShowBaiGiaiMau,
                LamBaiTap = LamBaiTapDTO.FromEntity(item.LamBaiTap?.FirstOrDefault()),
                TepYeuCau = item.TepYeuCau?.Select(x => TepYeuCauDTO.FromEntity(x, includeBaiGiaiMau))
            };
        }
    }
}