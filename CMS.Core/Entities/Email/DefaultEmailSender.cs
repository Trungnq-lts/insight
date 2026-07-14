using CMS.Core.Entities.Messages;
using CMS.Core.Extensions;
using CMS.Core.Interfaces.Services.Messages;
using CMS.Core.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;

namespace CMS.Core.Services.Email
{
    public class DefaultEmailSender : IEmailSender
    {
        private readonly EmailAccountSettings _emailAccountSettings;
        private readonly IEmailAccountService _emailAccountService;
        private readonly IQueuedEmailService _queuedEmailService;

        public DefaultEmailSender(
            IQueuedEmailService queuedEmailService,
            IEmailAccountService emailAccountService)
        {
            _emailAccountSettings = new EmailAccountSettings { DefaultEmailAccountId = 1 };
            _queuedEmailService = queuedEmailService;
            _emailAccountService = emailAccountService;
        }

        /// <summary>
        /// Builds System.Net.Mail.Message
        /// </summary>
        /// <param name="original">SmartStore.Email.Message</param>
        /// <returns>System.Net.Mail.Message</returns>        
        protected virtual MailMessage BuildMailMessage(EmailMessage original)
        {
            MailMessage msg = new MailMessage();

            if (String.IsNullOrEmpty(original.Subject))
            {
                throw new MailSenderException("Required subject is missing!");
            }

            msg.Subject = original.Subject;
            msg.IsBodyHtml = original.BodyFormat == MailBodyFormat.Html;

            if (original.AltText.HasValue())
            {
                msg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(original.AltText, new ContentType("text/html")));
                msg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(original.Body, new ContentType("text/plain")));
            }
            else
            {
                msg.Body = original.Body;
            }

            msg.DeliveryNotificationOptions = DeliveryNotificationOptions.None;

            msg.From = original.From.ToMailAddress();

            msg.To.AddRange(original.To.Where(x => x.Address.HasValue()).Select(x => x.ToMailAddress()));
            msg.CC.AddRange(original.Cc.Where(x => x.Address.HasValue()).Select(x => x.ToMailAddress()));
            msg.Bcc.AddRange(original.Bcc.Where(x => x.Address.HasValue()).Select(x => x.ToMailAddress()));
            msg.ReplyToList.AddRange(original.ReplyTo.Where(x => x.Address.HasValue()).Select(x => x.ToMailAddress()));

            msg.Attachments.AddRange(original.Attachments);

            if (original.Headers != null)
                msg.Headers.AddRange(original.Headers);


            msg.Priority = original.Priority;

            return msg;
        }

        #region IMailSender Members

        public void SendEmail(SmtpContext context, EmailMessage message)
        {

            using (var msg = this.BuildMailMessage(message))
            {
                using (var client = context.ToSmtpClient())
                {
                    ApplySettings(client);
                    client.Send(msg);
                }
            }
        }

        public async Task SendEmailAsync(SmtpContext context, EmailMessage message)
        {
            Guard.NotNull(context, nameof(context));
            Guard.NotNull(message, nameof(message));

            using (var msg = this.BuildMailMessage(message))
            {
                using (var client = context.ToSmtpClient())
                {
                    ApplySettings(client);
                    await client.SendMailAsync(msg);
                }
            }
        }

        private void ApplySettings(SmtpClient client)
        {
            var pickupDirLocation = _emailAccountSettings.PickupDirectoryLocation;
            if (pickupDirLocation.HasValue() && client.DeliveryMethod != SmtpDeliveryMethod.SpecifiedPickupDirectory && Path.IsPathRooted(pickupDirLocation))
            {
                client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                client.PickupDirectoryLocation = pickupDirLocation;
                client.EnableSsl = false;
            }
        }

        public void SendEmail(int queuedEmailId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> SendEmailAsync(int queuedEmailId)
        {
            var result = false;
            var queuedEmail = _queuedEmailService.GetQueuedEmailById(queuedEmailId);
            var message = ConvertEmail(queuedEmail);
            var emailAccount = await _emailAccountService.GetEmailAccountById(queuedEmail.EmailAccountId);
            message.Body += emailAccount.Singnature;
            try
            {
                SmtpContext smtpContext = new SmtpContext(emailAccount);
                await SendEmailAsync(smtpContext, message);
                queuedEmail.SentTime = DateTime.Now;
                result = true;
            }
            catch (Exception ex)
            {
                queuedEmail.SentTries = queuedEmail.SentTries + 1;
                _queuedEmailService.UpdateQueuedEmail(queuedEmail);
                throw ex;
            }
            finally
            {
                _queuedEmailService.UpdateQueuedEmail(queuedEmail);
            }

            return result;
        }
        private void AddEmailAddresses(string addresses, ICollection<EmailAddress> target)
        {
            var arr = addresses.IsEmpty() ? null : addresses.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (arr != null && arr.Length > 0)
            {
                target.AddRange(arr.Where(x => x.Trim().HasValue()).Select(x => new EmailAddress(x)));
            }
        }
        internal EmailMessage ConvertEmail(QueuedEmail qe)
        {
            // 'internal' for testing purposes

            var msg = new EmailMessage(
                new EmailAddress(qe.To),
                qe.Subject.Replace("\r\n", string.Empty),
                qe.Body,
                new EmailAddress(qe.From));

            if (qe.ReplyTo.HasValue())
            {
                msg.ReplyTo.Add(new EmailAddress(qe.ReplyTo));
            }

            AddEmailAddresses(qe.CC, msg.Cc);
            AddEmailAddresses(qe.Bcc, msg.Bcc);

            return msg;
        }

        #endregion
    }
}
