using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class LoaiCongViecService : ILoaiCongViecService
    {
        private readonly IRepository<LoaiCongViec> _loaiCongViecRepository;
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
        public LoaiCongViecService(IRepository<LoaiCongViec> loaiCongViecRepository
            , IRepository<DuAn> duAnRepository
            , IRepository<TrangThaiDuAn> trangThaiDuAnRepository
            , IRepository<QuyenDuAn> quyenDuAnRepository
            , IRepository<ThanhVienDuAn> thanhVienDuAnRepository
            , IRepository<CongViec> congViecRepository
            , IRepository<ChiTietCongViec> chiTietCongViecRepository
            , IRepository<PhanViec> phanViecRepository
            , IRepository<BaoCao> baoCaoRepository
            , IRepository<LichSuChiTietCongViec> lichSuChiTietCongViecRepository
            , IRepository<Quyen> quyenRepository
            , IRepository<TagCongViec> tagCongViecRepository
            )
        {
            _loaiCongViecRepository = loaiCongViecRepository;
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
        public IQueryable<LoaiCongViec> GetLoaiCongViec(string keywords)
        {
            var query = _loaiCongViecRepository.TableUntracked;
            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(loaiCongViec => loaiCongViec.TenLoaiCongViec.Contains(keywords));
            }
            return query;
        }
        public async Task<LoaiCongViec> GetLoaiCongViecById(int id)
        {
            return await _loaiCongViecRepository.GetByIdAsync(id);
        }
        public async Task<ServiceResult> CreateLoaiCongViec(LoaiCongViec loaiCongViec)
        {
            if (_loaiCongViecRepository.TableUntracked.Any(x => x.TenLoaiCongViec == loaiCongViec.TenLoaiCongViec))
                return ServiceResult.Failed("Tên này đã được sử dụng");
            await _loaiCongViecRepository.AddAsync(loaiCongViec);
            return ServiceResult.Success;
        }
        public async Task UpdateLoaiCongviec(LoaiCongViec loaiCongViec)
        {
            await _loaiCongViecRepository.UpdateAsync(loaiCongViec);
        }
        public async Task<ServiceResult> DeleteLoaiCongViec(int id)
        {
            var loaiCongViec = await _loaiCongViecRepository.GetByIdAsync(id);
            var congViec = _congViecRepository.TableUntracked.Where(x => x.LoaiCongViecId == id).ToList();
            for (int i = 0; i < congViec.Count; i++)
            {
                var chiTietCongViec = _chiTietCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[i].Id).ToList();
                for (int j = 0; j < chiTietCongViec.Count; j++)
                {
                    var baoCao = _baoCaoRepository.TableUntracked.Where(x => x.ChiTietCongViecId == chiTietCongViec[j].Id);
                    _baoCaoRepository.DeleteRange(baoCao);
                    var lichSuChiTietCongViec = _lichSuChiTietCongViecRepository.TableUntracked.Where(x => x.ChiTietCongViecId == chiTietCongViec[i].Id);
                    _lichSuChiTietCongViecRepository.DeleteRange(lichSuChiTietCongViec);
                }
                _chiTietCongViecRepository.DeleteRange(chiTietCongViec);
                var phanViec = _phanViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[i].Id);
                _phanViecRepository.DeleteRange(phanViec);
                var tagCongViec = _tagCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[i].Id);
                _tagCongViecRepository.DeleteRange(tagCongViec);
            }
            await _loaiCongViecRepository.DeleteAsync(loaiCongViec);
            return ServiceResult.Success;
        }
    }
}
