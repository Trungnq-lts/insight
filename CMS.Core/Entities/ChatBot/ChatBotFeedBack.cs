
using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class ChatBotFeedBack : BaseEntity
    {
        public int ChatBotId { get; set; }
        public string CauHoi { get; set; }
        public string CauTraLoi { get; set; }
        public int DiemDanhGia { get; set; }
        public DateTime NgayDanhGia { get; set; }
        [MaxLength(200)]
        public string MoTa { get; set; }
        public virtual ChatBot ChatBot { get; set; }
    }
}
