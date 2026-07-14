using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class BaoCaoService : IBaoCaoService
    {
        private readonly IRepository<BaoCao> _baoCaoRepository;
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        private readonly IRepository<ChiTietCongViec> _chiTietCongViecRepository;
        private readonly IRepository<CongViec> _congViecRepository;
        public BaoCaoService(IRepository<BaoCao> baoCaoRepository, IRepository<ThanhVienDuAn> thanhVienDuAnRepository,
            IRepository<ChiTietCongViec> chiTietCongViecRepository, IRepository<CongViec> congViecRepository)
        {
            _baoCaoRepository = baoCaoRepository;
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
            _chiTietCongViecRepository = chiTietCongViecRepository;
            _congViecRepository = congViecRepository;
        }

        public async Task CreateBaoCao(BaoCao baoCao, int hocVienId)
        {
            var chiTietCongViec = _chiTietCongViecRepository.TableUntracked.FirstOrDefault(x => x.Id == baoCao.ChiTietCongViecId);
            var congViec = _congViecRepository.TableUntracked.FirstOrDefault(x => x.Id == chiTietCongViec.CongViecId);
            if (_thanhVienDuAnRepository.TableUntracked
                                           .Include(x => x.QuyenDuAn)
                                           .Any(x => x.HocVienId == hocVienId
                                                  && x.QuyenDuAn.DuAnId == congViec.DuAnId))
            {
                var thanhVienTao = _thanhVienDuAnRepository.TableUntracked
                                        .Include(x => x.QuyenDuAn)
                                        .FirstOrDefault(x =>
                                                  x.HocVienId == hocVienId
                                               && x.QuyenDuAn.DuAnId == congViec.DuAnId);
                baoCao.ThanhVienDuAnId = thanhVienTao.Id;
            }
            await _baoCaoRepository.AddAsync(baoCao);
        }

        public IQueryable<BaoCao> GetBaoCaoByChiTietCongViecId(int chiTietCongViecId)
        {
            return _baoCaoRepository.TableUntracked
                .Include(x => x.ThanhVienDuAn).ThenInclude(x => x.HocVien)
                .Where(x => x.ChiTietCongViecId == chiTietCongViecId);
        }
    }
}
