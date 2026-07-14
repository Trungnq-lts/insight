using CMS.Core.Entities.Messages;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services.Messages
{
    public interface IEmailAccountService
    {
        public IQueryable<EmailAccount> GetEmailAccounts(string keywords);
        public Task<EmailAccount> GetEmailAccountById(int id);
        public Task CreateEmailAccount(EmailAccount emailAccount);
        public Task UpdateEmailAccount(EmailAccount emailAccount);
        public Task DeleteEmailAccount(int id);
    }
}