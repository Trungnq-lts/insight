using CMS.Core.Entities.Messages;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.Messages;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.Messages
{
    public class EmailAccountService : IEmailAccountService
    {
        private readonly IRepository<EmailAccount> _emailAccountRepository;
        public EmailAccountService(IRepository<EmailAccount> emailAccountRepository)
        {
            _emailAccountRepository = emailAccountRepository;
        }
        public IQueryable<EmailAccount> GetEmailAccounts(string keywords)
        {
            var query = _emailAccountRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(mauMail =>
                        mauMail.Email.Contains(keywords)
                    );
            }
            return query;
        }

        public async Task<EmailAccount> GetEmailAccountById(int id)
        {
            return await _emailAccountRepository.GetByIdAsync(id);
        }
        public async Task CreateEmailAccount(EmailAccount emailAccount)
        {
            await _emailAccountRepository.AddAsync(emailAccount);
        }
        public async Task UpdateEmailAccount(EmailAccount emailAccount)
        {
            await _emailAccountRepository.UpdateAsync(emailAccount);
        }
        public async Task DeleteEmailAccount(int id)
        {
            var emailAccount = await _emailAccountRepository.GetByIdAsync(id);
            await _emailAccountRepository.DeleteAsync(emailAccount);
        }
    }
}