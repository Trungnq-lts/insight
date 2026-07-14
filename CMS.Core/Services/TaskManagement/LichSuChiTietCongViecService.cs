using CMS.Core.Entities.TaskManagement;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class LichSuChiTietCongViecService : ILichSuChiTietCongViecService
    {
        private readonly IRepository<DuAn> _duAnRepository;
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        private readonly IRepository<QuyenDuAn> _quyenDuAnRepository;
        private readonly IRepository<TrangThai> _trangThaiRepository;
        private readonly IRepository<TrangThaiDuAn> _trangThaiDuAnRepository;
        private readonly IRepository<CongViec> _congViecRepository;
        private readonly IRepository<ChiTietCongViec> _chiTietCongViecRepository;
        private readonly IRepository<PhanViec> _phanViecRepository;
        private readonly IRepository<BaoCao> _baoCaoRepository;
        private readonly IRepository<LichSuChiTietCongViec> _lichSuChiTietCongViecRepository;
        private readonly IRepository<Quyen> _quyenRepository;

        public LichSuChiTietCongViecService(IRepository<DuAn> duAnRepository
            , IRepository<LichSuChiTietCongViec> lichSuChiTietCongViecRepository
             , IRepository<TrangThaiDuAn> trangThaiDuAnRepository
            , IRepository<TrangThai> trangThaiRepository
            , IRepository<QuyenDuAn> quyenDuAnRepository
            , IRepository<ThanhVienDuAn> thanhVienDuAnRepository
            , IRepository<CongViec> congViecRepository
            , IRepository<ChiTietCongViec> chiTietCongViecRepository
            , IRepository<PhanViec> phanViecRepository
            , IRepository<BaoCao> baoCaoRepository
            , IRepository<Quyen> quyenRepository)
        {
            _duAnRepository = duAnRepository;
            _trangThaiDuAnRepository = trangThaiDuAnRepository;
            _quyenDuAnRepository = quyenDuAnRepository;
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
            _trangThaiRepository = trangThaiRepository;
            _congViecRepository = congViecRepository;
            _chiTietCongViecRepository = chiTietCongViecRepository;
            _phanViecRepository = phanViecRepository;
            _baoCaoRepository = baoCaoRepository;
            _lichSuChiTietCongViecRepository = lichSuChiTietCongViecRepository;
            _quyenRepository = quyenRepository;

        }

        public IQueryable<LichSuChiTietCongViec> GetLichSuChiTietCongViec(string keywords = null,
            int? trangThaiId = null,
            int? chiTietCongViecId = null,
            int? thanhVienDuAnId = null)
        {
            var query = _lichSuChiTietCongViecRepository.TableUntracked.Include(x => x.TrangThai)
                .Include(x => x.ChiTietCongViec)
                .Include(x => x.ThanhVienDuAn).ThenInclude(x => x.HocVien).AsQueryable();
            if (keywords.HasValue())
            {
                query = query.Where(lichSuChiTietCongViec => lichSuChiTietCongViec.GhiChu.Contains(keywords));
            }
            if (trangThaiId.HasValue)
            {
                query = query.Where(x => x.TrangThaiId == trangThaiId);
            }
            if (chiTietCongViecId.HasValue)
            {
                query = query.Where(x => x.ChiTietCongViecId == chiTietCongViecId);
            }
            if (thanhVienDuAnId.HasValue)
            {
                query = query.Where(x => x.ThanhVienDuAnId == thanhVienDuAnId);
            }
            return query;
        }
        public async Task<LichSuChiTietCongViec> GetLichSuChiTietCongViecById(int id)
        {
            return await _lichSuChiTietCongViecRepository.TableUntracked.Include(x => x.TrangThai)
                .Include(x => x.ChiTietCongViec)
                .Include(x => x.ThanhVienDuAn).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<ServiceResult> CreateLichSuChiTietCongViec(LichSuChiTietCongViec lichSuChiTietCongViec)
        {
            if (_lichSuChiTietCongViecRepository.TableUntracked.Any(x => x.ThuTu == lichSuChiTietCongViec.ThuTu))
                return ServiceResult.Failed("Thứ tự đã được sử dụng");
            if (_lichSuChiTietCongViecRepository.TableUntracked.Any(x => x.GhiChu == lichSuChiTietCongViec.GhiChu))
                return ServiceResult.Failed("Ghi Chú đã được sử dụng");
            await _lichSuChiTietCongViecRepository.AddAsync(lichSuChiTietCongViec);
            return ServiceResult.Success;
        }
        public async Task<ServiceResult> UpdateLichSuChiTietCongViec(LichSuChiTietCongViec lichSuChiTietCongViec)
        {
            await _lichSuChiTietCongViecRepository.UpdateAsync(lichSuChiTietCongViec);
            return ServiceResult.Success;
        }

        public async Task<ServiceResult> DeleteLichSuChiTietCongViec(int id)
        {
            var duAn = await _duAnRepository.GetByIdAsync(id);
            var trangThaiDuAn = _trangThaiDuAnRepository.TableUntracked.Where(x => x.DuAnId == id);
            await _trangThaiDuAnRepository.DeleteRangeAsync(trangThaiDuAn);
            var congViec = _congViecRepository.TableUntracked.Where(x => x.DuAnId == id).ToList();
            for (int i = 0; i < congViec.Count; i++)
            {
                var chiTietCongViec = _chiTietCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[i].Id).ToList();
                for (int j = 0; j < chiTietCongViec.Count; j++)
                {
                    var baoCao = _baoCaoRepository.TableUntracked.Where(x => x.ChiTietCongViecId == chiTietCongViec[j].Id);
                    await _baoCaoRepository.DeleteRangeAsync(baoCao);
                    var lichSuChiTietCongViec = _lichSuChiTietCongViecRepository.TableUntracked.Where(x => x.ChiTietCongViecId == chiTietCongViec[j].Id);
                    await _lichSuChiTietCongViecRepository.DeleteRangeAsync(lichSuChiTietCongViec);

                }
                await _chiTietCongViecRepository.DeleteRangeAsync(chiTietCongViec);
                var phanViec = _phanViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[i].Id);
                await _phanViecRepository.DeleteRangeAsync(phanViec);
            }
            await _congViecRepository.DeleteRangeAsync(congViec);
            var quyenDuAn = _quyenDuAnRepository.TableUntracked.Where(x => x.DuAnId == id).ToList();
            for (int i = 0; i < quyenDuAn.Count; i++)
            {
                var thanhVienDuAn = _thanhVienDuAnRepository.TableUntracked.Where(x => x.QuyenDuAnId == quyenDuAn[i].Id);
                await _thanhVienDuAnRepository.DeleteRangeAsync(thanhVienDuAn);
            }
            await _quyenDuAnRepository.DeleteRangeAsync(quyenDuAn);
            await _duAnRepository.DeleteAsync(duAn);
            return ServiceResult.Success;
        }
        public int GetSoLuongThanhVien(int id)
        {
            return _thanhVienDuAnRepository.TableUntracked.Include(x => x.QuyenDuAn)
                 .Where(thanhVienDuAn => thanhVienDuAn.QuyenDuAn.DuAnId == id).Count();
        }

        public IQueryable<LichSuChiTietCongViec> GetLichSuChiTietCongViecByChiTietCongViecId(int id)
        {
            var query = _lichSuChiTietCongViecRepository.TableUntracked.Include(x => x.ChiTietCongViec).Where(x => x.ChiTietCongViecId == id).AsQueryable();
            return query;
        }
    }
}
