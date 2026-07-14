using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class KhoaMonHocService : IKhoaMonHocService
    {
        private readonly IRepository<KhoaMonHoc> _khoaMonHocRepository;
        public KhoaMonHocService(IRepository<KhoaMonHoc> khoaMonHocRepository)
        {
            _khoaMonHocRepository = khoaMonHocRepository;
        }
        public IQueryable<KhoaMonHoc> GetKhoaMonHoc(string keywords, int? khoaHocId = null)
        {
            var query = _khoaMonHocRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {

            }
            if (khoaHocId.HasValue && khoaHocId != 0)
                query = query.Where(x => x.KhoaHocId == khoaHocId);


            return query.Select(x => new KhoaMonHoc
            {
                Id = x.Id,
                KhoaHocId = x.KhoaHocId,
                MonHocId = x.MonHocId,
                SoThuTu = x.SoThuTu,
                MonHoc = new MonHoc
                {
                    TenMon = x.MonHoc.TenMon,
                    KyHieu = x.MonHoc.KyHieu
                }
            })
            .OrderBy(x => x.SoThuTu);
        }

        public async Task<KhoaMonHoc> GetKhoaMonHocById(int id)
        {
            return await _khoaMonHocRepository.GetByIdAsync(id);
        }
        public async Task CreateKhoaMonHoc(KhoaMonHoc khoaMonHoc)
        {
            await _khoaMonHocRepository.AddAsync(khoaMonHoc);
        }
        public async Task UpdateKhoaMonHoc(KhoaMonHoc khoaMonHoc)
        {
            await _khoaMonHocRepository.UpdateAsync(khoaMonHoc);
        }
        public async Task DeleteKhoaMonHoc(int id)
        {
            var khoaMonHoc = await _khoaMonHocRepository.GetByIdAsync(id);
            await _khoaMonHocRepository.DeleteAsync(khoaMonHoc);
        }
    }
}