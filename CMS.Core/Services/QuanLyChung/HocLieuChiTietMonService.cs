using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class HocLieuChiTietMonService : IHocLieuChiTietMonService
    {
        private readonly IRepository<HocLieuChiTietMon> _hocLieuChiTietMonRepository;
        public HocLieuChiTietMonService(IRepository<HocLieuChiTietMon> hocLieuChiTietMonRepository)
        {
            _hocLieuChiTietMonRepository = hocLieuChiTietMonRepository;
        }
        public IQueryable<HocLieuChiTietMon> GetHocLieuChiTietMon(string keywords, int? chiTietMonId = null)
        {
            var query = _hocLieuChiTietMonRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(x => x.LoaiHocLieu.TenLoai.Contains(keywords));
            }
            if (chiTietMonId.HasValue)
                query = query.Where(x => x.ChiTietMonHocId == chiTietMonId);
            return query;
        }

        public async Task<HocLieuChiTietMon> GetHocLieuChiTietMonById(int id)
        {
            return await _hocLieuChiTietMonRepository.GetByIdAsync(id);
        }
        public async Task CreateHocLieuChiTietMon(HocLieuChiTietMon hocLieuChiTietMon)
        {
            await _hocLieuChiTietMonRepository.AddAsync(hocLieuChiTietMon);
        }
        public async Task UpdateHocLieuChiTietMon(HocLieuChiTietMon hocLieuChiTietMon)
        {
            await _hocLieuChiTietMonRepository.UpdateAsync(hocLieuChiTietMon);
        }
        public async Task DeleteHocLieuChiTietMon(int id)
        {
            var hocLieuChiTietMon = await _hocLieuChiTietMonRepository.GetByIdAsync(id);
            await _hocLieuChiTietMonRepository.DeleteAsync(hocLieuChiTietMon);
        }
    }
}