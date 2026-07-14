using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class TuongTacService : ITuongTacService
    {
        private readonly IRepository<TuongTac> _tuongTacRepository;
        public TuongTacService(IRepository<TuongTac> tuongTacRepository)
        {
            _tuongTacRepository = tuongTacRepository;
        }
        public IQueryable<TuongTac> GetTuongTacByThongTinId(int thongTinId)
        {
            var query = _tuongTacRepository.TableUntracked
                                          .Include(x => x.HocVien)
                                          .OrderBy(x => x.ThoiGianTao)
                                          .Where(x => !x.isDelete && x.ThongTinId == thongTinId)
                                          .AsNoTracking();
            return query;
        }
        public async Task<TuongTac> GetTuongTacById(int id)
        {
            return await _tuongTacRepository.GetByIdAsync(id);
        }
        public async Task<TuongTac> CreateTuongTac(TuongTac tuongTac, int? hocVienId = null)
        {
            tuongTac.HocVienId = hocVienId;
            tuongTac.ThoiGianTao = DateTime.Now;
            tuongTac.ThoiGianCapNhat = DateTime.Now;
            tuongTac.isDelete = false;
            await _tuongTacRepository.AddAsync(tuongTac);
            tuongTac = _tuongTacRepository.TableUntracked.Include(x => x.HocVien)
                .FirstOrDefault(x => x.Id == tuongTac.Id);
            return tuongTac;
        }

        public async Task UpdateTuongTac(TuongTac tuongTac)
        {
            tuongTac.ThoiGianCapNhat = DateTime.Now;
            await _tuongTacRepository.UpdateAsync(tuongTac);
        }

        public async Task DeleteTuongTac(int id)
        {
            var tuongTac = await _tuongTacRepository.GetByIdAsync(id);
            tuongTac.isDelete = true;
            await _tuongTacRepository.UpdateAsync(tuongTac);
        }


    }
}
