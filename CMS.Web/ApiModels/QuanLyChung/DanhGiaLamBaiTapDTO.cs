using CMS.Core.Entities;

namespace CMS.Web.ApiModels
{
    public class DanhGiaLamBaiTapDTO
    {
        public int Id { get; set; }
        public int LamBaiTapId { get; set; }
        public int HocVienId { get; set; }
        public double Logic { get; set; }
        public string MoTaLogic { get; set; }
        public double TuDuy { get; set; }
        public string MoTaTuDuy { get; set; }
        public double TuongTacNguoiDung { get; set; }
        public string MoTaTuongTacNguoiDung { get; set; }
        public double XuLyLoi { get; set; }
        public string MoTaXuLyLoi { get; set; }
        public double HieuSuat { get; set; }
        public string MoTaHieuSuat { get; set; }
        public double DiemTrungBinh { get; set; }
        public string TongKet { get; set; }
        public virtual HocVienDTO HocVien { get; set; }
        public virtual LamBaiTapDTO LamBaiTap { get; set; }
        public static DanhGiaLamBaiTapDTO FromEntity(DanhGiaLamBaiTap item)
        {
            return new DanhGiaLamBaiTapDTO()
            {
                Id = item.Id,
                LamBaiTapId = item.LamBaiTapId,
                HocVienId = item.HocVienId,
                Logic = item.Logic,
                MoTaLogic = item.MoTaLogic,
                TuDuy = item.TuDuy,
                MoTaTuDuy = item.MoTaTuDuy,
                TuongTacNguoiDung = item.TuongTacNguoiDung,
                MoTaTuongTacNguoiDung = item.MoTaTuongTacNguoiDung,
                XuLyLoi = item.XuLyLoi,
                MoTaXuLyLoi = item.MoTaXuLyLoi,
                HieuSuat = item.HieuSuat,
                MoTaHieuSuat = item.MoTaHieuSuat,
                DiemTrungBinh = item.DiemTrungBinh,
                TongKet = item.TongKet,
            };
        }
        public DanhGiaLamBaiTap ToEntity()
        {
            return new DanhGiaLamBaiTap()
            {
                Id = this.Id,
                LamBaiTapId = this.LamBaiTapId,
                HocVienId = this.HocVienId,
                Logic = this.Logic,
                MoTaLogic = this.MoTaLogic,
                TuDuy = this.TuDuy,
                MoTaTuDuy = this.MoTaTuDuy,
                TuongTacNguoiDung = this.TuongTacNguoiDung,
                MoTaTuongTacNguoiDung = this.MoTaTuongTacNguoiDung,
                XuLyLoi = this.XuLyLoi,
                MoTaXuLyLoi = this.MoTaXuLyLoi,
                HieuSuat = this.HieuSuat,
                MoTaHieuSuat = this.MoTaHieuSuat,
                DiemTrungBinh = this.DiemTrungBinh,
                TongKet = this.TongKet,
            };
        }
    }
}

