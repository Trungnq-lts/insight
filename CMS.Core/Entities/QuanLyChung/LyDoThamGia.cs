using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class LyDoThamGia : BaseEntity
    {
        public string NoiDungLyDo { get; set; }

        public virtual IEnumerable<LyDoHocVienThamGia> LyDoHocVienThamGia { get; set; }
    }
}
