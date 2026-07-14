using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class ThanhVienDuAnService : IThanhVienDuAnService
    {
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        private readonly IRepository<CongViec> _congViecRepository;
        private readonly IRepository<PhanViec> _phanViecRepository;
        private readonly IRepository<BaoCao> _baoCaoRepository;
        private readonly IRepository<QuyenDuAn> _quyenDuAnRepository;
        private readonly IRepository<ChiTietCongViec> _chiTietCongViecRepository;
        private readonly IRepository<LichSuChiTietCongViec> _lichSuChiTietCongViecRepository;
        private readonly IRepository<TagCongViec> _tagCongViecRepository;
        public ThanhVienDuAnService(IRepository<ThanhVienDuAn> thanhVienDuAnRepository, IRepository<CongViec> congViecRepository,
            IRepository<PhanViec> phanViecRepository, IRepository<BaoCao> baoCaoRepository,
            IRepository<LichSuChiTietCongViec> lichSuChiTietCongViecRepository,
             IRepository<ChiTietCongViec> chiTietCongViecRepository
            , IRepository<QuyenDuAn> quyenDuAnRepository
            , IRepository<TagCongViec> tagCongViecRepository)
        {
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
            _congViecRepository = congViecRepository;
            _phanViecRepository = phanViecRepository;
            _baoCaoRepository = baoCaoRepository;
            _lichSuChiTietCongViecRepository = lichSuChiTietCongViecRepository;
            _quyenDuAnRepository = quyenDuAnRepository;
            _chiTietCongViecRepository = chiTietCongViecRepository;
            _tagCongViecRepository = tagCongViecRepository;
        }
        public IQueryable<ThanhVienDuAn> GetThanhVienDuAnByDuAnId(int duAnId)
        {
            var query = _thanhVienDuAnRepository.TableUntracked.Include(x => x.HocVien).
                Include(x => x.QuyenDuAn).ThenInclude(x => x.Quyen).Where(x => x.QuyenDuAn.DuAnId == duAnId).AsQueryable();
            return query;

        }

        public IQueryable<ThanhVienDuAn> GetThanhVienDuAnByDuAnIdAndHocVienId(int duAnId, int hocVienId)
        {
            var query = _thanhVienDuAnRepository.TableUntracked
                .Include(x => x.QuyenDuAn)
                .ThenInclude(x => x.Quyen)
                .Where(x => x.QuyenDuAn.DuAnId == duAnId && x.HocVien.Id == hocVienId)
                .AsQueryable();
            return query;
        }

        public async Task<ServiceResult> CreateThanhVienDuAn(ThanhVienDuAn thanhVienDuAn)
        {
            if (_thanhVienDuAnRepository.TableUntracked.Any(x => x.HocVienId == thanhVienDuAn.HocVienId
             && x.QuyenDuAnId == thanhVienDuAn.QuyenDuAnId))
            {
                return ServiceResult.Failed("thanh vien du an da ton tai");

            }
            await _thanhVienDuAnRepository.AddAsync(thanhVienDuAn);
            return ServiceResult.Success;
        }

        public async Task<ServiceResult> DeleteThanhVienDuAn(int id)
        {
            var thanhVienDuAn = await _thanhVienDuAnRepository.GetByIdAsync(id);

            var danhSachPhanViec = _phanViecRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == id);
            if (danhSachPhanViec != null) await _phanViecRepository.DeleteRangeAsync(danhSachPhanViec);

            var danhSachBaoCao = _baoCaoRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == id);
            if (danhSachBaoCao != null) await _baoCaoRepository.DeleteRangeAsync(danhSachBaoCao);

            var lichSuChiTietCongViec = _lichSuChiTietCongViecRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == id);
            if (lichSuChiTietCongViec != null) await _lichSuChiTietCongViecRepository.DeleteRangeAsync(lichSuChiTietCongViec);

            var danhSachCongViec = _congViecRepository.TableUntracked.Where(x => x.ThanhVienDuAnId == id);
            if (danhSachCongViec != null)
            {
                foreach (var congViec in danhSachCongViec)
                {
                    var chiTietCongViec = _chiTietCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec.Id);
                    if (chiTietCongViec != null) await _chiTietCongViecRepository.DeleteRangeAsync(chiTietCongViec);

                    var tagCongViec = _tagCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec.Id);
                    if (tagCongViec != null) await _tagCongViecRepository.DeleteRangeAsync(tagCongViec);
                }
                await _congViecRepository.DeleteRangeAsync(danhSachCongViec);
            }
            await _thanhVienDuAnRepository.DeleteAsync(thanhVienDuAn);
            return ServiceResult.Success;
        }

        public async Task<ServiceResult> UpdateThanhVienDuAn(ThanhVienDuAn thanhVienDuAn)
        {
            if (_thanhVienDuAnRepository.TableUntracked.Any(x => x.HocVienId == thanhVienDuAn.HocVienId
            && x.QuyenDuAnId == thanhVienDuAn.QuyenDuAnId))
            {
                return ServiceResult.Failed("thanh vien du an da ton tai");

            }
            await _thanhVienDuAnRepository.UpdateAsync(thanhVienDuAn);
            return ServiceResult.Success;
        }

        public async Task DeleteThanhVienDuAnByHocVienId(int hocVienId)
        {
            var danhSachThanhVienDuAnCuaToi = _thanhVienDuAnRepository.TableUntracked.Where(x => x.HocVienId == hocVienId)?.ToList();
            if (danhSachThanhVienDuAnCuaToi != null || danhSachThanhVienDuAnCuaToi.Count != 0)
            {
                foreach (var thanhVien in danhSachThanhVienDuAnCuaToi)
                {
                    await DeleteThanhVienDuAn(thanhVien.Id);
                }
            }
        }
    }
}
