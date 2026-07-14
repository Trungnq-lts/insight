using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class TepYeuCau : BaseEntity
    {
        public int BaiTapId { get; set; }
        [MaxLength(50)]
        public string TenTep { get; set; }
        [MaxLength(20)]
        public string NgonNgu { get; set; }
        public string GoiYLam { get; set; }

        public string YeuCau { get; set; }
        public string BaiGiaiMau { get; set; }
        public virtual IEnumerable<ChiTietTepLam> ChiTietTepLam { get; set; }
        public virtual BaiTap BaiTap { get; set; }

    }
}