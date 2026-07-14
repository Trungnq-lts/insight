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
    public class BaiLamService : IBaiLamService
    {
        private readonly IRepository<BaiLam> _baiLamRepository;

        public BaiLamService(IRepository<BaiLam> baiLamRepository)
        {
            _baiLamRepository = baiLamRepository;
        }

        public IQueryable<BaiLam> GetBaiLam(int? baiThiDauId = null, int? doiThuId = null)
        {
            var query = _baiLamRepository.TableUntracked;
            if (baiThiDauId.HasValue && baiThiDauId != 0)
            {
                query = query.Where(x => x.BaiThiDauID == baiThiDauId);
            }
            if (doiThuId.HasValue && doiThuId != 0)
            {
                query = query.Where(x => x.DoiThuID == doiThuId);
            }
            query = query.Include(x => x.BaiThiDau)
                        .Include(x => x.DoiThu);
            return query;
        }
        public async Task<BaiLam> GetBaiLamById(int id)
        {
            return await _baiLamRepository.TableUntracked
                                        .Include(x => x.BaiThiDau)
                                        .Include(x => x.DoiThu)
                                        .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task CreateBaiLam(BaiLam BaiLam)
        {
            await _baiLamRepository.AddAsync(BaiLam);
        }
        public async Task UpdateBaiLam(BaiLam BaiLam)
        {
            await _baiLamRepository.UpdateAsync(BaiLam);
        }
        public async Task DeleteBaiLam(int id)
        {
            BaiLam baiLam = await _baiLamRepository.GetByIdAsync(id);
            if(baiLam != null)
            {
                await _baiLamRepository.DeleteAsync(baiLam);
            }
        }
       
    }
}
