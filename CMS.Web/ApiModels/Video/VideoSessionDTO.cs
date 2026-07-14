using CMS.Core.Entities.VideoPlayer;
using System;
namespace CMS.Web.ApiModels
{
    public class VideoSessionDTO
    {
        public int Id { get; set; }
        public int VideoBaiGiangId { get; set; }
        public int ChiTietMonHocId { get; set; }
        public Guid Guid { get; set; }
        public int HocVienId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime ExpireTime { get; set; }
        public VideoBaiGiangDTO VideoBaiGiang { get; set; }
        public ChiTietMonHocDTO ChiTietMonHoc { get; set; }
        public static VideoSessionDTO FromEntity(VideoSession item)
        {
            return new VideoSessionDTO()
            {
                Id = item.Id,
                VideoBaiGiangId = item.VideoBaiGiangId,
                ChiTietMonHocId = item.ChiTietMonHocId,
                Guid = item.Guid,
                HocVienId = item.HocVienId,
                StartTime = item.StartTime,
                CreatedTime = item.CreatedTime,
                ExpireTime = item.ExpireTime,
                VideoBaiGiang = item.VideoBaiGiang != null ? VideoBaiGiangDTO.FromEntity(item.VideoBaiGiang) : null,
                ChiTietMonHoc = item.ChiTietMonHoc != null ? ChiTietMonHocDTO.FromEntity(item.ChiTietMonHoc) : null,
            };
        }
        public VideoSession ToEntity()
        {
            return new VideoSession()
            {
                Id = this.Id,
                VideoBaiGiangId = this.VideoBaiGiangId,
                ChiTietMonHocId = this.ChiTietMonHocId,
                Guid = this.Guid,
                HocVienId = this.HocVienId,
                StartTime = this.StartTime,
                CreatedTime = this.CreatedTime,
                ExpireTime = this.ExpireTime,
                VideoBaiGiang = this.VideoBaiGiang?.ToEntity(),
                ChiTietMonHoc = this.ChiTietMonHoc?.ToEntity(),
            };
        }
    }
}