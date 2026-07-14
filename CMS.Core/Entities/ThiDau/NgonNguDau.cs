using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class NgonNguDau : BaseEntity
    {
        public int GiaiDauID { get; set; }
        public int NgonNguLapTrinhID { get; set; }

        public virtual GiaiDau GiaiDau { get; set; }
        public virtual NgonNguLapTrinh NgonNguLapTrinh { get; set; }
    }
}
