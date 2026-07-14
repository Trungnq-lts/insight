using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class LopHocService : ILopHocService
    {
        private readonly IRepository<LopHoc> _lopHocRepository;
        public LopHocService(IRepository<LopHoc> lopHocRepository)
        {
            _lopHocRepository = lopHocRepository;
        }
        public IQueryable<LopHoc> GetLopHoc(string keywords)
        {
            var query = _lopHocRepository.TableUntracked.Include(x => x.TroGiang).AsQueryable();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(lopHoc =>
                        lopHoc.TenLopHoc.Contains(keywords)
                    );
            }
            return query;
        }

        public async Task<LopHoc> GetLopHocById(int id)
        {
            return await _lopHocRepository.GetByIdAsync(id);
        }
        public async Task CreateLopHoc(LopHoc lopHoc)
        {
            await _lopHocRepository.AddAsync(lopHoc);
        }
        public async Task UpdateLopHoc(LopHoc lopHoc)
        {
            await _lopHocRepository.UpdateAsync(lopHoc);
        }
        public async Task DeleteLopHoc(int id)
        {
            var lopHoc = await _lopHocRepository.GetByIdAsync(id);
            await _lopHocRepository.DeleteAsync(lopHoc);
        }
    }
}