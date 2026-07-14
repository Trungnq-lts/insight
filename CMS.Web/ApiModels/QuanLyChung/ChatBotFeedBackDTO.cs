using CMS.Core.Entities;
using System;

namespace CMS.Web.ApiModels
{
    public class ChatBotFeedBackDTO
    {
        public int Id { get; set; }
        public int ChatBotId { get; set; }
        public string CauHoi { get; set; }
        public string CauTraLoi { get; set; }
        public int DiemDanhGia { get; set; }
        public DateTime NgayDanhGia { get; set; }
        public string MoTa { get; set; }
        public ChatBotDTO ChatBot { get; set; }
        public static ChatBotFeedBackDTO FromEntity(ChatBotFeedBack item)
        {
            return new ChatBotFeedBackDTO()
            {
                Id = item.Id,
                ChatBotId = item.ChatBotId,
                CauHoi = item.CauHoi,
                CauTraLoi = item.CauTraLoi,
                DiemDanhGia = item.DiemDanhGia,
                NgayDanhGia = item.NgayDanhGia,
                MoTa = item.MoTa,
                ChatBot = item.ChatBot != null ? ChatBotDTO.FromEntity(item.ChatBot) : null,
            };
        }
        public ChatBotFeedBack ToEntity()
        {
            return new ChatBotFeedBack()
            {
                Id = Id,
                ChatBotId = ChatBotId,
                CauHoi = CauHoi,
                CauTraLoi = CauTraLoi,
                DiemDanhGia = DiemDanhGia,
                NgayDanhGia = NgayDanhGia,
                MoTa = MoTa,
            };
        }
    }
}
