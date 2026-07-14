using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities.VideoPlayer
{
    public class VideoPlayerVersion : BaseEntity, IActivatable
    {
        public string Version { get; set; }
        public DateTime ReleaseDate { get; set; }
        public bool IsActive { get; set; }
        public string DownloadLink { get; set; }
    }
}
