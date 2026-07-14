using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class NgonNguLapTrinh : BaseEntity
    {
        public string TenNgonNgu { get; set; }
        public string KeyMonaca { get; set; }
        public string MoTa { get; set; }
        public int LanguageChoice { get; set; }
        public virtual IEnumerable<NgonNguDau> NgonNguDau { get; set; }
        public virtual IEnumerable<DuVongDau> DuVongDau { get; set; }
        public virtual IEnumerable<CodeMau> CodeMau { get; set; }
    }
}
