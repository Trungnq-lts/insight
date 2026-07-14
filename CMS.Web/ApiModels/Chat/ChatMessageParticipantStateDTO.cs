using CMS.Core.Entities.Chat;
using System;
namespace CMS.Web.ApiModels
{
    public class ChatMessageParticipantStateDTO
    {
        public int Id { get; set; }
        public int ChatMessageId { get; set; }
        public bool Seen { get; set; }
        public DateTime? SeenTime { get; set; }
        public int ParticipantId { get; set; }
        public ChatMessageDTO ChatMessage { get; set; }
        public ParticipantDTO Participant { get; set; }
        public static ChatMessageParticipantStateDTO FromEntity(ChatMessageParticipantState item)
        {
            return new ChatMessageParticipantStateDTO()
            {
                Id = item.Id,
                ChatMessageId = item.ChatMessageId,
                Seen = item.Seen,
                SeenTime = item.SeenTime,
                ParticipantId = item.ParticipantId,
                // ChatMessage = item.ChatMessage != null? ChatMessageDTO.FromEntity(item.ChatMessage) : null,
                // Participant = item.Participant != null? ParticipantDTO.FromEntity(item.Participant) : null,
            };
        }
        public ChatMessageParticipantState ToEntity()
        {
            return new ChatMessageParticipantState()
            {
                Id = this.Id,
                ChatMessageId = this.ChatMessageId,
                Seen = this.Seen,
                SeenTime = this.SeenTime,
                ParticipantId = this.ParticipantId,
                ChatMessage = this.ChatMessage?.ToEntity(),
                Participant = this.Participant?.ToEntity(),
            };
        }
    }
}