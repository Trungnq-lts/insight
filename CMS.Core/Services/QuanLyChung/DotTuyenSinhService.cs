using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class DotTuyenSinhService : IDotTuyenSinhService
    {
        private readonly IRepository<DotTuyenSinh> _dotTuyenSinhRepository;
        public DotTuyenSinhService(IRepository<DotTuyenSinh> dotTuyenSinhRepository)
        {
            _dotTuyenSinhRepository = dotTuyenSinhRepository;
        }
        public IQueryable<DotTuyenSinh> GetDotTuyenSinh(string keywords)
        {
            var query = _dotTuyenSinhRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(dotTuyenSinh =>
                        dotTuyenSinh.TenDotTuyenSinh.Contains(keywords)
                    );
            }
            return query;
        }

        public async Task<DotTuyenSinh> GetDotTuyenSinhById(int id)
        {
            return await _dotTuyenSinhRepository.GetByIdAsync(id);
        }
        public async Task CreateDotTuyenSinh(DotTuyenSinh dotTuyenSinh)
        {
            await _dotTuyenSinhRepository.AddAsync(dotTuyenSinh);
        }
        public async Task UpdateDotTuyenSinh(DotTuyenSinh dotTuyenSinh)
        {
            await _dotTuyenSinhRepository.UpdateAsync(dotTuyenSinh);
        }
        public async Task DeleteDotTuyenSinh(int id)
        {
            var dotTuyenSinh = await _dotTuyenSinhRepository.GetByIdAsync(id);
            await _dotTuyenSinhRepository.DeleteAsync(dotTuyenSinh);
        }
    }
}