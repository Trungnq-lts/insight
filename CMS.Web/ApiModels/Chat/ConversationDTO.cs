using CMS.Core.Entities.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class ConversationDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Creator { get; set; }
        public DateTime CreatedTime { get; set; }
        public bool Deleted { get; set; }
        public DateTime? DeletedTime { get; set; }
        public string AccountDelete { get; set; }
        public int? TotalUnSeenChatMessages { get; set; }
        public string Name { get; set; }
        public string Account { get; set; }
        public string ProfilePicture { get; set; }
        public ChatMessageDTO LastChatMessage { get; set; }
        public IEnumerable<ChatMessageDTO> ChatMessages { get; set; }
        public IEnumerable<ParticipantDTO> Participants { get; set; }
        public static ConversationDTO FromEntity(Conversation item, string account, bool? includeEnties = true)
        {
            if (item == null)
                return null;
            return new ConversationDTO()
            {
                Id = item.Id,
                Title = item.Title,
                Creator = item.Creator,
                CreatedTime = item.CreatedTime,
                Deleted = item.Deleted,
                DeletedTime = item.DeletedTime,
                AccountDelete = item.AccountDelete,
                TotalUnSeenChatMessages = item.TotalUnSeenChatMessages,
                //Name = item.Participants?.Count() == 2 ? 
                //    item.Participants?.FirstOrDefault(x=>x.Account != account)?.HocVien?.HoTen: item.Participants?
                //    .Select(x=>x.HocVien.HoTen)
                //    .Aggregate((curr, next) =>
                //                      next + ", " + curr),
                //ProfilePicture = item.Participants?.Count() == 2 ?
                //    item.Participants.FirstOrDefault(x => x.Account != account).HocVien.LinkAnhCaNhan : "",
                LastChatMessage = ChatMessageDTO.FromEntity(item.LastChatMessage),
                ChatMessages = includeEnties.Value ? item.ChatMessages?.Select(ChatMessageDTO.FromEntity) : null,
                Participants = item.Participants?.Select(ParticipantDTO.FromEntity),
            };
        }
        public Conversation ToEntity()
        {
            return new Conversation()
            {
                Id = this.Id,
                Title = this.Title,
                Creator = this.Creator,
                CreatedTime = this.CreatedTime,
                Deleted = this.Deleted,
                DeletedTime = this.DeletedTime,
                AccountDelete = this.AccountDelete,
                ChatMessages = this.ChatMessages?.Select(x => x.ToEntity()),
                Participants = this.Participants?.Select(x => x.ToEntity()),
            };
        }
    }
}