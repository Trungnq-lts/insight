using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class LoaiHocLieuService : ILoaiHocLieuService
    {
        private readonly IRepository<LoaiHocLieu> _loaiHocLieuRepository;
        public LoaiHocLieuService(IRepository<LoaiHocLieu> loaiHocLieuRepository)
        {
            _loaiHocLieuRepository = loaiHocLieuRepository;
        }
        public IQueryable<LoaiHocLieu> GetLoaiHocLieu(string keywords, int? chiTietMonId = null)
        {
            var query = _loaiHocLieuRepository.TableUntracked.Include(x => x.HocLieuChiTietMon).ThenInclude(x => x.ChiTietMonHoc).AsQueryable();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(loaiHocLieu =>
                        loaiHocLieu.TenLoai.Contains(keywords)
                    );
            }
            if (chiTietMonId.HasValue)
            {
                query = query.Where(x => x.HocLieuChiTietMon.Any(y => y.ChiTietMonHocId == chiTietMonId));
            }
            return query;
        }

        public async Task<LoaiHocLieu> GetLoaiHocLieuById(int id)
        {
            return await _loaiHocLieuRepository.GetByIdAsync(id);
        }
        public async Task CreateLoaiHocLieu(LoaiHocLieu loaiHocLieu)
        {
            await _loaiHocLieuRepository.AddAsync(loaiHocLieu);
        }
        public async Task UpdateLoaiHocLieu(LoaiHocLieu loaiHocLieu)
        {
            await _loaiHocLieuRepository.UpdateAsync(loaiHocLieu);
        }
        public async Task DeleteLoaiHocLieu(int id)
        {
            var loaiHocLieu = await _loaiHocLieuRepository.GetByIdAsync(id);
            await _loaiHocLieuRepository.DeleteAsync(loaiHocLieu);
        }
    }
}