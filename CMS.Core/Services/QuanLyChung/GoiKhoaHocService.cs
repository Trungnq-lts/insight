using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class GoiKhoaHocService : IGoiKhoaHocService
    {
        private readonly IRepository<GoiKhoaHoc> _goiKhoaHocRepository;
        public GoiKhoaHocService(IRepository<GoiKhoaHoc> goiKhoaHocRepository)
        {
            _goiKhoaHocRepository = goiKhoaHocRepository;
        }
        public IQueryable<GoiKhoaHoc> GetGoiKhoaHoc(int khoaHocId)
        {
            var query = _goiKhoaHocRepository.TableUntracked
                                             .Include(x => x.GoiChuongTrinh)
                                             .Where(x => x.KhoaHocId == khoaHocId)
                                             .OrderBy(x => x.ThuTu)
                                             .AsNoTracking();

            return query;
        }

        public async Task<GoiKhoaHoc> GetGoiKhoaHocById(int id)
        {
            return await _goiKhoaHocRepository.GetByIdAsync(id);
        }
        public async Task CreateGoiKhoaHoc(GoiKhoaHoc goiKhoaHoc)
        {
            await _goiKhoaHocRepository.AddAsync(goiKhoaHoc);
        }
        public async Task UpdateGoiKhoaHoc(GoiKhoaHoc goiKhoaHoc)
        {
            await _goiKhoaHocRepository.UpdateAsync(goiKhoaHoc);
        }
        public async Task DeleteGoiKhoaHoc(int id)
        {
            var goiKhoaHoc = await _goiKhoaHocRepository.GetByIdAsync(id);
            await _goiKhoaHocRepository.DeleteAsync(goiKhoaHoc);
        }
    }
}