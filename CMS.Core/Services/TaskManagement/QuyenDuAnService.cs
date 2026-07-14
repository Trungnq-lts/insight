using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class QuyenDuAnService : IQuyenDuAnService
    {
        private readonly IRepository<QuyenDuAn> _quyenDuAnRepository;
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        private readonly IRepository<TrangThaiDuAn> _trangThaiDuAnRepository;
        private readonly IRepository<CongViec> _congViecRepository;
        private readonly IRepository<ChiTietCongViec> _chiTietCongViecRepository;
        private readonly IRepository<PhanViec> _phanViecRepository;
        private readonly IRepository<BaoCao> _baoCaoRepository;
        private readonly IRepository<LichSuChiTietCongViec> _lichSuChiTietCongViecRepository;
        public QuyenDuAnService(IRepository<QuyenDuAn> quyenDuAnRepository
            , IRepository<ThanhVienDuAn> thanhVienDuAnRepository
            , IRepository<CongViec> congViecRepository
            , IRepository<ChiTietCongViec> chiTietCongViecRepository
            , IRepository<PhanViec> phanViecRepository
            , IRepository<BaoCao> baoCaoRepository
            , IRepository<LichSuChiTietCongViec> lichSuChiTietCongViecRepository)
        {
            _quyenDuAnRepository = quyenDuAnRepository;
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
            _quyenDuAnRepository = quyenDuAnRepository;
            _congViecRepository = congViecRepository;
            _chiTietCongViecRepository = chiTietCongViecRepository;
            _phanViecRepository = phanViecRepository;
            _baoCaoRepository = baoCaoRepository;
            _lichSuChiTietCongViecRepository = lichSuChiTietCongViecRepository;
        }
        public IQueryable<QuyenDuAn> GetQuyenDuAnByDuAnId(int duAnId)
        {
            var query = _quyenDuAnRepository.TableUntracked.Include(x => x.DuAn).Include(x => x.Quyen).Where(x => x.DuAnId == duAnId).AsQueryable();
            return query;
        }

        public async Task<QuyenDuAn> GetQuyenDuAnById(int id)
        {
            return await _quyenDuAnRepository.GetByIdAsync(id);
        }

        public async Task<ServiceResult> CreateQuyenDuAn(QuyenDuAn quyenDuAn)
        {
            if (_quyenDuAnRepository.TableUntracked.Any(x => x.DuAnId == quyenDuAn.DuAnId
             && x.QuyenId == quyenDuAn.QuyenId))
            {
                return ServiceResult.Failed("quyen du an da ton tai");
            }
            await _quyenDuAnRepository.AddAsync(quyenDuAn);
            return ServiceResult.Success;
        }

        public async Task<ServiceResult> UpdateQuyenDuAn(QuyenDuAn quyenDuAn)
        {
            if (_quyenDuAnRepository.TableUntracked.Any(x => x.DuAnId == quyenDuAn.DuAnId
              && x.QuyenId == quyenDuAn.QuyenId))
            {
                return ServiceResult.Failed("quyen du an da ton tai");
            }
            await _quyenDuAnRepository.UpdateAsync(quyenDuAn);
            return ServiceResult.Success;
        }

        public async Task<ServiceResult> DeleteQuyenDuAn(int id)
        {
            var quyenDuAn = _quyenDuAnRepository.GetById(id);

            var thanhVienDuAn = _thanhVienDuAnRepository.TableUntracked.Where(x => x.QuyenDuAnId == quyenDuAn.Id).ToList();
            for (int j = 0; j < thanhVienDuAn.Count; j++)
            {
                var phanViec = _phanViecRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == thanhVienDuAn[j].Id);
                await _phanViecRepository.DeleteRangeAsync(phanViec);
                var baoCao = _baoCaoRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == thanhVienDuAn[j].Id);
                await _baoCaoRepository.DeleteRangeAsync(baoCao);
                var lichSuChiTietCongViec = _lichSuChiTietCongViecRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == thanhVienDuAn[j].Id);
                var congViec = _congViecRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == thanhVienDuAn[j].Id).ToList();
                for (int k = 0; k < congViec.Count; k++)
                {
                    var chiTietCongViec = _chiTietCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[k].Id);
                    await _chiTietCongViecRepository.DeleteRangeAsync(chiTietCongViec);
                }
                await _congViecRepository.DeleteRangeAsync(congViec);
            }
            await _thanhVienDuAnRepository.DeleteRangeAsync(thanhVienDuAn);
            await _quyenDuAnRepository.DeleteAsync(quyenDuAn);
            return ServiceResult.Success;
        }
    }
}
