using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class ThongTinService : IThongTinService
    {
        private readonly IRepository<ThongTin> _thongTinRepository;
        private readonly IRepository<MucThongTin> _mucThongTinRepository;
        private readonly IRepository<TuongTac> _tuongTacRepository;

        public ThongTinService(IRepository<ThongTin> thongTinRepository,
                               IRepository<MucThongTin> mucThongTinRepository,
                               IRepository<TuongTac> tuongTacRepository)
        {
            _thongTinRepository = thongTinRepository;
            _mucThongTinRepository = mucThongTinRepository;
            _tuongTacRepository = tuongTacRepository;
        }
        public IQueryable<ThongTin> GetThongTin(string keyword, int? mucThongTinId = null)
        {
            var query = _thongTinRepository.TableUntracked
                                           .Include(x => x.MucThongTin)
                                           .Include(x => x.HocVien)
                                           .OrderByDescending(x => x.NgayDang)
                                           .Where(x => x.TrangThai)
                                           .AsNoTracking();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query
                   .Where(thongTin => thongTin.TieuDe != null && thongTin.TieuDe.ToLower().Contains(keyword.ToLower()));
            }
            if (mucThongTinId.HasValue && mucThongTinId != 0)
                query = query.Where(x => x.MucThongTinId == mucThongTinId);
            return query;
        }
        public IQueryable<ThongTin> GetAllThongTin(string keyword, int? mucThongTinId = null)
        {
            var query = _thongTinRepository.TableUntracked
                                           .Include(x => x.MucThongTin)
                                           .Include(x => x.HocVien)
                                           .OrderByDescending(x => x.NgayDang)
                                           .AsNoTracking();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query
                   .Where(thongTin => thongTin.TieuDe != null && thongTin.TieuDe.ToLower().Contains(keyword.ToLower()));
            }
            if (mucThongTinId.HasValue && mucThongTinId != 0)
                query = query.Where(x => x.MucThongTinId == mucThongTinId);
            return query;
        }
        public IQueryable<ThongTin> GetThongTinNoiBat()
        {
            var query = _thongTinRepository.TableUntracked
                            .Include(x => x.MucThongTin)
                            .Include(x => x.HocVien)
                            .Include(x => x.TuongTac)
                            .ThenInclude(x => x.HocVien)
                            .OrderByDescending(x => x.NgayDang)
                            .Where(x => x.TrangThai && x.LaNoiBat)
                            .AsNoTracking();
            var query2 = query.AsEnumerable().Select(x => new ThongTin
            {
                Id = x.Id,
                TrungTamId = x.TrungTamId,
                MucThongTinId = x.MucThongTin != null ? x.MucThongTinId : null,
                HocVienId = x.HocVien != null ? x.HocVienId : null,
                TieuDe = x.TieuDe,
                NoiDung = x.NoiDung,
                MetaImage = x.MetaImage,
                NguoiTao = x.NguoiTao,
                ThoiGianTao = x.ThoiGianTao,
                ThoiGianCapNhat = x.ThoiGianCapNhat,
                TrangThai = x.TrangThai,
                LaNoiBat = x.LaNoiBat,
                LaThongBao = x.LaThongBao,
                NgayDang = x.NgayDang,
                NgayHetHan = x.NgayHetHan,
                HocVien = x.HocVien != null ? x.HocVien : null,
                MucThongTin = x.MucThongTin != null ? x.MucThongTin : null,
                TuongTac = x.TuongTac != null ? x.TuongTac.Where(tt => !tt.isDelete) : null
            });
            return query2.AsQueryable();
        }
        public IQueryable<ThongTin> GetThongTinThongBao()
        {
            var query = _thongTinRepository.TableUntracked
                            .Include(x => x.MucThongTin)
                            .Include(x => x.HocVien)
                            .Include(x => x.TuongTac)
                            .ThenInclude(x => x.HocVien)
                            .OrderByDescending(x => x.NgayDang)
                            .Where(x => x.TrangThai && x.LaThongBao)
                            .AsNoTracking();
            var query2 = query.AsEnumerable().Select(x => new ThongTin
            {
                Id = x.Id,
                TrungTamId = x.TrungTamId,
                MucThongTinId = x.MucThongTin != null ? x.MucThongTinId : null,
                HocVienId = x.HocVien != null ? x.HocVienId : null,
                TieuDe = x.TieuDe,
                NoiDung = x.NoiDung,
                MetaImage = x.MetaImage,
                NguoiTao = x.NguoiTao,
                ThoiGianTao = x.ThoiGianTao,
                ThoiGianCapNhat = x.ThoiGianCapNhat,
                TrangThai = x.TrangThai,
                LaNoiBat = x.LaNoiBat,
                LaThongBao = x.LaThongBao,
                NgayDang = x.NgayDang,
                NgayHetHan = x.NgayHetHan,
                HocVien = x.HocVien != null ? x.HocVien : null,
                MucThongTin = x.MucThongTin != null ? x.MucThongTin : null,
                TuongTac = x.TuongTac != null ? x.TuongTac.Where(tt => !tt.isDelete) : null
            });
            return query2.AsQueryable();
        }
        public async Task<ThongTin> GetThongTinById(int id)
        {
            var thongTin = await _thongTinRepository.TableUntracked
                                              .Include(x => x.MucThongTin)
                                              .Include(x => x.HocVien)
                                              .FirstOrDefaultAsync(x => x.Id == id);
            return thongTin;
        }
        public async Task CreateThongTin(ThongTin thongTin, int? hocVienId = null)
        {
            thongTin.TrungTamId = 1;
            thongTin.HocVienId = hocVienId;
            thongTin.TrangThai = true;
            thongTin.NgayDang = DateTime.Now;
            thongTin.ThoiGianTao = DateTime.Now;
            thongTin.ThoiGianCapNhat = DateTime.Now;
            thongTin.NgayHetHan = null;
            await _thongTinRepository.AddAsync(thongTin);
        }
        public async Task<ThongTin> UpdateThongTin(ThongTin thongTin)
        {
            thongTin.ThoiGianCapNhat = DateTime.Now;
            await _thongTinRepository.UpdateAsync(thongTin);
            thongTin = _thongTinRepository.TableUntracked
                                          .Include(x => x.MucThongTin)
                                          .Include(x => x.HocVien)
                                          .FirstOrDefault(x => x.Id == thongTin.Id);
            return thongTin;
        }
        public async Task DeleteThongTin(int id)
        {
            var thongTin = await _thongTinRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == id);

            var dsTuongTac = _tuongTacRepository.TableUntracked.Where(x => x.ThongTinId == thongTin.Id);
            if (dsTuongTac != null) await _tuongTacRepository.DeleteRangeAsync(dsTuongTac);

            await _thongTinRepository.DeleteAsync(thongTin);
        }

        public async Task DeleteThongTinByHocVienId(int hocVienId)
        {
            var danhSachThongTinCuaToi = _thongTinRepository.TableUntracked.Where(x => x.HocVienId == hocVienId)?.ToList();
            if (danhSachThongTinCuaToi.Count != 0)
            {
                foreach (var thongTin in danhSachThongTinCuaToi)
                {
                    await DeleteThongTin(thongTin.Id);
                }
            }
            var danhSachTuongTacCuaToi = _tuongTacRepository.TableUntracked.Where(x => x.HocVienId == hocVienId);
            if (danhSachTuongTacCuaToi != null) await _tuongTacRepository.DeleteRangeAsync(danhSachTuongTacCuaToi);
        }
        public static string GetPrettyDate(DateTime ngayDang)
        {
            TimeSpan s = DateTime.Now.Subtract(ngayDang);

            int dayDiff = (int)s.TotalDays;

            int secDiff = (int)s.TotalSeconds;

            if (dayDiff < 0)
            {
                return null;
            }

            if (dayDiff == 0)
            {
                if (secDiff < 60)
                {
                    return "Vừa xong";
                }
                if (secDiff < 120)
                {
                    return "1 phút";
                }
                if (secDiff < 3600)
                {
                    return string.Format("{0} phút",
                        Math.Floor((double)secDiff / 60));
                }
                if (secDiff < 7200)
                {
                    return "1 giờ";
                }
                if (secDiff < 86400)
                {
                    return string.Format("{0} giờ",
                        Math.Floor((double)secDiff / 3600));
                }
            }
            if (dayDiff == 1)
            {
                return "Hôm qua";
            }
            if (dayDiff < 7)
            {
                return string.Format("{0} ngày trước",
                    dayDiff);
            }
            if (dayDiff < 30)
            {
                return string.Format("{0} tuần trước",
                    Math.Ceiling((double)dayDiff / 7));
            }
            if (dayDiff < 365)
            {
                return string.Format("{0} tháng trước",
                    Math.Ceiling((double)dayDiff / 30));
            }
            return null;
        }
        public int CountBinhLuan(int thongTinId)
        {
            return _tuongTacRepository.TableUntracked
                        .Count(x => x.ThongTinId == thongTinId && !x.isDelete);
        }
    }
}