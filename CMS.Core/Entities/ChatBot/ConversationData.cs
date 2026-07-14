using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class ConversationData : BaseEntity
    {
        public int hocVienId { get; set; }
        public virtual HocVien HocVien { get; set; }
        public Data Data { get; set; }
    }
    public class Data
    {
        public string Id { get; set; }
        public string Content { get; set; }
        public bool Machine { get; set; }
        public bool FailedResponding { get; set; }
        public bool Flagged { get; set; }
        public string ConversationId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
