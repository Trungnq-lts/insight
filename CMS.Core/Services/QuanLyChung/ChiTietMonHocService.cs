using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class ChiTietMonHocService : IChiTietMonHocService
    {
        private readonly IRepository<MonHoc> _monHocRepository;
        private readonly IRepository<ChiTietMonHoc> _chiTietMonHocRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<HocLieuChiTietMon> _hocLieuChiTietMonRepository;
        private readonly IRepository<DangKyHoc> _dangKyHocRepository;
        public ChiTietMonHocService(IRepository<ChiTietMonHoc> chiTietMonHocRepository,
                                    IRepository<HocVien> hocVienRepository,
                                    IRepository<MonHoc> monHocRepository,
                                    IRepository<HocLieuChiTietMon> hocLieuChiTietMonRepository,
                                    IRepository<DangKyHoc> dangKyHocRepository)
        {
            _chiTietMonHocRepository = chiTietMonHocRepository;
            _hocVienRepository = hocVienRepository;
            _monHocRepository = monHocRepository;
            _hocLieuChiTietMonRepository = hocLieuChiTietMonRepository;
            _dangKyHocRepository = dangKyHocRepository;
        }
        public IQueryable<ChiTietMonHoc> GetChiTietMonHoc(string keywords, int? monHocId = null)
        {
            var query = _chiTietMonHocRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(chiTietMonHoc =>
                        chiTietMonHoc.TenChiTietMonHoc.Contains(keywords)
                    );
            }
            if (monHocId.HasValue && monHocId != 0)
                query = query.Where(x => x.MonHocId == monHocId);
            return query.Select(x => new ChiTietMonHoc
            {
                TenChiTietMonHoc = x.TenChiTietMonHoc,
                Id = x.Id,
                TrangThai = x.TrangThai,
                SoBaiCanDat = x.SoBaiCanDat,
                HocLieu = x.HocLieu,
                SoThuTuHoc = x.SoThuTuHoc,
                TongSoBaiTap = x.TongSoBaiTap,
                MonHocId = x.MonHocId,
                MonHoc = new MonHoc
                {
                    KyHieu = x.MonHoc.KyHieu,
                }
            });
        }

        public async Task<ChiTietMonHoc> GetChiTietMonHocById(int id)
        {
            return await _chiTietMonHocRepository.GetByIdAsync(id);
        }
        public async Task CreateChiTietMonHoc(ChiTietMonHoc chiTietMonHoc)
        {
            var dsHocLieuCanThem = chiTietMonHoc.HocLieuChiTietMon.ToList();
            chiTietMonHoc.HocLieuChiTietMon = null;
            await _chiTietMonHocRepository.AddAsync(chiTietMonHoc);
            dsHocLieuCanThem.ForEach(x =>
            {
                x.ChiTietMonHocId = chiTietMonHoc.Id;
            });
            await _hocLieuChiTietMonRepository.AddRangeAsync(dsHocLieuCanThem);
        }
        public async Task UpdateChiTietMonHoc(ChiTietMonHoc chiTietMonHoc)
        {
            if (chiTietMonHoc.HocLieuChiTietMon != null)
            {
                var dsHocLieuCanThem = chiTietMonHoc.HocLieuChiTietMon.ToList();
                var dsHocLieuCanXoa = _hocLieuChiTietMonRepository.TableUntracked
                                       .Where(x => x.ChiTietMonHocId == chiTietMonHoc.Id
                                                && dsHocLieuCanThem.Select(y => y.LoaiHocLieuId).Distinct().Contains(x.LoaiHocLieuId))
                                       .ToList();
                dsHocLieuCanThem.ForEach(x =>
                {
                    x.ChiTietMonHocId = chiTietMonHoc.Id;
                });

                await _hocLieuChiTietMonRepository.AddRangeAsync(dsHocLieuCanThem);
                await _hocLieuChiTietMonRepository.DeleteRangeAsync(dsHocLieuCanXoa);
                chiTietMonHoc.HocLieuChiTietMon = null;
            }

            var chiTietMonHocCu = _chiTietMonHocRepository.TableUntracked
                .FirstOrDefault(x => x.Id == chiTietMonHoc.Id);
            chiTietMonHoc.SoBaiCanDat = chiTietMonHocCu.SoBaiCanDat;
            chiTietMonHoc.TongSoBaiTap = chiTietMonHocCu.TongSoBaiTap;
            await _chiTietMonHocRepository.UpdateAsync(chiTietMonHoc);
        }
        public async Task DeleteChiTietMonHoc(int id)
        {
            var chiTietMonHoc = await _chiTietMonHocRepository.GetByIdAsync(id);
            await _chiTietMonHocRepository.DeleteAsync(chiTietMonHoc);
        }

        public IQueryable<ChiTietMonHoc> GetChiTietMonHocHocVien(int hocVienId, int dangKyHocId, int monHocId)
        {
            if (!_dangKyHocRepository.TableUntracked
                                     .Include(x => x.TienDoHoc)
                                     .Any(x => x.Id == dangKyHocId
                                     && x.HocVienId == hocVienId
                                     && x.TienDoHoc.Any(y => y.MonHienTaiId == monHocId)
                                     && x.IsActive))
            {
                return null;
            }
            var chiTietMonHoc = _chiTietMonHocRepository.TableUntracked
                                       .Include(x => x.MonHoc)
                                       .Include(x => x.HocLieuChiTietMon)
                                       .Where(x => x.MonHocId == monHocId)
                                       .Select(x => new ChiTietMonHoc
                                       {
                                           Id = x.Id,
                                           MonHocId = x.MonHocId,
                                           MonHoc = new MonHoc
                                           {
                                               KyHieu = x.MonHoc.KyHieu,
                                               TenMon = x.MonHoc.TenMon,
                                           },
                                           SoThuTuHoc = x.SoThuTuHoc,
                                           TenChiTietMonHoc = x.TenChiTietMonHoc,
                                           SoBaiCanDat = x.SoBaiCanDat,
                                           TongSoBaiTap = x.TongSoBaiTap,
                                           HocLieu = x.HocLieu,
                                           VideoBaiGiangId = x.VideoBaiGiangId,
                                           HocLieuChiTietMon = x.HocLieuChiTietMon.ToList()
                                       });
            return chiTietMonHoc;
        }


    }
}