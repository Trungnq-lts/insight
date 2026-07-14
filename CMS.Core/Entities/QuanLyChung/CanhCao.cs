using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities
{
    public class CanhCao : BaseEntity
    {
        public int PhanCongTroGiangId { get; set; }
        public int LoaiCanhCaoId { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public virtual PhanCongTroGiang PhanCongTroGiang { get; set; }
        public virtual LoaiCanhCao LoaiCanhCao { get; set; }
    }
}
