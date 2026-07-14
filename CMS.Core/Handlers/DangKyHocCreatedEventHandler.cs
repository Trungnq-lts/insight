using CMS.Core.Entities.Messages;
using CMS.Core.Events;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.Messages;
using CMS.Core.Services.Email;
using System;
using System.Threading.Tasks;

namespace CMS.Core.Handlers
{
    public class DangKyHocCreatedEventHandler : IHandle<DangKyHocCreatedEvent>
    {
        private readonly IEmailSender _emailSender;
        private readonly IBackgroundJob _backgroundJob;
        private readonly IQueuedEmailService _queuedEmailService;
        public DangKyHocCreatedEventHandler(IEmailSender emailSender, IBackgroundJob backgroundJob,
            IQueuedEmailService queuedEmailService)
        {
            _emailSender = emailSender;
            _backgroundJob = backgroundJob;
            _queuedEmailService = queuedEmailService;
        }
        public async Task HandleAsync(DangKyHocCreatedEvent domainEvent)
        {
            var queuedEmail = new QueuedEmail
            {
                Bcc = "",
                Body = "abc",
                CC = "",
                CreatedTime = DateTime.Now,
                EmailAccountId = 1,
                From = "",
                Opened = false,
                SendManually = false,
                To = domainEvent.DangKyHocCreated.HocVien.Email,
                Subject = "test",
            };
            _queuedEmailService.InsertQueuedEmail(queuedEmail);
            _backgroundJob.Enqueue(() => _emailSender.SendEmailAsync(queuedEmail.Id));
        }
    }
}
