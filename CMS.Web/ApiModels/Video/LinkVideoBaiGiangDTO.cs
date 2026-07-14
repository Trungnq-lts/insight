using CMS.Core.Entities;
using CMS.Core.Enums;
namespace CMS.Web.ApiModels
{
    public class LinkVideoBaiGiangDTO
    {
        public int Id { get; set; }
        public int VideoBaiGiangId { get; set; }
        public string Key { get; set; }
        public HostVideo HostId { get; set; }
        public string Server { get; set; }
        public static LinkVideoBaiGiangDTO FromEntity(LinkVideoBaiGiang item)
        {
            return new LinkVideoBaiGiangDTO()
            {
                Id = item.Id,
                Key = item.Key,
                VideoBaiGiangId = item.VideoBaiGiangId,
                HostId = item.HostId,
                Server = item.Server
            };
        }
        public LinkVideoBaiGiang ToEntity()
        {
            return new LinkVideoBaiGiang()
            {
                Id = this.Id,
                Key = this.Key,
                VideoBaiGiangId = this.VideoBaiGiangId,
                HostId = this.HostId,
                Server = this.Server
            };
        }
    }
}