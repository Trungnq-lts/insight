using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities
{
    public class MauCanhBao : BaseEntity
    {
        public int CreatorId { get; set; }
        public int UpdaterId { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
        public string TenMau { get; set; }
        public string GhiChu { get; set; }
    }
}
