using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class LichHocService : ILichHocService
    {
        private readonly IRepository<LichHoc> _lichHocRepository;
        public LichHocService(IRepository<LichHoc> lichHocRepository)
        {
            _lichHocRepository = lichHocRepository;
        }
        public IQueryable<LichHoc> GetLichHoc(string keywords = null, int? hocVienId = null)
        {
            var query = _lichHocRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
            }
            if (hocVienId.HasValue && hocVienId != 0)
            {
                query = query.Where(x => x.HocVienId == hocVienId
                                      && x.IsActive == true);
            }
            return query;
        }

        public async Task<LichHoc> GetLichHocById(int id)
        {
            return await _lichHocRepository.GetByIdAsync(id);
        }
        public async Task CreateLichHoc(LichHoc lichHoc)
        {
            await _lichHocRepository.AddAsync(lichHoc);
        }
        public async Task UpdateLichHoc(LichHoc lichHoc)
        {
            await _lichHocRepository.UpdateAsync(lichHoc);
        }
        public async Task DeleteLichHoc(int id)
        {
            var lichHoc = await _lichHocRepository.GetByIdAsync(id);
            await _lichHocRepository.DeleteAsync(lichHoc);
        }

    }
}