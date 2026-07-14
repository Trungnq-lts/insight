using CMS.Core.DTOs;
using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IChatBotService
    {
        public IQueryable<ChatBot> GetChatBot(string keywords);
        public Task<ChatBot> GetChatBotById(int id);
        public Task CreateChatBot(ChatBot ChatBot);
        public Task UpdateChatBot(ChatBot ChatBot);
        public Task DeleteChatBot(int id);
        public Task BlockChatBot(int id);
        public Task UnBlockChatBot(int id);
        public Task CreateChatBotForHocVien(int id);
        public Task<Data> SendMessage(int idHocVien, string msg, string msgAdd, bool giuNguCanh);
        public IQueryable<Data> GetMessage(int idHocVien);
        public Task FeedBackMessage(int idHocVien, string cauHoi, string cauTraLoi, int diemDanhGia, string moTa);
        public Task<bool> CheckChatBot(int idHocVien);
        public bool CheckChatBotExist(int idHocVien);
        public Task<object> GetThongTinBaiTap(int baiTapId);
        public Task<Data> BaiTapTuongTu(int idHocVien, SendMessageDTO sendMessageDTO);
        public Task<Data> KienThucLienQuan(int idHocVien, SendMessageDTO sendMessageDTO);
        public Task<Data> KiemTraLoi(int idHocVien, SendMessageDTO sendMessageDTO);
    }
}