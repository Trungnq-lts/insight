using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class VideoBaiGiangService : IVideoBaiGiangService
    {
        private readonly IRepository<VideoBaiGiang> _videoBaiGiangRepository;
        private readonly IRepository<LinkVideoBaiGiang> _linkVideoBaiGiangRepository;
        public VideoBaiGiangService(IRepository<VideoBaiGiang> videoBaiGiangRepository,
            IRepository<LinkVideoBaiGiang> linkVideoBaiGiangRepository)
        {
            _videoBaiGiangRepository = videoBaiGiangRepository;
            _linkVideoBaiGiangRepository = linkVideoBaiGiangRepository;
        }
        public IQueryable<VideoBaiGiang> GetVideoBaiGiang(string keywords = null, HostVideo? defaultHostId = null)
        {
            var query = _videoBaiGiangRepository.TableUntracked
                .Include(x => x.LinkVideoBaiGiang)
                .Where(x => true);

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(videoBaiGiang =>
                        videoBaiGiang.TenVideo.Contains(keywords)
                    );
            }
            if (defaultHostId.HasValue)
            {
                query = query
                    .Where(videoBaiGiang =>
                        videoBaiGiang.DefaultHostId == defaultHostId
                    );
            }
            return query;
        }

        public async Task<VideoBaiGiang> GetVideoBaiGiangById(int id)
        {
            return await _videoBaiGiangRepository.TableUntracked
                .Include(x => x.LinkVideoBaiGiang).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task CreateVideoBaiGiang(VideoBaiGiang videoBaiGiang)
        {
            await _videoBaiGiangRepository.AddAsync(videoBaiGiang);
        }
        public async Task<ServiceResult> UpdateVideoBaiGiang(VideoBaiGiang videoBaiGiang)
        {
            var videoBaiGiangOld = _videoBaiGiangRepository.TableUntracked
                .Include(x => x.LinkVideoBaiGiang)
                .FirstOrDefault(x => x.Id == videoBaiGiang.Id);
            if (videoBaiGiangOld == null)
                return ServiceResult.Failed($"Id {videoBaiGiang.Id} is not exist.");
            if (!videoBaiGiangOld.LinkVideoBaiGiang.Any() && videoBaiGiang.LinkVideoBaiGiang != null)
            {
                foreach (var linkVideo in videoBaiGiang.LinkVideoBaiGiang)
                {
                    linkVideo.VideoBaiGiangId = videoBaiGiang.Id;
                    await _linkVideoBaiGiangRepository.AddAsync(linkVideo);
                }
            }
            else if (videoBaiGiang.LinkVideoBaiGiang == null)
            {
                await _linkVideoBaiGiangRepository.DeleteRangeAsync(videoBaiGiangOld.LinkVideoBaiGiang);
            }
            else
            {
                foreach (var linkVideo in videoBaiGiangOld.LinkVideoBaiGiang)
                {
                    var linkVideoUpdate = videoBaiGiang.LinkVideoBaiGiang.FirstOrDefault(x => x.Key == linkVideo.Key && x.HostId == linkVideo.HostId);
                    if (linkVideoUpdate != null)
                    {
                        linkVideo.Server = linkVideoUpdate.Server;
                        await _linkVideoBaiGiangRepository.UpdateAsync(linkVideo);
                    }
                    else
                    {
                        await _linkVideoBaiGiangRepository.DeleteAsync(linkVideo);
                    }
                }
                foreach (var linkVideo in videoBaiGiang.LinkVideoBaiGiang)
                {
                    var linkVideoNew = videoBaiGiangOld.LinkVideoBaiGiang.FirstOrDefault(x => x.Key == linkVideo.Key && x.HostId == linkVideo.HostId);
                    if (linkVideoNew == null)
                    {
                        linkVideo.VideoBaiGiangId = videoBaiGiang.Id;
                        await _linkVideoBaiGiangRepository.AddAsync(linkVideo);
                    }
                }
            }
            videoBaiGiang.LinkVideoBaiGiang = null;
            await _videoBaiGiangRepository.UpdateAsync(videoBaiGiang);
            return ServiceResult.Success;
        }
        public async Task DeleteVideoBaiGiang(int id)
        {
            var videoBaiGiang = await _videoBaiGiangRepository.TableUntracked
                .FirstOrDefaultAsync(x => x.Id == id);
            await _videoBaiGiangRepository.DeleteAsync(videoBaiGiang);
        }
    }
}