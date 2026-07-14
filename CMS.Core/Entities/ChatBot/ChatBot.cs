
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class ChatBot : BaseEntity
    {
        [MaxLength(200)]
        public string MaChatBot { get; set; }
        public int HocVienId { get; set; }
        public int TrangThai { get; set; }
        public int SoLuotDaDung { get; set; }
        public DateTime LanCuoiSuDung { get; set; }
        public DateTime NgayTao { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual IEnumerable<ChatBotFeedBack> ChatBotFeedBack { get; set; }
    }
}
