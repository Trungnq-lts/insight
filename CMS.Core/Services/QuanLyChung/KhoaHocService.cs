using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class KhoaHocService : IKhoaHocService
    {
        private readonly IRepository<KhoaHoc> _khoaHocRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<DangKyHoc> _dangKyHocRepository;
        private readonly IRepository<TienDoHoc> _tienDoHocRepository;
        private readonly IRepository<KhoaMonHoc> _khoaMonHocRepository;
        private readonly IRepository<HocLieuChiTietMon> _hocLieuChiTietMonRepository;
        public KhoaHocService(IRepository<KhoaHoc> khoaHocRepository, IRepository<HocVien> hocVienRepository,
            IRepository<DangKyHoc> dangKyHocRepository,
            IRepository<TienDoHoc> tienDoHocRepository,
            IRepository<KhoaMonHoc> khoaMonHocRepository,
            IRepository<HocLieuChiTietMon> hocLieuChiTietMonRepository)
        {
            _khoaHocRepository = khoaHocRepository;
            _hocVienRepository = hocVienRepository;
            _dangKyHocRepository = dangKyHocRepository;
            _hocLieuChiTietMonRepository = hocLieuChiTietMonRepository;
            _tienDoHocRepository = tienDoHocRepository;
            _khoaMonHocRepository = khoaMonHocRepository;
        }
        public IQueryable<KhoaHoc> GetKhoaHoc(string keywords, int? trungTamId = null, bool? hienThiTrongDangKy = null)
        {
            var query = _khoaHocRepository.TableUntracked.Where(x => x.HienThi == true);

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(khoaHoc =>
                        khoaHoc.TenKhoa.Contains(keywords)
                    );
            }
            if (trungTamId.HasValue && trungTamId != 0)
                query = query.Where(x => x.TrungTamId == trungTamId);
            if (hienThiTrongDangKy.HasValue)
                query = query.Where(x => x.HienThiTrongDangKy == hienThiTrongDangKy);

            return query
                .Include(x => x.KhoaMonHoc)
                .ThenInclude(x => x.MonHoc);
        }
        public IQueryable<KhoaHoc> GetKhoaHocX(string keywords, int? trungTamId = null)
        {
            var query = _khoaHocRepository.TableUntracked.Include(x => x.KhoaMonHoc)
                .ThenInclude(x => x.MonHoc).AsQueryable();


            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(khoaHoc =>
                        khoaHoc.TenKhoa.Contains(keywords)
                    );
            }
            if (trungTamId.HasValue && trungTamId != 0)
                query = query.Where(x => x.TrungTamId == trungTamId);

            return query;
        }

        public async Task<KhoaHoc> GetKhoaHocById(int id)
        {
            return await _khoaHocRepository.GetByIdAsync(id);
        }
        public async Task<KhoaHoc> GetKhoaHocByDangKyHocId(int id)
        {
            return await _dangKyHocRepository.TableUntracked
                .Include(x => x.KhoaHoc)
                .Where(x => x.Id == id)
                .Select(y => y.KhoaHoc)
                .FirstOrDefaultAsync();
        }
        public async Task CreateKhoaHoc(KhoaHoc khoaHoc)
        {
            khoaHoc.HienThi = true;
            await _khoaHocRepository.AddAsync(khoaHoc);
        }
        public async Task UpdateKhoaHoc(KhoaHoc khoaHoc)
        {
            //khoaHoc.HienThi = true;
            await _khoaHocRepository.UpdateAsync(khoaHoc);
        }
        public async Task DeleteKhoaHoc(int id)
        {
            var khoaHoc = await _khoaHocRepository.GetByIdAsync(id);
            await _khoaHocRepository.DeleteAsync(khoaHoc);
        }

        public async Task<KhoaHoc> GetKhoaHocHocVien(int hocVienId, int dangKyHocId)
        {
            var dangKyHoc = await _dangKyHocRepository
                .TableUntracked
                .Include(x => x.KhoaHoc)
                .FirstOrDefaultAsync(x => x.Id == dangKyHocId && x.IsActive);
            if (dangKyHoc == null || dangKyHoc.HocVienId != hocVienId)
                return null;
            return dangKyHoc.KhoaHoc;
        }

        public IQueryable<DangKyHoc> GetDanhSachKhoaHocHocVien(int hocVienId, bool? isActive = null, int? trungTamId = null)
        {
            var danhSachDangKyHoc = _dangKyHocRepository.TableUntracked
                .Include(x => x.KhoaHoc)
                .ThenInclude(x => x.KhoaMonHoc)
                .Include(x => x.TrungTam)
                .Where(x => x.HocVienId == hocVienId && x.KhoaHoc.HienThi);
            if (isActive.HasValue)
                danhSachDangKyHoc = danhSachDangKyHoc.Where(x => x.IsActive == isActive);
            if (trungTamId.HasValue)
                danhSachDangKyHoc = danhSachDangKyHoc.Where(x => x.KhoaHoc.TrungTamId == trungTamId);
            return danhSachDangKyHoc;
        }
        public IQueryable<DangKyHoc> GetDanhSachKhoaHocHocVienChuaDangKy(int hocVienId, int? trungTamId = null)
        {
            var danhSachKhoaHocChuaDangKy = _khoaHocRepository.TableUntracked
                .Include(x => x.DangKyHoc)
                .Include(x => x.TrungTam)

                .Where(x => x.HienThi && !x.DangKyHoc.Any(y => y.HocVienId == hocVienId && y.IsActive));
            if (trungTamId.HasValue)
                danhSachKhoaHocChuaDangKy = danhSachKhoaHocChuaDangKy.Where(x => x.TrungTamId == trungTamId);
            danhSachKhoaHocChuaDangKy = danhSachKhoaHocChuaDangKy.Include(x => x.KhoaMonHoc).AsNoTracking();
            var res = danhSachKhoaHocChuaDangKy.Select(x => new DangKyHoc
            {
                KhoaHoc = x,
                IsActive = false,
                KhoaHocId = x.Id,
                TrungTam = x.TrungTam,
                TrungTamId = x.TrungTamId.Value
            });
            return res;
        }
        public int CalTyLeHoanThanh(DangKyHoc dangKyHoc)
        {
            var soMonHoanThanh = _tienDoHocRepository.TableUntracked
                .Count(x => x.DangKyHocId == dangKyHoc.Id && x.HocXong);
            var soMonCuaKhoaHoc = _khoaMonHocRepository.TableUntracked
                .Count(x => x.KhoaHocId == dangKyHoc.KhoaHocId);
            if (soMonCuaKhoaHoc != 0)
                return (int)((soMonHoanThanh * 1.0) / soMonCuaKhoaHoc * 100);
            else return 0;
        }
        public async Task<KhoaHoc> GetGiamSatKhoaHoc(int dangkyhocId)
        {
            var khoaHoc = _khoaHocRepository.TableUntracked;
            return await khoaHoc.SingleOrDefaultAsync(x => x.Id == dangkyhocId);
        }

        public IQueryable<HocLieuChiTietMon> GetHocLieuMon(int chiTietMonHocId, int dangKyHocId, int hocVienId, string keywords)
        {
            var dangKyHoc = _dangKyHocRepository.TableUntracked
                                                .FirstOrDefault(x => x.Id == dangKyHocId);
            if (dangKyHoc.LaChinhThuc == null || !dangKyHoc.LaChinhThuc.Value)
                return null;
            var query = _hocLieuChiTietMonRepository.TableUntracked
                .Include(x => x.ChiTietMonHoc)
                .ThenInclude(x => x.MonHoc)
                .ThenInclude(x => x.DangKyHoc)
                .Where(x => x.ChiTietMonHocId == chiTietMonHocId);
            //&& x.ChiTietMonHoc.MonHoc.DangKyHoc.Any(y => y.HocVienId == hocVienId));
            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(x => x.LoaiHocLieu.TenLoai.Contains(keywords));
            }
            return query;
        }
    }
}