using CMS.Core.Entities;
using System;

namespace CMS.Web.ApiModels
{
    public class DanhGiaHocVienDTO
    {
        public int Id { get; set; }
        public int? TapTrungId { get; set; }
        public int? ChiuKhoId { get; set; }
        public int? DamMeId { get; set; }
        public int? TuHocId { get; set; }
        public int? GioGiacId { get; set; }
        public int? TocDoId { get; set; }
        public int? MaNguonId { get; set; }
        public int? TuDuyId { get; set; }
        public int? HopTacId { get; set; }
        public int? KhaNangTuongTacId { get; set; }
        public int? SuPhamId { get; set; }
        public DateTime ThoiGian { get; set; }
        public string NhanXetTroGiang { get; set; }
        public string NhanXetEdu { get; set; }
        public TapTrung TapTrung { get; set; }
        public ChiuKho ChiuKho { get; set; }
        public DamMe DamMe { get; set; }
        public TuHoc TuHoc { get; set; }
        public GioGiac GioGiac { get; set; }
        public TocDo TocDo { get; set; }
        public MaNguon MaNguon { get; set; }
        public TuDuy TuDuy { get; set; }
        public HopTac HopTac { get; set; }
        public KhaNangTuongTac KhaNangTuongTac { get; set; }
        public SuPham SuPham { get; set; }
        public static DanhGiaHocVienDTO FromEntity(DanhGiaHocVien item)
        {
            return new DanhGiaHocVienDTO()
            {
                Id = item.Id,
                TapTrungId = item.TapTrungId,
                ChiuKhoId = item.ChiuKhoId,
                DamMeId = item.DamMeId,
                TuHocId = item.TuHocId,
                GioGiacId = item.GioGiacId,
                TocDoId = item.TocDoId,
                MaNguonId = item.MaNguonId,
                TuDuyId = item.TuDuyId,
                HopTacId = item.HopTacId,
                KhaNangTuongTacId = item.KhaNangTuongTacId,
                SuPhamId = item.SuPhamId,
                ThoiGian = item.ThoiGian,
                NhanXetTroGiang = item.NhanXetTroGiang,
                NhanXetEdu = item.NhanXetEdu,
                TapTrung = item.TapTrungId == null ? null : new TapTrung() { Id = (int)item.TapTrungId, TenLoai = item.TapTrung.TenLoai, SoDiem = item.TapTrung.SoDiem },
                ChiuKho = item.ChiuKhoId == null ? null : new ChiuKho() { Id = (int)item.ChiuKhoId, TenLoai = item.ChiuKho.TenLoai, SoDiem = item.ChiuKho.SoDiem },
                DamMe = item.DamMeId == null ? null : new DamMe() { Id = (int)item.DamMeId, TenLoai = item.DamMe.TenLoai, SoDiem = item.DamMe.SoDiem },
                TuHoc = item.TuHocId == null ? null : new TuHoc() { Id = (int)item.TuHocId, TenLoai = item.TuHoc.TenLoai, SoDiem = item.TuHoc.SoDiem },
                GioGiac = item.GioGiacId == null ? null : new GioGiac() { Id = (int)item.GioGiacId, TenLoai = item.GioGiac.TenLoai, SoDiem = item.GioGiac.SoDiem },
                TocDo = item.TocDoId == null ? null : new TocDo() { Id = (int)item.TocDoId, TenLoai = item.TocDo.TenLoai, SoDiem = item.TocDo.SoDiem },
                MaNguon = item.MaNguonId == null ? null : new MaNguon() { Id = (int)item.MaNguonId, TenLoai = item.MaNguon.TenLoai, SoDiem = item.MaNguon.SoDiem },
                TuDuy = item.TuDuyId == null ? null : new TuDuy() { Id = (int)item.TuDuyId, TenLoai = item.TuDuy.TenLoai, SoDiem = item.TuDuy.SoDiem },
                HopTac = item.HopTacId == null ? null : new HopTac() { Id = (int)item.HopTacId, TenLoai = item.HopTac.TenLoai, SoDiem = item.HopTac.SoDiem },
                KhaNangTuongTac = item.KhaNangTuongTacId == null ? null : new KhaNangTuongTac() { Id = (int)item.KhaNangTuongTacId, TenLoai = item.KhaNangTuongTac.TenLoai, SoDiem = item.KhaNangTuongTac.SoDiem },
                SuPham = item.SuPhamId == null ? null : new SuPham() { Id = (int)item.SuPhamId, TenLoai = item.SuPham.TenLoai, SoDiem = item.SuPham.SoDiem }
            };
        }
        public DanhGiaHocVien ToEntity()
        {
            return new DanhGiaHocVien()
            {
                Id = this.Id,
                TapTrungId = this.TapTrungId,
                ChiuKhoId = this.ChiuKhoId,
                DamMeId = this.DamMeId,
                TuHocId = this.TuHocId,
                GioGiacId = this.GioGiacId,
                TocDoId = this.TocDoId,
                MaNguonId = this.MaNguonId,
                TuDuyId = this.TuDuyId,
                HopTacId = this.HopTacId,
                KhaNangTuongTacId = this.KhaNangTuongTacId,
                SuPhamId = this.SuPhamId,
                ThoiGian = this.ThoiGian,
                NhanXetTroGiang = this.NhanXetTroGiang,
                NhanXetEdu = this.NhanXetEdu,
                TapTrung = this.TapTrung,
                ChiuKho = this.ChiuKho,
                DamMe = this.DamMe,
                TuHoc = this.TuHoc,
                GioGiac = this.GioGiac,
                TocDo = this.TocDo,
                MaNguon = this.MaNguon,
                TuDuy = this.TuDuy,
                HopTac = this.HopTac,
                KhaNangTuongTac = this.KhaNangTuongTac,
                SuPham = this.SuPham,
            };
        }
    }
}
