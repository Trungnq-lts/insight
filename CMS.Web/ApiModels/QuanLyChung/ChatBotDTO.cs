using CMS.Core.Entities;
using System;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class ChatBotDTO
    {
        public int Id { get; set; }
        public string MaChatBot { get; set; }
        public int HocVienId { get; set; }
        public int TrangThai { get; set; }
        public int SoLuotDaDung { get; set; }
        public DateTime NgayTao { get; set; }
        public HocVienDTO HocVien { get; set; }
        public IEnumerable<ChatBotFeedBackDTO> ChatBotFeedBack { get; set; }
        public static ChatBotDTO FromEntity(ChatBot item)
        {
            return new ChatBotDTO()
            {
                Id = item.Id,
                MaChatBot = item.MaChatBot,
                HocVienId = item.HocVienId,
                TrangThai = item.TrangThai,
                SoLuotDaDung = item.SoLuotDaDung,
                NgayTao = item.NgayTao,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
            };
        }
        public ChatBot ToEntity()
        {
            return new ChatBot()
            {
                Id = Id,
                MaChatBot = MaChatBot,
                HocVienId = HocVienId,
                TrangThai = TrangThai,
                SoLuotDaDung = SoLuotDaDung,
                NgayTao = NgayTao,
            };
        }
    }
}
