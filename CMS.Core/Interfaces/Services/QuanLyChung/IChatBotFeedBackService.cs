using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IChatBotFeedBackService
    {
        public IQueryable<ChatBotFeedBack> GetChatBotFeedBack(string keywords);
        public Task<ChatBotFeedBack> GetChatBotFeedBackById(int id);
        public Task CreateChatBotFeedBack(ChatBotFeedBack ChatBotFeedBack);
        public Task UpdateChatBotFeedBack(ChatBotFeedBack ChatBotFeedBack);
        public Task DeleteChatBotFeedBack(int id);
    }
}