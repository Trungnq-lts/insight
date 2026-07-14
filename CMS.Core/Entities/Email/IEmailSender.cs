using System.Threading.Tasks;

namespace CMS.Core.Services.Email
{
    /// <summary>
    /// contract for email sender 
    /// </summary>
    public interface IEmailSender
    {
        void SendEmail(int queuedEmailId);
        void SendEmail(SmtpContext smtpContext, EmailMessage message);
        Task SendEmailAsync(SmtpContext smtpContext, EmailMessage message);
        Task<bool> SendEmailAsync(int queuedEmailId);
    }
}
