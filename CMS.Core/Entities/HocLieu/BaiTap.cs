using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class BaiTap : BaseEntity, ISoftDeletable
    {
        public int ChiTietMonHocId { get; set; }
        public int? DeThiId { get; set; }
        public int? MucDo { get; set; }
        [MaxLength(20)]
        public string KyHieuBaiTap { get; set; }
        public string LinkVideoHuongDanLam { get; set; }
        public string TieuDe { get; set; }
        public string DeBai { get; set; }
        public bool LaBatBuoc { get; set; }
        public bool ShowBaiGiaiMau { get; set; }
        public bool Deleted { get; set; }
        public double? DiemDanhGiaTrungBinh { get; set; }
        public virtual ChiTietMonHoc ChiTietMonHoc { get; set; }
        public virtual DeThi DeThi { get; set; }
        public virtual IEnumerable<LamBaiTap> LamBaiTap { get; set; }
        public virtual IEnumerable<TepYeuCau> TepYeuCau { get; set; }
        public virtual IEnumerable<DanhGiaBaiTap> DanhGiaBaiTap { get; set; }


    }
}
