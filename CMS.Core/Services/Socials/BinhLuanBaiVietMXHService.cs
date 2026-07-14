using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class BinhLuanBaiVietMXHService : IBinhLuanBaiVietMXHService
    {
        private readonly IRepository<BinhLuanBaiVietMXH> _binhLuanBaiVietMXHRepository;
        public BinhLuanBaiVietMXHService(IRepository<BinhLuanBaiVietMXH> binhLuanBaiVietMXHRepository)
        {
            _binhLuanBaiVietMXHRepository = binhLuanBaiVietMXHRepository;
        }
        public IQueryable<BinhLuanBaiVietMXH> GetBinhLuanBaiVietMXH(string keywords)
        {
            var query = _binhLuanBaiVietMXHRepository.TableUntracked;

            return query;
        }

        public IQueryable<BinhLuanBaiVietMXH> GetBinhLuanByBaiVietMXHId(int baiVietId)
        {
            return _binhLuanBaiVietMXHRepository.TableUntracked
                                                .Include(x => x.TaiKhoanMXH)
                                                .ThenInclude(x => x.HocVien)
                                                .Where(x => !x.Deleted && x.BaiVietMXHId == baiVietId)
                                                .AsNoTracking();
        }

        public async Task<BinhLuanBaiVietMXH> GetBinhLuanBaiVietMXHById(int id)
        {
            return await _binhLuanBaiVietMXHRepository.GetByIdAsync(id);
        }
        public async Task<BinhLuanBaiVietMXH> CreateBinhLuanBaiVietMXH(BinhLuanBaiVietMXH binhLuan, int taiKhoanMXHId)
        {
            binhLuan.TaiKhoanMXHId = taiKhoanMXHId;
            binhLuan.ThoiGianTao = DateTime.Now;
            binhLuan.ThoiGianCapNhat = DateTime.Now;
            binhLuan.Deleted = false;
            await _binhLuanBaiVietMXHRepository.AddAsync(binhLuan);
            binhLuan = _binhLuanBaiVietMXHRepository.TableUntracked
                                                   .Include(x => x.TaiKhoanMXH)
                                                   .ThenInclude(x => x.HocVien)
                                                   .OrderBy(x => x.ThoiGianTao)
                                                   .FirstOrDefault(x => x.Id == binhLuan.Id);
            return binhLuan;
        }
        public async Task UpdateBinhLuanBaiVietMXH(BinhLuanBaiVietMXH binhLuanBaiVietMXH)
        {
            binhLuanBaiVietMXH.ThoiGianCapNhat = DateTime.Now;
            await _binhLuanBaiVietMXHRepository.UpdateAsync(binhLuanBaiVietMXH);
        }
        public async Task DeleteBinhLuanBaiVietMXH(int id)
        {
            var binhLuanBaiVietMXH = await _binhLuanBaiVietMXHRepository.GetByIdAsync(id);
            binhLuanBaiVietMXH.Deleted = true;
            await _binhLuanBaiVietMXHRepository.UpdateAsync(binhLuanBaiVietMXH);
        }


    }
}