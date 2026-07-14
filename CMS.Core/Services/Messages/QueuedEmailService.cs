using CMS.Core.Entities.Messages;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.Messages;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.Messages
{
    public class QueuedEmailService : IQueuedEmailService
    {
        private readonly IRepository<QueuedEmail> _queuedEmailRepository;
        public QueuedEmailService(IRepository<QueuedEmail> queuedEmailRepository)
        {
            _queuedEmailRepository = queuedEmailRepository;
        }
        public void DeleteQueuedEmailAttachment(QueuedEmailAttachment attachment)
        {
            throw new NotImplementedException();
        }

        public void EmailOpened(int queuedEmailId)
        {
            var queuedEmail = _queuedEmailRepository.TableUntracked
                .FirstOrDefault(x => x.Id == queuedEmailId);
            queuedEmail.Opened = true;
            queuedEmail.OpenedTime = DateTime.Now;
            _queuedEmailRepository.Update(queuedEmail);
        }

        public QueuedEmailAttachment GetQueuedEmailAttachmentById(int id)
        {
            throw new NotImplementedException();
        }

        public QueuedEmail GetQueuedEmailById(int queuedEmailId)
        {
            var queuedEmail = _queuedEmailRepository.TableUntracked
                .FirstOrDefault(x => x.Id == queuedEmailId);
            return queuedEmail;
        }

        public void InsertQueuedEmail(QueuedEmail queuedEmail)
        {
            queuedEmail.CreatedTime = DateTime.Now;
            queuedEmail.SentTries = 0;
            _queuedEmailRepository.Add(queuedEmail);
        }

        public byte[] LoadQueuedEmailAttachmentBinary(QueuedEmailAttachment attachment)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendEmailAsync(QueuedEmail queuedEmail)
        {
            throw new NotImplementedException();
        }

        public void UpdateQueuedEmail(QueuedEmail queuedEmail)
        {
            _queuedEmailRepository.Update(queuedEmail);
        }
    }
}
