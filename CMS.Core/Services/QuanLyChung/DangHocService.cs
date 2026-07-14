using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class DangHocService : IDangHocService
    {
        private readonly IRepository<DangHoc> _dangHocRepository;
        public DangHocService(IRepository<DangHoc> dangHocRepository)
        {
            _dangHocRepository = dangHocRepository;
        }
        public IQueryable<DangHoc> GetDangHoc(string keywords)
        {
            var query = _dangHocRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(dangHoc =>
                        dangHoc.TenDangHoc.Contains(keywords)
                    );
            }
            return query;
        }

        public async Task<DangHoc> GetDangHocById(int id)
        {
            return await _dangHocRepository.GetByIdAsync(id);
        }
        public async Task CreateDangHoc(DangHoc dangHoc)
        {
            await _dangHocRepository.AddAsync(dangHoc);
        }
        public async Task UpdateDangHoc(DangHoc dangHoc)
        {
            await _dangHocRepository.UpdateAsync(dangHoc);
        }
        public async Task DeleteDangHoc(int id)
        {
            var dangHoc = await _dangHocRepository.GetByIdAsync(id);
            await _dangHocRepository.DeleteAsync(dangHoc);
        }
    }
}