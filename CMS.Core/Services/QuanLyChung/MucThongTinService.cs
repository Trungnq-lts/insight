using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class MucThongTinService : IMucThongTinService
    {
        private readonly IRepository<MucThongTin> _mucThongTinRepository;
        public MucThongTinService(IRepository<MucThongTin> mucThongTinRepository)
        {
            _mucThongTinRepository = mucThongTinRepository;
        }
        public IQueryable<MucThongTin> GetMucThongTin(string keywords)
        {
            var query = _mucThongTinRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                   .Where(mucThongTin =>
                       mucThongTin.TenMuc.Contains(keywords)
                   );
            }
            return query;
        }

        public async Task<MucThongTin> GetMucThongTinById(int id)
        {
            return await _mucThongTinRepository.GetByIdAsync(id);
        }
        public async Task CreateMucThongTin(MucThongTin mucThongTin)
        {
            await _mucThongTinRepository.AddAsync(mucThongTin);
        }
        public async Task UpdateMucThongTin(MucThongTin mucThongTin)
        {
            await _mucThongTinRepository.UpdateAsync(mucThongTin);
        }
        public async Task DeleteMucThongTin(int id)
        {
            var mucThongTin = await _mucThongTinRepository.GetByIdAsync(id);
            await _mucThongTinRepository.DeleteAsync(mucThongTin);
        }
    }
}