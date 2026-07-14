using CMS.Core.Entities.TaskManagement;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class DuAnService : IDuAnService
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
        public DuAnService(IRepository<DuAn> duAnRepository
            , IRepository<TrangThaiDuAn> trangThaiDuAnRepository
            , IRepository<QuyenDuAn> quyenDuAnRepository
            , IRepository<ThanhVienDuAn> thanhVienDuAnRepository
            , IRepository<CongViec> congViecRepository
            , IRepository<ChiTietCongViec> chiTietCongViecRepository
            , IRepository<PhanViec> phanViecRepository
            , IRepository<BaoCao> baoCaoRepository
            , IRepository<LichSuChiTietCongViec> lichSuChiTietCongViecRepository
            , IRepository<Quyen> quyenRepository,
            IRepository<TagCongViec> tagCongViecRepository)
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
        public IQueryable<DuAn> GetDuAn(string keywords = null, int? hocVienId = null, DateTime? thoiGianHoatDong = null)
        {
            var query = _duAnRepository.TableUntracked
                .Include(x => x.TrangThaiDuAn)
                .ThenInclude(x => x.TrangThai)
                .Include(x => x.QuyenDuAn)
                .ThenInclude(x => x.ThanhVienDuAn)
                .Include(x => x.CongViec)
                .ThenInclude(x => x.ChiTietCongViec)
                .ThenInclude(x => x.BaoCao)
                .OrderByDescending(x => x.ThoiGianTao)
                .AsNoTracking();
            if (keywords.HasValue())
            {
                query = query.Where(duAn => duAn.TenDuAn.ToLower().Contains(keywords.ToLower()));
            }
            if (hocVienId.HasValue)
            {
                query = query.Where(p => p.QuyenDuAn.Any(r => r.ThanhVienDuAn.Any(m => m.HocVienId == hocVienId)));
            }
            if (thoiGianHoatDong.HasValue)
            {
                query = query.Where(x => x.ThoiGianTao.Value.Date <= thoiGianHoatDong.Value.Date
                                      && x.ThoiGianHetHan.Value.Date >= thoiGianHoatDong.Value.Date);
            }
            return query.AsNoTracking();
        }

        public async Task<DuAn> GetDuAnById(int id)
        {
            return await _duAnRepository.GetByIdAsync(id);
        }

        public async Task<ServiceResult> CreateDuAn(DuAn duAn, int hocVienId)
        {
            if (_duAnRepository.TableUntracked.Any(x => x.TenDuAn == duAn.TenDuAn))
                return ServiceResult.Failed("ten du an da ton tai");
            await _duAnRepository.AddAsync(duAn);
            var quyen = _quyenRepository.TableUntracked.FirstOrDefault(x => x.TenQuyen == "Admin");
            var newQuyenDuAn = new QuyenDuAn()
            {
                DuAnId = duAn.Id,
                QuyenId = quyen.Id,
            };
            await _quyenDuAnRepository.AddAsync(newQuyenDuAn);

            var quyenDuAn = _quyenDuAnRepository.TableUntracked.FirstOrDefault(x => x.DuAnId == duAn.Id);
            var newThanhVienDuAn = new ThanhVienDuAn()
            {
                QuyenDuAnId = quyenDuAn.Id,
                HocVienId = hocVienId,
                NgayThamGia = DateTime.Now,

            };
            await _thanhVienDuAnRepository.AddAsync(newThanhVienDuAn);



            return ServiceResult.Success;
        }
        public async Task<ServiceResult> UpdateDuAn(DuAn duAn)
        {
            await _duAnRepository.UpdateAsync(duAn);
            return ServiceResult.Success;
        }

        public async Task<ServiceResult> DeleteDuAn(int id)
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
                var tagCongViec = _tagCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViec[i].Id);
                await _tagCongViecRepository.DeleteRangeAsync(tagCongViec);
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
        public async Task<int> GetSoLuongThanhVien(int id)
        {
            return await _thanhVienDuAnRepository.TableUntracked.Include(x => x.QuyenDuAn)
                 .CountAsync(thanhVienDuAn => thanhVienDuAn.QuyenDuAn.DuAnId == id);
        }
    }
}
