using CMS.Core.Entities;
using CMS.Core.Entities.VideoPlayer;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IVideoPlayerService
    {
        public Task<VideoSession> CreatePlayVideoSession(int hocVienId, int chiTietMonHocId, int videoBaiGiangId, int? troGiangId = null);
        public Task<VideoBaiGiang> PlayVideo(Guid guid);
        public Task<VideoBaiGiang> GetVideoSession(Guid guid);
        public Task<PlexAccount> GetPlexAccountDefault();
        public Task UpdatePlexAccount(PlexAccount plexAccount);
        public IQueryable<BlackApp> GetBlackApps();
        public IQueryable<VideoPlayerVersion> GetVideoPlayerVersions();
    }
}