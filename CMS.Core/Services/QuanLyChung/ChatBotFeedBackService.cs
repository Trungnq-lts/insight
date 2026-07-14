using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class ChatBotFeedBackService : IChatBotFeedBackService
    {
        private readonly IRepository<ChatBotFeedBack> _ChatBotFeedBackRepository;
        private readonly IRepository<ChatBot> _chatBotRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        public ChatBotFeedBackService(IRepository<ChatBotFeedBack> ChatBotFeedBackRepository,
                               IRepository<ChatBot> chatBotRepository, IRepository<HocVien> hocVienRepository)
        {
            _ChatBotFeedBackRepository = ChatBotFeedBackRepository;
            _chatBotRepository = chatBotRepository;
            _hocVienRepository = hocVienRepository;
        }
        public IQueryable<ChatBotFeedBack> GetChatBotFeedBack(string keywords)
        {
            var query = _ChatBotFeedBackRepository.TableUntracked.
                Include(c => c.ChatBot)
                .ThenInclude(c => c.HocVien)
                .Where(c => true);

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(ChatBotFeedBack =>
                        ChatBotFeedBack.ChatBot.HocVien.HoTen.ToLower().Contains(keywords)
                        || ChatBotFeedBack.ChatBot.HocVien.Sdt.ToLower().Contains(keywords)
                        || ChatBotFeedBack.ChatBot.HocVien.Email.ToLower().Contains(keywords)
                        || ChatBotFeedBack.ChatBot.HocVien.Account.ToLower().Contains(keywords)
                    );
            }
            return query;
        }

        public async Task<ChatBotFeedBack> GetChatBotFeedBackById(int id)
        {
            return await _ChatBotFeedBackRepository.GetByIdAsync(id);
        }
        public async Task CreateChatBotFeedBack(ChatBotFeedBack ChatBotFeedBack)
        {
            await _ChatBotFeedBackRepository.AddAsync(ChatBotFeedBack);
        }
        public async Task UpdateChatBotFeedBack(ChatBotFeedBack ChatBotFeedBack)
        {
            await _ChatBotFeedBackRepository.UpdateAsync(ChatBotFeedBack);
        }
        public async Task DeleteChatBotFeedBack(int id)
        {
            var ChatBotFeedBack = await _ChatBotFeedBackRepository.GetByIdAsync(id);
            await _ChatBotFeedBackRepository.DeleteAsync(ChatBotFeedBack);
        }
    }
}