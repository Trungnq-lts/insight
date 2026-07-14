using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class GoiChuongTrinhService : IGoiChuongTrinhService
    {
        private readonly IRepository<GoiChuongTrinh> _goiChuongTrinhRepository;
        public GoiChuongTrinhService(IRepository<GoiChuongTrinh> goiChuongTrinhRepository)
        {
            _goiChuongTrinhRepository = goiChuongTrinhRepository;
        }
        public IQueryable<GoiChuongTrinh> GetGoiChuongTrinh(string keywords)
        {
            var query = _goiChuongTrinhRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(goiChuongTrinh =>
                        goiChuongTrinh.TenGoiChuongTrinh.Contains(keywords)
                    );
            }
            return query;
        }

        public async Task<GoiChuongTrinh> GetGoiChuongTrinhById(int id)
        {
            return await _goiChuongTrinhRepository.GetByIdAsync(id);
        }
        public async Task CreateGoiChuongTrinh(GoiChuongTrinh goiChuongTrinh)
        {
            await _goiChuongTrinhRepository.AddAsync(goiChuongTrinh);
        }
        public async Task UpdateGoiChuongTrinh(GoiChuongTrinh goiChuongTrinh)
        {
            await _goiChuongTrinhRepository.UpdateAsync(goiChuongTrinh);
        }
        public async Task DeleteGoiChuongTrinh(int id)
        {
            var goiChuongTrinh = await _goiChuongTrinhRepository.GetByIdAsync(id);
            await _goiChuongTrinhRepository.DeleteAsync(goiChuongTrinh);
        }
    }
}