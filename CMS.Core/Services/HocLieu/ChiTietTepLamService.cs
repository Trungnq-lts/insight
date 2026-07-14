using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class ChiTietTepLamService : IChiTietTepLamService
    {
        private readonly IRepository<ChiTietTepLam> _chiTietTepLamRepository;
        public ChiTietTepLamService(IRepository<ChiTietTepLam> chiTietTepLamRepository)
        {
            _chiTietTepLamRepository = chiTietTepLamRepository;
        }
        public IQueryable<ChiTietTepLam> GetChiTietTepLam(string keywords)
        {
            var query = _chiTietTepLamRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {

            }
            return query;
        }

        public async Task<ChiTietTepLam> GetChiTietTepLamById(int id)
        {
            return await _chiTietTepLamRepository.GetByIdAsync(id);
        }
        public async Task CreateChiTietTepLam(ChiTietTepLam chiTietTepLam)
        {
            await _chiTietTepLamRepository.AddAsync(chiTietTepLam);
        }
        public async Task UpdateChiTietTepLam(ChiTietTepLam chiTietTepLam)
        {
            await _chiTietTepLamRepository.UpdateAsync(chiTietTepLam);
        }
        public async Task DeleteChiTietTepLam(int id)
        {
            var chiTietTepLam = await _chiTietTepLamRepository.GetByIdAsync(id);
            await _chiTietTepLamRepository.DeleteAsync(chiTietTepLam);
        }
    }
}