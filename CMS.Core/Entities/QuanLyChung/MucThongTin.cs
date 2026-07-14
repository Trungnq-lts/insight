using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class MucThongTin : BaseEntity
    {
        [MaxLength(100)]
        public string TenMuc { get; set; }
        public string Icon { get; set; }
        public bool IsPublicCreate { get; set; }
        public virtual IEnumerable<ThongTin> ThongTin { get; set; }

    }
}
