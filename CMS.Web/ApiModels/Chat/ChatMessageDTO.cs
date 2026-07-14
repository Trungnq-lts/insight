using CMS.Core.Entities.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class ChatMessageDTO
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public string Content { get; set; }
        public string Photo { get; set; }
        public string File { get; set; }
        public int CreatorId { get; set; }
        public DateTime CreatedTime { get; set; }
        public bool Deleted { get; set; }
        public DateTime? DeletedTime { get; set; }
        public string AccountDelete { get; set; }
        public ParticipantDTO Creator { get; set; }
        public ConversationDTO Conversations { get; set; }
        public IEnumerable<ChatMessageParticipantStateDTO> ChatMessageParticipantStates { get; set; }
        public static ChatMessageDTO FromEntity(ChatMessage item)
        {
            if (item == null)
                return null;
            return new ChatMessageDTO()
            {
                Id = item.Id,
                ConversationId = item.ConversationId,
                Content = item.Content,
                CreatorId = item.CreatorId,
                CreatedTime = item.CreatedTime,
                Deleted = item.Deleted,
                DeletedTime = item.DeletedTime,
                AccountDelete = item.AccountDelete,
                File = item.File,
                Photo = item.Photo,
                Creator = item.Creator != null ? ParticipantDTO.FromEntity(item.Creator) : null,
                //Conversations = item.Conversations != null? ConversationDTO.FromEntity(item.Conversations) : null,
                ChatMessageParticipantStates = item.ChatMessageParticipantStates?.Select(ChatMessageParticipantStateDTO.FromEntity),
            };
        }
        public ChatMessage ToEntity()
        {
            return new ChatMessage()
            {
                Id = this.Id,
                ConversationId = this.ConversationId,
                Content = this.Content,
                File = this.File,
                Photo = this.Photo,
                CreatorId = this.CreatorId,
                CreatedTime = this.CreatedTime,
                Deleted = this.Deleted,
                DeletedTime = this.DeletedTime,
                AccountDelete = this.AccountDelete,
                Creator = this.Creator?.ToEntity(),
                Conversations = this.Conversations?.ToEntity(),
                ChatMessageParticipantStates = this.ChatMessageParticipantStates?.Select(x => x.ToEntity()),
            };
        }
    }
}