using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class PhanCongTroGiangService : IPhanCongTroGiangService
    {
        private readonly IRepository<PhanCongTroGiang> _phanCongTroGiangRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        public PhanCongTroGiangService(IRepository<PhanCongTroGiang> phanCongTroGiangRepository, IRepository<HocVien> hocVienRepository)
        {
            _phanCongTroGiangRepository = phanCongTroGiangRepository;
            _hocVienRepository = hocVienRepository;
        }
        public IQueryable<PhanCongTroGiang> GetPhanCongTroGiang(string keywords, int? troGiangId = null)
        {
            var query = _phanCongTroGiangRepository.TableUntracked.Include(x => x.HocVien).Include(x => x.TroGiang).OrderBy(x => x.TroGiangId).AsNoTracking();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(x => x.HocVien.HoTen.ToLower().Contains(keywords.ToLower()));
            }
            if (troGiangId.HasValue)
            {
                query = query.Where(x => x.TroGiangId == troGiangId);
            }
            return query;
        }

        public async Task<PhanCongTroGiang> GetPhanCongTroGiangByHocVienId(int hocVienId)
        {
            return await _phanCongTroGiangRepository.TableUntracked.FirstOrDefaultAsync(x => x.HocVienId == hocVienId);
        }
        public async Task CreatePhanCongTroGiang(PhanCongTroGiang phanCongTroGiang)
        {
            await _phanCongTroGiangRepository.AddAsync(phanCongTroGiang);
        }
        public async Task UpdatePhanCongTroGiang(PhanCongTroGiang phanCongTroGiang)
        {
            await _phanCongTroGiangRepository.UpdateAsync(phanCongTroGiang);
        }
        public async Task DeletePhanCongTroGiang(int id)
        {
            var phanCongTroGiang = await _phanCongTroGiangRepository.GetByIdAsync(id);
            await _phanCongTroGiangRepository.DeleteAsync(phanCongTroGiang);
        }

        public async Task DeletePhanCongTroGiangByHocVienId(int hocVienId)
        {
            var query = _phanCongTroGiangRepository.TableUntracked.Where(x => x.HocVienId == hocVienId || x.TroGiangId == hocVienId).AsEnumerable();
            await _phanCongTroGiangRepository.DeleteRangeAsync(query);
        }

        public IQueryable<HocVien> GetPhanCongHocVienByTroGiang(int troGiangId, DateTime ngayDiemDanh)
        {
            var query = _hocVienRepository.TableUntracked
                                          .Include(x => x.PhanCongTroGiangs)
                                          .Include(x => x.LichHoc)
                                          .ThenInclude(x => x.DiemDanhHocVien)
                                          .Where(x => x.PhanCongTroGiangs.Any(y => y.TroGiangId == troGiangId))
                                          .Select(x => new HocVien()
                                          {
                                              Id = x.Id,
                                              HoTen = x.HoTen,
                                              Sdt = x.Sdt,
                                              NgaySinh = x.NgaySinh,
                                              LinkAnhCaNhan = x.LinkAnhCaNhan,
                                              Account = x.Account,
                                              Email = x.Email,
                                              LichHoc = x.LichHoc.Where(c => c.IsActive && c.Thu == (int)ngayDiemDanh.DayOfWeek + 1)
                                                                 .OrderBy(x => x.Ca)
                                                                 .Select(c => new LichHoc()
                                                                 {
                                                                     Id = c.Id,
                                                                     HocVienId = c.HocVienId,
                                                                     IsActive = c.IsActive,
                                                                     Thu = c.Thu,
                                                                     Ca = c.Ca,
                                                                     DiemDanhHocVien = c.DiemDanhHocVien.Where(diemDanh => diemDanh.ThoiGianDiemDanh.Value.Date == ngayDiemDanh.Date)
                                                                 })
                                          });
            return query;
        }
    }
}