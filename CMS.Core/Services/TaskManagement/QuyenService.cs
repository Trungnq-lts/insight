using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class QuyenService : IQuyenService
    {
        private readonly IRepository<DuAn> _duAnRepository;
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        private readonly IRepository<QuyenDuAn> _quyenDuAnRepository;
        private readonly IRepository<TrangThaiDuAn> _trangThaiDuAnRepository;
        private readonly IRepository<CongViec> _congViecRepository;
        private readonly IRepository<ChiTietCongViec> _chiTietCongViecRepository;
        private readonly IRepository<PhanViec> _phanViecRepository;
        private readonly IRepository<BaoCao> _baoCaoRepository;
        private readonly IRepository<LichSuChiTietCongViec> _lichSuChiTietCongViecRepository;
        private readonly IRepository<Quyen> _quyenRepository;
        private readonly IRepository<TagCongViec> _tagCongViecRepository;
        public QuyenService(IRepository<DuAn> duAnRepository
            , IRepository<TrangThaiDuAn> trangThaiDuAnRepository
            , IRepository<QuyenDuAn> quyenDuAnRepository
            , IRepository<ThanhVienDuAn> thanhVienDuAnRepository
            , IRepository<CongViec> congViecRepository
            , IRepository<ChiTietCongViec> chiTietCongViecRepository
            , IRepository<PhanViec> phanViecRepository
            , IRepository<BaoCao> baoCaoRepository
            , IRepository<LichSuChiTietCongViec> lichSuChiTietCongViecRepository
            , IRepository<Quyen> quyenRepository
            , IRepository<TagCongViec> tagCongViecRepository)
        {
            _duAnRepository = duAnRepository;
            _trangThaiDuAnRepository = trangThaiDuAnRepository;
            _quyenDuAnRepository = quyenDuAnRepository;
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
            _congViecRepository = congViecRepository;
            _chiTietCongViecRepository = chiTietCongViecRepository;
            _phanViecRepository = phanViecRepository;
            _baoCaoRepository = baoCaoRepository;
            _lichSuChiTietCongViecRepository = lichSuChiTietCongViecRepository;
            _quyenRepository = quyenRepository;
            _tagCongViecRepository = tagCongViecRepository;
        }
        public IQueryable<Quyen> GetQuyen(string keywords)
        {
            var query = _quyenRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(quyen =>
                        quyen.TenQuyen.Contains(keywords)
                    );
            }
            return query;
        }
        public async Task<Quyen> GetQuyenById(int id)
        {
            return await _quyenRepository.GetByIdAsync(id);
        }

        public async Task<ServiceResult> CreateQuyen(Quyen quyen)
        {
            if (_quyenRepository.TableUntracked.Any(x => x.TenQuyen == quyen.TenQuyen))
                return ServiceResult.Failed("Tên này đã tồn tại");
            await _quyenRepository.AddAsync(quyen);
            return ServiceResult.Success;

        }

        public async Task UpdateQuyen(Quyen quyen)
        {
            await _quyenRepository.UpdateAsync(quyen);
        }
        public async Task<ServiceResult> DeleteQuyen(int id)
        {
            var quyen = await _quyenRepository.GetByIdAsync(id);
            var quyenDuAn = _quyenDuAnRepository.TableUntracked.Where(x => x.QuyenId == id).ToList();
            for (int i = 0; i < quyenDuAn.Count; i++)
            {
                var thanhVienDuAn = _thanhVienDuAnRepository.TableUntracked.Where(x => x.QuyenDuAnId == quyenDuAn[i].Id).ToList();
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
                        var tagCongViec = _tagCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[k].Id);
                        await _tagCongViecRepository.DeleteRangeAsync(tagCongViec);

                    }
                    await _congViecRepository.DeleteRangeAsync(congViec);
                }
                await _thanhVienDuAnRepository.DeleteRangeAsync(thanhVienDuAn);
            }
            await _quyenDuAnRepository.DeleteRangeAsync(quyenDuAn);
            await _quyenRepository.DeleteAsync(quyen);

            return ServiceResult.Success;

        }
    }
}
