
using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class DanhGiaLamBaiTap : BaseEntity
    {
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
        public double SuRoRang { get; set; }
        public string MoTaSuRoRang { get; set; }
        public double DiemTrungBinh { get; set; }
        public string TongKet { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual LamBaiTap LamBaiTap { get; set; }
    }
}
