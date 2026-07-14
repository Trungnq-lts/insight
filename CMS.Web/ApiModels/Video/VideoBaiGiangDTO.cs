using CMS.Core.Entities;
using CMS.Core.Enums;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class VideoBaiGiangDTO
    {
        public int Id { get; set; }
        public string TenVideo { get; set; }
        public int ThoiLuong { get; set; }
        public HostVideo? DefaultHostId { get; set; }
        public virtual ICollection<LinkVideoBaiGiangDTO> LinkVideoBaiGiang { get; set; }
        public static VideoBaiGiangDTO FromEntity(VideoBaiGiang item)
        {
            return new VideoBaiGiangDTO()
            {
                Id = item.Id,
                TenVideo = item.TenVideo,
                ThoiLuong = item.ThoiLuong,
                DefaultHostId = item.DefaultHostId,
                LinkVideoBaiGiang = item.LinkVideoBaiGiang?.Select(LinkVideoBaiGiangDTO.FromEntity).ToList()
            };
        }
        public VideoBaiGiang ToEntity()
        {
            return new VideoBaiGiang()
            {
                Id = this.Id,
                TenVideo = this.TenVideo,
                ThoiLuong = this.ThoiLuong,
                DefaultHostId = this.DefaultHostId,
                LinkVideoBaiGiang = this.LinkVideoBaiGiang?.Select(x => x.ToEntity()).ToList()
            };
        }
    }
}