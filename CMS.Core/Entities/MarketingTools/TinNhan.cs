using CMS.Core.Interfaces.Features;
using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities
{
    public class TinNhan : BaseEntity, IAuthorable
    {
        public int MauTinNhanId { get; set; }
        public int CreatorId { get; set; }
        public int? UpdaterId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string NoiDung { get; set; }
        public int ThuTu { get; set; }
        public virtual HocVien Creator { get; set; }
        public virtual HocVien Updater { get; set; }
        public virtual MauTinNhan MauTinNhan { get; set; }
    }
}
