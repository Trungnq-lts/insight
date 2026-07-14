using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities.VideoPlayer
{
    public class VideoSession : BaseEntity
    {
        public int VideoBaiGiangId { get; set; }
        public int ChiTietMonHocId { get; set; }
        public Guid Guid { get; set; }
        public int HocVienId { get; set; }
        public int? TroGiangId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime ExpireTime { get; set; }
        public virtual VideoBaiGiang VideoBaiGiang { get; set; }
        public virtual ChiTietMonHoc ChiTietMonHoc { get; set; }
    }
}
