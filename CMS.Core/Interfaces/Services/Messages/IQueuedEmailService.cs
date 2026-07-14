using CMS.Core.Entities.Messages;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.Messages
{
    public partial interface IQueuedEmailService
    {
        /// <summary>
        /// Inserts a queued email
        /// </summary>
        /// <param name="queuedEmail">Queued email</param>
        void InsertQueuedEmail(QueuedEmail queuedEmail);

        /// <summary>
        /// Updates a queued email
        /// </summary>
        /// <param name="queuedEmail">Queued email</param>
        void UpdateQueuedEmail(QueuedEmail queuedEmail);

        /// <summary>
        /// Gets a queued email by identifier
        /// </summary>
        /// <param name="queuedEmailId">Queued email identifier</param>
        /// <returns>Queued email</returns>
        QueuedEmail GetQueuedEmailById(int queuedEmailId);
        /// <summary>
        /// Sends a queued email asynchronously.
        /// </summary>
        /// <param name="queuedEmail">Queued email</param>
        /// <returns>Whether the operation succeeded</returns>
        Task<bool> SendEmailAsync(QueuedEmail queuedEmail);

        /// <summary>
        /// Gets a queued email attachment by identifier
        /// </summary>
        /// <param name="id">Queued email attachment identifier</param>
        /// <returns>Queued email attachment</returns>
        QueuedEmailAttachment GetQueuedEmailAttachmentById(int id);

        /// <summary>
        /// Deleted a queued email attachment
        /// </summary>
        /// <param name="attachment">Queued email attachment</param>
        void DeleteQueuedEmailAttachment(QueuedEmailAttachment attachment);

        /// <summary>
        /// Load binary data of a queued email attachment
        /// </summary>
        /// <param name="attachment">Queued email attachment</param>
        /// <returns>Binary data if <c>attachment.StorageLocation</c> is <c>EmailAttachmentStorageLocation.Blob</c>, otherwise <c>null</c></returns>
        byte[] LoadQueuedEmailAttachmentBinary(QueuedEmailAttachment attachment);

        void EmailOpened(int queuedEmailId);
    }
}
