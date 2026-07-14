using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class CamXucBinhLuanMXHService : ICamXucBinhLuanMXHService
    {
        private readonly IRepository<CamXucBinhLuanMXH> _camXucBinhLuanMXHRepository;
        public CamXucBinhLuanMXHService(IRepository<CamXucBinhLuanMXH> camXucBinhLuanMXHRepository)
        {
            _camXucBinhLuanMXHRepository = camXucBinhLuanMXHRepository;
        }
        public IQueryable<CamXucBinhLuanMXH> GetCamXucBinhLuanMXH(string keywords)
        {
            var query = _camXucBinhLuanMXHRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {

            }
            return query;
        }

        public async Task<CamXucBinhLuanMXH> GetCamXucBinhLuanMXHById(int id)
        {
            return await _camXucBinhLuanMXHRepository.GetByIdAsync(id);
        }
        public async Task CreateCamXucBinhLuanMXH(CamXucBinhLuanMXH camXucBinhLuanMXH)
        {
            await _camXucBinhLuanMXHRepository.AddAsync(camXucBinhLuanMXH);
        }
        public async Task UpdateCamXucBinhLuanMXH(CamXucBinhLuanMXH camXucBinhLuanMXH)
        {
            await _camXucBinhLuanMXHRepository.UpdateAsync(camXucBinhLuanMXH);
        }
        public async Task DeleteCamXucBinhLuanMXH(int id)
        {
            var camXucBinhLuanMXH = await _camXucBinhLuanMXHRepository.GetByIdAsync(id);
            await _camXucBinhLuanMXHRepository.DeleteAsync(camXucBinhLuanMXH);
        }
    }
}