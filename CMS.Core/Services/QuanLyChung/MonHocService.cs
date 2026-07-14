using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class MonHocService : IMonHocService
    {
        private readonly IRepository<MonHoc> _monHocRepository;
        private readonly IRepository<KhoaHoc> _khoaHocRepository;
        private readonly IRepository<ChiTietMonHoc> _chiTietMonHocRepository;
        private readonly IRepository<KhoaMonHoc> _khoaMonHocRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<TienDoHoc> _tienDoHocRepository;
        private readonly IRepository<DangKyHoc> _dangKyHocRepository;
        public MonHocService(IRepository<MonHoc> monHocRepository, IRepository<ChiTietMonHoc> chiTietMonHocRepository,
            IRepository<KhoaHoc> khoaHocRepository, IRepository<HocVien> hocVienRepository,
            IRepository<KhoaMonHoc> khoaMonHocRepository,
            IRepository<DangKyHoc> dangKyHocRepository)
        {
            _monHocRepository = monHocRepository;
            _khoaHocRepository = khoaHocRepository;
            _chiTietMonHocRepository = chiTietMonHocRepository;
            _hocVienRepository = hocVienRepository;
            _khoaMonHocRepository = khoaMonHocRepository;
            _dangKyHocRepository = dangKyHocRepository;
        }
        public IQueryable<MonHoc> GetMonHoc(string keywords, bool isInclude = true, int? khoaHocId = null)
        {
            var query = isInclude ? _monHocRepository.TableUntracked
                                                     //.Include(x => x.CauHoiPhongVan)
                                                     .Include(x => x.ChiTietMonHoc)
                                                     .ThenInclude(x => x.BaiTap)
                                                     .Include(x => x.KhoaMonHoc)
                                                     .ThenInclude(x => x.KhoaHoc)
                                                     .AsQueryable()
                                  : _monHocRepository.TableUntracked.AsNoTracking();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(monHoc =>
                        monHoc.TenMon.ToLower().Contains(keywords.ToLower()));
            }
            if (khoaHocId.HasValue)
                query = query.Where(x => x.KhoaMonHoc.Any(y => y.KhoaHocId == khoaHocId));

            //return query.Select(x => new MonHoc
            //{
            //    TenMon = x.TenMon,
            //    KyHieu = x.KyHieu,
            //    TrangThai = x.TrangThai,

            //});
            return query;
        }

        public async Task<MonHoc> GetMonHocById(int id)
        {
            return await _monHocRepository.
                TableUntracked.Include(x => x.KhoaMonHoc).ThenInclude(x => x.KhoaHoc).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task CreateMonHoc(MonHoc monHoc)
        {
            await _monHocRepository.AddAsync(monHoc);
        }
        public async Task UpdateMonHoc(MonHoc monHoc)
        {
            var monHocCu = _monHocRepository.TableUntracked
                .FirstOrDefault(x => x.Id == monHoc.Id);
            monHoc.TiLeCanDat = monHocCu.TiLeCanDat;
            await _monHocRepository.UpdateAsync(monHoc);
        }
        public async Task DeleteMonHoc(int id)
        {
            var monHoc = await _monHocRepository.GetByIdAsync(id);
            await _monHocRepository.DeleteAsync(monHoc);
        }

        public IQueryable<MonHoc> GetMonHocHocVien(int hocVienId, int dangKyHocId)
        {
            var dangKyHoc = _dangKyHocRepository.TableUntracked.FirstOrDefault(x => x.Id == dangKyHocId);
            if (dangKyHoc == null || dangKyHoc.HocVienId != hocVienId)
                return null;
            var monHoc = _khoaMonHocRepository.TableUntracked
                 .Include(x => x.MonHoc)
                 .ThenInclude(x => x.TienDoHoc)
                    .Where(x => x.KhoaHocId == dangKyHoc.KhoaHocId)
                    .OrderBy(x => x.SoThuTu)
                    .Select(x => new MonHoc
                    {
                        Id = x.MonHocId,
                        TenMon = x.MonHoc.TenMon,
                        GioiThieu = x.MonHoc.GioiThieu,
                        LinkIcon = x.MonHoc.LinkIcon,
                        KyHieu = x.MonHoc.KyHieu,
                        TiLeCanDat = x.MonHoc.TiLeCanDat,
                        SoNgayHoanThanh = x.MonHoc.SoNgayHoanThanh,
                        TienDoHoc = x.MonHoc.TienDoHoc.Where(x => x.DangKyHocId == dangKyHocId)
                        //
                    });
            return monHoc;
        }
        public async Task<MonHoc> GetMonHocHocVien(int hocVienId, int dangKyHocId, int monHocId)
        {
            var dangKyHoc = _dangKyHocRepository.TableUntracked.FirstOrDefault(x => x.Id == dangKyHocId);
            if (dangKyHoc == null || dangKyHoc.HocVienId != hocVienId)
                return null;
            var monHoc = await _monHocRepository.TableUntracked
                .Include(x => x.KhoaMonHoc)
                               .Where(x => x.Id == monHocId && x.KhoaMonHoc.Any(y => y.KhoaHocId == dangKyHoc.KhoaHocId))
                               .Select(x => new MonHoc
                               {
                                   Id = x.Id,
                                   TenMon = x.TenMon,
                                   LinkIcon = x.LinkIcon,
                                   KyHieu = x.KyHieu,
                               })
                               .FirstOrDefaultAsync();
            return monHoc;
        }
    }
}