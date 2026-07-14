using CMS.Core.Entities;

namespace CMS.Web.ApiModels.QuanLyChung
{
    public class ThuocTinhDanhGiaDTO
    {
        public int Id { get; set; }
        public string TenLoai { get; set; }
        public int SoDiem { get; set; }
        public static ThuocTinhDanhGiaDTO FromEntity(ChiuKho item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public ChiuKho ToChiuKhoEntity()
        {
            return new ChiuKho()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(DamMe item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public DamMe ToDamMeEntity()
        {
            return new DamMe()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(GioGiac item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public GioGiac ToGioGiacEntity()
        {
            return new GioGiac()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(HopTac item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public HopTac ToHopTacEntity()
        {
            return new HopTac()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(MaNguon item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public MaNguon ToMaNguonEntity()
        {
            return new MaNguon()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(KhaNangTuongTac item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public KhaNangTuongTac ToTuongTacEntity()
        {
            return new KhaNangTuongTac()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(SuPham item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public SuPham ToSuPhamEntity()
        {
            return new SuPham()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(TapTrung item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public TapTrung ToTapTrungEntity()
        {
            return new TapTrung()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(TocDo item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public TocDo ToTocDoEntity()
        {
            return new TocDo()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(TuDuy item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public TuDuy ToTuDuyEntity()
        {
            return new TuDuy()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
        public static ThuocTinhDanhGiaDTO FromEntity(TuHoc item)
        {
            return new ThuocTinhDanhGiaDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                SoDiem = item.SoDiem,
            };
        }
        public TuHoc ToTuHocEntity()
        {
            return new TuHoc()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                SoDiem = this.SoDiem,
            };
        }
    }
}
