using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class LoaiCanhCao : BaseEntity
    {
        [MaxLength(200)]
        public string Ten { get; set; }
        public virtual IEnumerable<CanhCao> CanhCao { get; set; }
    }
}
