using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.QuanLyChung;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class VongDauService : IVongDauService
    {
        private readonly IRepository<VongDau> _VongDauRepository;
        public VongDauService(IRepository<VongDau> VongDauRepository)
        {
            _VongDauRepository = VongDauRepository;
        }
        public IQueryable<VongDau> GetVongDau(string keywords = null)
        {
            var query = _VongDauRepository.TableUntracked
                .Include(c => c.BaiThiDau)
               .Where(x => true);
            if (keywords.HasValue())
            {
                query = query
                  .Where(VongDau =>
                      true
                  );
            }
            return query;
        }
        public async Task<VongDau> GetVongDauById(int id)
        {
            return await _VongDauRepository.TableUntracked.Include(c => c.BaiThiDau).FirstOrDefaultAsync(c=> c.Id == id);
        }
        public async Task CreateVongDau(VongDau VongDau)
        {
            await _VongDauRepository.AddAsync(VongDau);
        }
        public async Task UpdateVongDau(VongDau VongDau)
        {
            await _VongDauRepository.UpdateAsync(VongDau);
        }
        public async Task DeleteVongDau(int id)
        {
            var VongDau = await _VongDauRepository.GetByIdAsync(id);
            await _VongDauRepository.DeleteAsync(VongDau);
        }

        public async Task StartVongDau(int id)
        {
            var VongDau = await _VongDauRepository.GetByIdAsync(id);
            VongDau.ThoiGianBatDau = DateTime.Now;
            await _VongDauRepository.UpdateAsync(VongDau);
        }

        public async Task EndVongDau(int id)
        {
            var VongDau = await _VongDauRepository.GetByIdAsync(id);
            VongDau.ThoiGianKetThuc = DateTime.Now;
            await _VongDauRepository.UpdateAsync(VongDau);
        }
    }
}
