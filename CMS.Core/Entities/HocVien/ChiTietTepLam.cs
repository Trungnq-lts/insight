using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class ChiTietTepLam : BaseEntity, IActivatable
    {
        public int LamBaiTapId { get; set; }
        public int TepYeuCauId { get; set; }
        public int? TroGiangId { get; set; }
        public string BaiLam { get; set; }
        public int TrangThaiTepLamId { get; set; } // 1 nháp, 2 đợi review, 3 đã review - kết quả sai, 4 đã review - kết quả đúng
        public DateTime ThoiGianTao { get; set; }
        public DateTime ThoiGianCapNhat { get; set; }
        public string NhanXet { get; set; }
        public DateTime? ThoiGianNhanXet { get; set; }
        public bool IsActive { get; set; }
        public virtual LamBaiTap LamBaiTap { get; set; }
        public virtual TepYeuCau TepYeuCau { get; set; }
        public virtual HocVien TroGiang { get; set; }
        public virtual IEnumerable<MediaFileBaiLam> MediaFileBaiLams { get; set; }
    }
}