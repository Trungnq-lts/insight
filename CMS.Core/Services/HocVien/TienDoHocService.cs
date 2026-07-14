using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class TienDoHocService : ITienDoHocService
    {
        private readonly IRepository<TienDoHoc> _tienDoHocRepository;
        public TienDoHocService(IRepository<TienDoHoc> tienDoHocRepository)
        {
            _tienDoHocRepository = tienDoHocRepository;
        }
        public IQueryable<TienDoHoc> GetTienDoHoc(string keywords)
        {
            var query = _tienDoHocRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {

            }
            return query;
        }

        public async Task<TienDoHoc> GetTienDoHocById(int id)
        {
            return await _tienDoHocRepository.GetByIdAsync(id);
        }
        public async Task CreateTienDoHoc(TienDoHoc tienDoHoc)
        {
            await _tienDoHocRepository.AddAsync(tienDoHoc);
        }
        public async Task UpdateTienDoHoc(TienDoHoc tienDoHoc)
        {
            if (tienDoHoc.ThoiGianGioiHan.HasValue)
            {
                tienDoHoc.ThoiGianGioiHan = tienDoHoc.ThoiGianGioiHan.Value.ToLocalTime();
                tienDoHoc.SoLanDaGiaHan = tienDoHoc.SoLanDaGiaHan != null ? tienDoHoc.SoLanDaGiaHan + 1 : 1;
            }
            await _tienDoHocRepository.UpdateAsync(tienDoHoc);
        }
        public async Task DeleteTienDoHoc(int id)
        {
            var tienDoHoc = await _tienDoHocRepository.GetByIdAsync(id);
            await _tienDoHocRepository.DeleteAsync(tienDoHoc);
        }
    }
}