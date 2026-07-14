using CMS.Core.Entities.VideoPlayer;
using System;
namespace CMS.Web.ApiModels
{
    public class VideoPlayerVersionDTO
    {
        public int Id { get; set; }
        public string Version { get; set; }
        public DateTime ReleaseDate { get; set; }
        public bool IsActive { get; set; }
        public string DownloadLink { get; set; }
        public static VideoPlayerVersionDTO FromEntity(VideoPlayerVersion item)
        {
            return new VideoPlayerVersionDTO()
            {
                Id = item.Id,
                Version = item.Version,
                ReleaseDate = item.ReleaseDate,
                IsActive = item.IsActive,
                DownloadLink = item.DownloadLink,
            };
        }
        public VideoPlayerVersion ToEntity()
        {
            return new VideoPlayerVersion()
            {
                Id = this.Id,
                Version = this.Version,
                ReleaseDate = this.ReleaseDate,
                IsActive = this.IsActive,
                DownloadLink = this.DownloadLink,
            };
        }
    }
}