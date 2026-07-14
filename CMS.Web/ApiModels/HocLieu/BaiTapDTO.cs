using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class BaiTapDTO
    {
        public int Id { get; set; }
        public int ChiTietMonHocId { get; set; }
        public int? DeThiId { get; set; }
        public int? MucDo { get; set; }
        public string KyHieuBaiTap { get; set; }
        public string TieuDe { get; set; }
        public string KyHieu { get; set; }
        public string DeBai { get; set; }
        public bool LaBatBuoc { get; set; }
        public bool ShowBaiGiaiMau { get; set; }
        public bool Deleted { get; set; }
        public double? DiemDanhGiaTrungBinh { get; set; }
        public string LinkVideoHuongDanLam { get; set; }
        public ChiTietMonHocDTO ChiTietMonHoc { get; set; }
        public DeThiDTO DeThi { get; set; }
        public IEnumerable<LamBaiTapDTO> LamBaiTap { get; set; }
        public IEnumerable<TepYeuCauDTO> TepYeuCau { get; set; }
        public static BaiTapDTO FromEntity(BaiTap item)
        {
            return new BaiTapDTO()
            {
                Id = item.Id,
                DeThiId = item.DeThiId,
                ChiTietMonHocId = item.ChiTietMonHocId,
                KyHieuBaiTap = item.KyHieuBaiTap,
                TieuDe = item.TieuDe,
                MucDo = item.MucDo,
                KyHieu = item.ChiTietMonHoc?.MonHoc?.KyHieu,
                DeBai = item.DeBai,
                LaBatBuoc = item.LaBatBuoc,
                ShowBaiGiaiMau = item.ShowBaiGiaiMau,
                Deleted = item.Deleted,
                DiemDanhGiaTrungBinh = item.DiemDanhGiaTrungBinh,
                LinkVideoHuongDanLam = item.LinkVideoHuongDanLam,
                ChiTietMonHoc = item.ChiTietMonHoc != null ? ChiTietMonHocDTO.FromEntity(item.ChiTietMonHoc) : null,
                DeThi = item.DeThi != null ? DeThiDTO.FromEntity(item.DeThi) : null,
                LamBaiTap = item.LamBaiTap?.Select(LamBaiTapDTO.FromEntity),
                TepYeuCau = item.TepYeuCau?.Select(x => TepYeuCauDTO.FromEntity(x)),
            };
        }
        public BaiTap ToEntity()
        {
            return new BaiTap()
            {
                Id = this.Id,
                DeThiId = this.DeThiId,
                ChiTietMonHocId = this.ChiTietMonHocId,
                KyHieuBaiTap = this.KyHieuBaiTap,
                TieuDe = this.TieuDe,
                DeBai = this.DeBai,
                MucDo = this.MucDo,
                LaBatBuoc = this.LaBatBuoc,
                ShowBaiGiaiMau = this.ShowBaiGiaiMau,
                Deleted = this.Deleted,
                LinkVideoHuongDanLam = this.LinkVideoHuongDanLam,
                //DiemDanhGiaTrungBinh = this.DiemDanhGiaTrungBinh,
                ChiTietMonHoc = this.ChiTietMonHoc?.ToEntity(),
                LamBaiTap = this.LamBaiTap?.Select(x => x.ToEntity()),
                TepYeuCau = this.TepYeuCau?.Select(x => x.ToEntity()),
            };
        }
    }
}