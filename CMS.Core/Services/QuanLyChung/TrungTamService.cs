using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class TrungTamService : ITrungTamService
    {
        private readonly IRepository<TrungTam> _trungTamRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        public TrungTamService(IRepository<TrungTam> trungTamRepository,
                               IRepository<HocVien> hocVienRepository)
        {
            _trungTamRepository = trungTamRepository;
            _hocVienRepository = hocVienRepository;
        }
        public IQueryable<TrungTam> GetTrungTam(string keywords)
        {
            var query = _trungTamRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(trungTam =>
                        trungTam.TenTrungTam.ToLower().Contains(keywords.ToLower())
                    );
            }
            return query;
        }

        public async Task<TrungTam> GetTrungTamById(int id)
        {
            return await _trungTamRepository.GetByIdAsync(id);
        }
        public async Task CreateTrungTam(TrungTam trungTam)
        {
            await _trungTamRepository.AddAsync(trungTam);
        }
        public async Task UpdateTrungTam(TrungTam trungTam)
        {
            await _trungTamRepository.UpdateAsync(trungTam);
        }
        public async Task DeleteTrungTam(int id)
        {
            var trungTam = await _trungTamRepository.GetByIdAsync(id);
            await _trungTamRepository.DeleteAsync(trungTam);
        }
        public async Task<int> CountTotalHocVien(int trungTamId)
        {
            return await _hocVienRepository.TableUntracked
                                        .Include(x => x.DangKyHoc)
                                        .CountAsync(x => x.DangKyHoc
                                                     .Any(y => y.TrungTamId == trungTamId));
        }
    }
}