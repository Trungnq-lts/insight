using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class KhaNangTuongTac : BaseEntity
    {
        [MaxLength(200)]
        public string TenLoai { get; set; }
        public int SoDiem { get; set; }
        public virtual IEnumerable<DanhGiaHocVien> DanhGiaHocVien { get; set; }
    }
}
