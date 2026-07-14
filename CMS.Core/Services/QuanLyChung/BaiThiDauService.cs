using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.QuanLyChung;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Services.QuanLyChung
{
    public class BaiThiDauService : IBaiThiDauService
    {
        private readonly IRepository<BaiThiDau> _baiThiDauRepository;
        public BaiThiDauService(IRepository<BaiThiDau> baiThiDau)
        {
            _baiThiDauRepository = baiThiDau;
        }
        public async Task CreateBaiThiDau(BaiThiDau baiThiDau)
        {
            await _baiThiDauRepository.AddAsync(baiThiDau);
        }

        public async Task DeleteBaiThiDau(int id)
        {
            BaiThiDau baiThiDau = await _baiThiDauRepository.GetByIdAsync(id);
            if (baiThiDau != null)
            {
                await _baiThiDauRepository.DeleteAsync(baiThiDau);
            }
        }

        public async Task<BaiThiDau> GetBaiThiDauById(int id)
        {
            return await _baiThiDauRepository.TableUntracked
                        .Include(x => x.VongDau)
                        .Include(x => x.BaiDau)
                        .FirstOrDefaultAsync(c => c.Id == id);
        }

        public IQueryable<BaiThiDau> GetBaiThiDau(int? vongDauId = null, int? baiDauId = null)
        {
            var query = _baiThiDauRepository.TableUntracked;
            if (vongDauId.HasValue && vongDauId != 0)
            {
                query = query.Where(x => x.VongDauID == vongDauId);
            }
            if (baiDauId.HasValue && baiDauId != 0)
            {
                query = query.Where(x => x.BaiDauID == baiDauId);
            }
            query = query.Include(x => x.VongDau)
                        .Include(x => x.BaiDau);
            return query;
        }

        public async Task UpdateBaiThiDau(BaiThiDau baiThiDau)
        {
            await _baiThiDauRepository.UpdateAsync(baiThiDau);
        }
    }
}
