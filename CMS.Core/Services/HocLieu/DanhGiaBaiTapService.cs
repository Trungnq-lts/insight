using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class DanhGiaBaiTapService : IDanhGiaBaiTapService
    {
        private readonly IRepository<DanhGiaBaiTap> _danhGiaBaiTapRepository;
        private readonly IRepository<BaiTap> _baiTapRepository;
        public DanhGiaBaiTapService(
            IRepository<DanhGiaBaiTap> danhGiaBaiTapRepository,
            IRepository<BaiTap> baiTapRepository)
        {
            _danhGiaBaiTapRepository = danhGiaBaiTapRepository;
            _baiTapRepository = baiTapRepository;
        }
        public IQueryable<DanhGiaBaiTap> GetDanhGiaBaiTap(int baiTapId)
        {
            var query = _danhGiaBaiTapRepository.TableUntracked
                                    .Include(x => x.HocVien)
                                    .Where(x => x.BaiTapId == baiTapId)
                                    .OrderByDescending(x => x.ThoiGianDanhGia)
                                    .AsNoTracking();
            return query;
        }

        public async Task<DanhGiaBaiTap> GetDanhGiaBaiTapById(int id)
        {
            return await _danhGiaBaiTapRepository.GetByIdAsync(id);
        }

        public async Task<DanhGiaBaiTap> GetDanhGiaBaiTapCuaToi(int baiTapId, int hocVienId)
        {
            var danhGia = await _danhGiaBaiTapRepository.TableUntracked
                        .FirstOrDefaultAsync(x => x.BaiTapId == baiTapId
                                               && x.HocVienId == hocVienId);
            if (danhGia == null)
            {
                return new DanhGiaBaiTap()
                {
                    Id = 0,
                    HocVienId = null,
                    BaiTapId = baiTapId,
                    TieuDe = null,
                    NoiDung = null,
                    DiemDanhGia = null,
                    ThoiGianDanhGia = new System.DateTime(2020, 1, 1)
                };
            }
            else return danhGia;
        }
        public async Task CreateDanhGiaBaiTap(DanhGiaBaiTap danhGiaBaiTap, int hocVienId)
        {
            var danhGiaHienTai = _danhGiaBaiTapRepository.TableUntracked
                .FirstOrDefault(x => x.BaiTapId == danhGiaBaiTap.BaiTapId
                                  && x.HocVienId == hocVienId);
            if (danhGiaHienTai == null)
            {
                danhGiaBaiTap.HocVienId = hocVienId;
                danhGiaBaiTap.ThoiGianDanhGia = DateTime.Now;
                await _danhGiaBaiTapRepository.AddAsync(danhGiaBaiTap);
            }
            else
            {
                danhGiaBaiTap.ThoiGianDanhGia = DateTime.Now;
                await _danhGiaBaiTapRepository.UpdateAsync(danhGiaBaiTap);
            }
            var baiTap = _baiTapRepository.TableUntracked.FirstOrDefault(x => x.Id == danhGiaBaiTap.BaiTapId);
            if (baiTap != null)
            {
                var countRate = _danhGiaBaiTapRepository.TableUntracked.Count(x => x.BaiTapId == danhGiaBaiTap.BaiTapId);
                var totalRate = _danhGiaBaiTapRepository.TableUntracked
                                        .Where(x => x.BaiTapId == danhGiaBaiTap.BaiTapId)
                                        .Sum(x => x.DiemDanhGia);
                if (countRate != 0)
                {
                    baiTap.DiemDanhGiaTrungBinh = Math.Round((totalRate / countRate).Value, 1);
                    await _baiTapRepository.UpdateAsync(baiTap);
                }
            }
        }
        public async Task UpdateDanhGiaBaiTap(DanhGiaBaiTap danhGiaBaiTap)
        {
            await _danhGiaBaiTapRepository.UpdateAsync(danhGiaBaiTap);
        }
        public async Task DeleteDanhGiaBaiTap(int id)
        {
            var danhGiaBaiTap = await _danhGiaBaiTapRepository.GetByIdAsync(id);
            await _danhGiaBaiTapRepository.DeleteAsync(danhGiaBaiTap);
        }
        public async Task DeleteDanhGiaBaiTapByHocVienId(int hocVienId)
        {
            var danhSachDanhGiaCuaToi = _danhGiaBaiTapRepository.TableUntracked.Where(x => x.HocVienId == hocVienId)?.ToList();
            if (danhSachDanhGiaCuaToi != null || danhSachDanhGiaCuaToi.Count != 0)
            {
                foreach (var danhGia in danhSachDanhGiaCuaToi)
                {
                    await _danhGiaBaiTapRepository.DeleteAsync(danhGia);
                    var baiTap = await _baiTapRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == danhGia.BaiTapId);
                    if (baiTap != null)
                    {
                        var countRate = _danhGiaBaiTapRepository.TableUntracked.Count(x => x.BaiTapId == danhGia.BaiTapId);
                        var totalRate = _danhGiaBaiTapRepository.TableUntracked
                                                .Where(x => x.BaiTapId == danhGia.BaiTapId)
                                                .Sum(x => x.DiemDanhGia);
                        if (countRate != 0)
                        {
                            baiTap.DiemDanhGiaTrungBinh = Math.Round((totalRate / countRate).Value, 1);
                            await _baiTapRepository.UpdateAsync(baiTap);
                        }
                    }
                }
            }
        }
    }
}