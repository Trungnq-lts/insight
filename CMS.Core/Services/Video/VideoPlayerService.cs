using CMS.Core.Entities;
using CMS.Core.Entities.VideoPlayer;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class VideoPlayerService : IVideoPlayerService
    {
        private readonly IRepository<BlackApp> _blackAppRepository;
        private readonly IRepository<PlexAccount> _plexAccountRepository;
        private readonly IRepository<VideoPlayerVersion> _videoPlayerVersionRepository;
        private readonly IRepository<VideoSession> _videoSessionRepository;
        private readonly IRepository<VideoBaiGiang> _videoBaiGiangRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<ChiTietMonHoc> _chiTietMonHocRepository;
        private readonly IRepository<TienDoHoc> _tienDoHocRepository;
        public VideoPlayerService(
            IRepository<BlackApp> blackAppRepository,
            IRepository<PlexAccount> plexAccountRepository,
            IRepository<VideoPlayerVersion> videoPlayerVersionRepository,
            IRepository<VideoSession> videoSessionRepository,
            IRepository<VideoBaiGiang> videoBaiGiangRepository,
            IRepository<HocVien> hocVienRepository,
            IRepository<ChiTietMonHoc> chiTietMonHocRepository,
            IRepository<TienDoHoc> tienDoHocRepository)
        {
            _blackAppRepository = blackAppRepository;
            _plexAccountRepository = plexAccountRepository;
            _videoPlayerVersionRepository = videoPlayerVersionRepository;
            _videoSessionRepository = videoSessionRepository;
            _videoBaiGiangRepository = videoBaiGiangRepository;
            _hocVienRepository = hocVienRepository;
            _chiTietMonHocRepository = chiTietMonHocRepository;
            _tienDoHocRepository = tienDoHocRepository;
        }

        public async Task<VideoSession> CreatePlayVideoSession(int hocVienId, int chiTietMonHocId, int videoBaiGiangId, int? troGiangId = null)
        {
            var chiTietMonHoc = await _chiTietMonHocRepository.TableUntracked
                                                              .FirstOrDefaultAsync(x => x.Id == chiTietMonHocId);
            if (chiTietMonHoc == null)
                return null;
            var videoBaiGiang = await _videoBaiGiangRepository.TableUntracked
                                                              .FirstOrDefaultAsync(x => x.Id == videoBaiGiangId);
            if (videoBaiGiang == null)
                return null;
            if (!await checkQuyenxemVideo(hocVienId, chiTietMonHoc.MonHocId))
                return null;
            var videoSessionExisted = await _videoSessionRepository.TableUntracked
                .Where(x => x.HocVienId == hocVienId && x.VideoBaiGiangId == videoBaiGiangId
                    && x.ExpireTime > DateTime.Now)
                .FirstOrDefaultAsync();
            if (videoSessionExisted != null)
                return videoSessionExisted;
            var videoSession = new VideoSession
            {
                HocVienId = hocVienId,
                TroGiangId = troGiangId,
                ChiTietMonHocId = chiTietMonHocId,
                CreatedTime = DateTime.Now,
                ExpireTime = DateTime.Now.AddMinutes(10),
                VideoBaiGiangId = videoBaiGiangId,
                Guid = Guid.NewGuid()
            };
            await _videoSessionRepository.AddAsync(videoSession);
            return videoSession;
        }

        public IQueryable<BlackApp> GetBlackApps()
        {
            return _blackAppRepository.TableUntracked;
        }

        public async Task<PlexAccount> GetPlexAccountDefault()
        {
            return await _plexAccountRepository.TableUntracked.FirstOrDefaultAsync(x => x.IsDefault);
        }

        public async Task UpdatePlexAccount(PlexAccount plexAccount)
        {
            await _plexAccountRepository.UpdateAsync(plexAccount);
        }

        public IQueryable<VideoPlayerVersion> GetVideoPlayerVersions()
        {
            return _videoPlayerVersionRepository.TableUntracked;
        }

        public async Task<VideoBaiGiang> PlayVideo(Guid guid)
        {
            var videoSession = await _videoSessionRepository.TableUntracked
                .Include(x => x.VideoBaiGiang)
                .ThenInclude(x => x.LinkVideoBaiGiang)
                .Where(x => x.ExpireTime > DateTime.Now && x.Guid == guid)
                .FirstOrDefaultAsync();
            if (videoSession == null)
                return null;
            videoSession.StartTime = DateTime.Now;
            await _videoSessionRepository.UpdateAsync(videoSession);
            return videoSession.VideoBaiGiang;
        }
        public async Task<VideoBaiGiang> GetVideoSession(Guid guid)
        {
            var videoSession = await _videoSessionRepository.TableUntracked
                .Include(x => x.VideoBaiGiang)
                .Where(x => x.ExpireTime > DateTime.Now && x.Guid == guid)
                .FirstOrDefaultAsync();
            if (videoSession == null)
                return null;
            return videoSession.VideoBaiGiang;
        }

        private async Task<bool> checkQuyenxemVideo(int hocVienId, int monHocId)
        {
            return await _tienDoHocRepository.TableUntracked
                .AnyAsync(x => x.MonHienTaiId == monHocId && x.HocVienId == hocVienId); ;
        }
    }
}