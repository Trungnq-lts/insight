using CMS.Core.Entities.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class ParticipantDTO
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public string Account { get; set; }
        public DateTime CreatedTime { get; set; }
        public bool IsCreator { get; set; }
        public string Name { get; set; }
        public string ProfilePicture { get; set; }
        public ConversationDTO Conversations { get; set; }
        public IEnumerable<ChatMessageParticipantStateDTO> ChatMessageParticipantStates { get; set; }
        public static ParticipantDTO FromEntity(Participant item)
        {
            return new ParticipantDTO()
            {
                Id = item.Id,
                ConversationId = item.ConversationId,
                Account = item.Account,
                CreatedTime = item.CreatedTime,
                IsCreator = item.IsCreator,
                Name = item.HocVien?.HoTen,
                ProfilePicture = item.HocVien?.LinkAnhCaNhan
                //Conversations = item.Conversations != null? ConversationDTO.FromEntity(item.Conversations) : null,
                //ChatMessageParticipantStates = item.ChatMessageParticipantStates?.Select(ChatMessageParticipantStateDTO.FromEntity),
            };
        }
        public Participant ToEntity()
        {
            return new Participant()
            {
                Id = this.Id,
                ConversationId = this.ConversationId,
                Account = this.Account,
                CreatedTime = this.CreatedTime,
                IsCreator = this.IsCreator,
                Conversations = this.Conversations?.ToEntity(),
                ChatMessageParticipantStates = this.ChatMessageParticipantStates?.Select(x => x.ToEntity()),
            };
        }
    }
}