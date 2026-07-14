using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.QuanLyChung;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class GiaiDauService : IGiaiDauService
    {
        private readonly IRepository<GiaiDau> _GiaiDauRepository;
        public GiaiDauService(IRepository<GiaiDau> GiaiDauRepository)
        {
            _GiaiDauRepository = GiaiDauRepository;
        }
        public IQueryable<GiaiDau> GetGiaiDau(
            string keywords = null,
            int? theThucThiDauId = null,
            int? soVong = null,
            int? gioiHanDoiThu =  null, 
            int? gioiHanElo = null,
            int? ngonNguDauId = null)
        {
            var query = _GiaiDauRepository.TableUntracked
                .Include(c => c.NgonNguDau)
                .Where(x => true);
            if (keywords.HasValue())
            {
                query = query
                  .Where(GiaiDau =>
                      GiaiDau.TenGiaiDau.ToLower().Contains(keywords)
                  );
            }
            if (theThucThiDauId.HasValue)
            {
                query = query.Where(x => x.TheThucThiDauID == theThucThiDauId);
            }
            if (soVong.HasValue)
            {
                query = query.Where(x => x.SoVong == soVong);
            }
            if (gioiHanDoiThu.HasValue)
            {
                query = query.Where(x => x.GioiHanSoDoiThu == gioiHanDoiThu);
            }
            if (gioiHanElo.HasValue)
            {
                query = query.Where(x => x.GioiHanElo == gioiHanElo);
            }
            if (ngonNguDauId.HasValue)
            {
                query = query.Where(x => x.NgonNguDau.Any(y => y.Id == ngonNguDauId));
            }
            return query;
        }
        public async Task<GiaiDau> GetGiaiDauById(int id)
        {
            return await _GiaiDauRepository.TableUntracked.Include(c => c.NgonNguDau).FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task CreateGiaiDau(GiaiDau GiaiDau)
        {
            await _GiaiDauRepository.AddAsync(GiaiDau);
        }
        public async Task UpdateGiaiDau(GiaiDau GiaiDau)
        {
            await _GiaiDauRepository.UpdateAsync(GiaiDau);
        }
        public async Task DeleteGiaiDau(int id)
        {
            var GiaiDau = await _GiaiDauRepository.GetByIdAsync(id);
            await _GiaiDauRepository.DeleteAsync(GiaiDau);
        }

        public async Task<GiaiDau> KetQuaGiaiDau(int id)
        {
            var giaiDau = await _GiaiDauRepository.TableUntracked
                .Include(c => c.VongDau)
                .ThenInclude(c => c.BaiThiDau)
                .ThenInclude(c => c.BaiLam)
                .ThenInclude(c => c.DoiThu)
                .ThenInclude(c => c.DangKyThiDau)
                .FirstOrDefaultAsync(c => c.Id == id);
            return giaiDau;
        }
    }
}
