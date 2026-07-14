using CMS.Core.Entities;
using CMS.Core.Entities.ThiDau;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.QuanLyChung;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Services.QuanLyChung
{
    public class CapDoBaiDauService : ICapDoBaiDauService
    {
        private readonly IRepository<CapDoBaiDau> _capDoBaiDauRepository;
        public CapDoBaiDauService(IRepository<CapDoBaiDau> capDoBaiDauRepository)
        {
            _capDoBaiDauRepository = capDoBaiDauRepository;
        }
        public async Task CreateCapDoBaiDau(CapDoBaiDau capDoBaiDau)
        {
            await _capDoBaiDauRepository.AddAsync(capDoBaiDau);
        }

        public async Task DeleteCapDoBaiDau(int id)
        {
            CapDoBaiDau capDoBaiDau = await _capDoBaiDauRepository.GetByIdAsync(id);
            if (capDoBaiDau != null)
            {
                await _capDoBaiDauRepository.DeleteAsync(capDoBaiDau);
            }
        }

        public IQueryable<CapDoBaiDau> GetCapDoBaiDau(string keywords)
        {
            var query = _capDoBaiDauRepository.TableUntracked;
            
            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(x => x.TenDoKho.ToLower().Contains(keywords.ToLower()));
            }
            return query;
        }

        public async Task<CapDoBaiDau> GetCapDoBaiDauById(int id)
        {
            return await _capDoBaiDauRepository.GetByIdAsync(id);
        }

        public async Task UpdateCapDoBaiDau(CapDoBaiDau capDoBaiDau)
        {
            await _capDoBaiDauRepository.UpdateAsync(capDoBaiDau);
        }
    }
}
