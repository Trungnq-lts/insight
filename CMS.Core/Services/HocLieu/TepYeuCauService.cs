using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class TepYeuCauService : ITepYeuCauService
    {
        private readonly IRepository<TepYeuCau> _tepYeuCauRepository;
        public TepYeuCauService(IRepository<TepYeuCau> tepYeuCauRepository)
        {
            _tepYeuCauRepository = tepYeuCauRepository;
        }
        public IQueryable<TepYeuCau> GetTepYeuCau(string keywords)
        {
            var query = _tepYeuCauRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {

            }
            return query;
        }

        public async Task<TepYeuCau> GetTepYeuCauById(int id)
        {
            return await _tepYeuCauRepository.GetByIdAsync(id);
        }
        public async Task CreateTepYeuCau(TepYeuCau tepYeuCau)
        {
            await _tepYeuCauRepository.AddAsync(tepYeuCau);
        }
        public async Task UpdateTepYeuCau(TepYeuCau tepYeuCau)
        {
            await _tepYeuCauRepository.UpdateAsync(tepYeuCau);
        }
        public async Task DeleteTepYeuCau(int id)
        {
            var tepYeuCau = await _tepYeuCauRepository.GetByIdAsync(id);
            await _tepYeuCauRepository.DeleteAsync(tepYeuCau);
        }
    }
}