using CMS.Core.Interfaces.Features;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities
{
    public class MauTinNhan : BaseEntity, IAuthorable
    {
        public int CreatorId { get; set; }
        public int? UpdaterId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string TenMau { get; set; }
        public string GhiChu { get; set; }
        public virtual HocVien Creator { get; set; }
        public virtual HocVien Updater { get; set; }
        public virtual IEnumerable<TinNhan> TinNhans { get; set; }
    }
}
