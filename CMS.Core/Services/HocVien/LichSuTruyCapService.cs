using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class LichSuTruyCapService : ILichSuTruyCapService
    {
        private readonly IRepository<LichSuTruyCap> _lichSuTruyCapRepository;
        public LichSuTruyCapService(IRepository<LichSuTruyCap> lichSuTruyCapRepository)
        {
            _lichSuTruyCapRepository = lichSuTruyCapRepository;
        }
        public IQueryable<LichSuTruyCap> GetLichSuTruyCap(string keywords, int? hocVienId = null, DateTime? ngay = null)
        {
            var query = _lichSuTruyCapRepository.TableUntracked
                                                .Include(x => x.HocVien)
                                                .OrderBy(x => x.HocVienId)
                                                .ThenBy(x => x.ClientIpAddress)
                                                .ThenBy(x => x.Browser)
                                                .AsNoTracking();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(x => x.HocVien.HoTen.ToLower().Contains(keywords.ToLower())
                                      || x.HocVien.Account.ToLower().Contains(keywords.ToLower()));
            }
            if (ngay.HasValue)
            {
                query = query.Where(x => x.ThoiGianBatDau.Date == ngay.Value.Date);
            }
            if (hocVienId.HasValue)
            {
                query = query.Where(x => x.HocVienId == hocVienId);
            }
            return query;
        }

        public async Task<LichSuTruyCap> GetLichSuTruyCapById(int id)
        {
            return await _lichSuTruyCapRepository.GetByIdAsync(id);
        }
        public async Task<LichSuTruyCap> CreateLichSuTruyCap(LichSuTruyCap lichSuTruyCap)
        {
            var lichSuGanNhat = await _lichSuTruyCapRepository.TableUntracked
                                                        .AsNoTracking()
                                                        .Where(x => x.ThoiGianKetThuc.Date == DateTime.Now.Date
                                                                 && x.HocVienId == lichSuTruyCap.HocVienId
                                                                 && x.ClientIpAddress == lichSuTruyCap.ClientIpAddress
                                                                 && x.Browser == lichSuTruyCap.Browser)
                                                        .OrderByDescending(x => x.ThoiGianKetThuc)
                                                        .FirstOrDefaultAsync();
            if (lichSuGanNhat != null && DateTime.Now.Subtract(lichSuGanNhat.ThoiGianKetThuc).TotalMinutes < 2)
            {
                lichSuGanNhat.ThoiGianKetThuc = DateTime.Now;
                await _lichSuTruyCapRepository.UpdateAsync(lichSuGanNhat);
                return lichSuGanNhat;
            }
            else
            {
                lichSuTruyCap.ThoiGianBatDau = DateTime.Now;
                lichSuTruyCap.ThoiGianKetThuc = DateTime.Now;
                await _lichSuTruyCapRepository.AddAsync(lichSuTruyCap);
                return lichSuTruyCap;
            }
        }
        public async Task<LichSuTruyCap> UpdateLichSuTruyCap(LichSuTruyCap lichSuTruyCap)
        {
            lichSuTruyCap.ThoiGianKetThuc = DateTime.Now;
            await _lichSuTruyCapRepository.UpdateAsync(lichSuTruyCap);
            return lichSuTruyCap;
        }
        public async Task DeleteLichSuTruyCap(int id)
        {
            var lichSuTruyCap = await _lichSuTruyCapRepository.GetByIdAsync(id);
            await _lichSuTruyCapRepository.DeleteAsync(lichSuTruyCap);
        }
    }
}