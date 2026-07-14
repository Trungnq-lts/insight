using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class TrangThaiHocVienService : ITrangThaiHocVienService
    {
        private readonly IRepository<TrangThaiHocVien> _trangThaiHocVienRepository;
        public TrangThaiHocVienService(IRepository<TrangThaiHocVien> trangThaiHocVienRepository)
        {
            _trangThaiHocVienRepository = trangThaiHocVienRepository;
        }
        public IQueryable<TrangThaiHocVien> GetTrangThaiHocVien(string keywords = null, int? trangThaiId = null, int? hocVienId = null)
        {
            var query = _trangThaiHocVienRepository.TableUntracked
               .Include(x => x.HocVien)
               .Where(x => true);
            if (keywords.HasValue())
            {
                query = query
                  .Where(trangThaiHocVien =>
                      trangThaiHocVien.GhiChu.Contains(keywords)
                  );
            }
            if (trangThaiId.HasValue)
            {
                query = query.Where(trangthai => trangthai.TrangThaiId == trangThaiId);
            }
            if (hocVienId.HasValue)
            {
                query = query.Where(hocvien => hocvien.HocVienId == hocVienId);
            }
            return query;
        }
        public async Task<TrangThaiHocVien> GetTrangThaiHocVienById(int id)
        {
            return await _trangThaiHocVienRepository.GetByIdAsync(id);
        }
        public async Task CreateTrangThaiHocVien(TrangThaiHocVien trangThaiHocVien)
        {
            await _trangThaiHocVienRepository.AddAsync(trangThaiHocVien);
        }
        public async Task UpdateTrangThaiHocVien(TrangThaiHocVien trangThaiHocVien)
        {
            await _trangThaiHocVienRepository.UpdateAsync(trangThaiHocVien);
        }
        public async Task DeleteTrangThaiHocVien(int id)
        {
            var trangThaiHocVien = await _trangThaiHocVienRepository.GetByIdAsync(id);
            await _trangThaiHocVienRepository.DeleteAsync(trangThaiHocVien);
        }
    }

}
