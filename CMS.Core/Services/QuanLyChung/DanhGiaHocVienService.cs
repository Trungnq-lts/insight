using CMS.Core.DTOs;
using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class DanhGiaHocVienService : IDanhGiaHocVienService
    {
        private readonly IRepository<DanhGiaHocVien> _DanhGiaHocVienRepository;
        private readonly IRepository<TapTrung> _TapTrungRepository;
        private readonly IRepository<ChiuKho> _ChiuKhoRepository;
        private readonly IRepository<DamMe> _DamMeRepository;
        private readonly IRepository<TuHoc> _TuHocRepository;
        private readonly IRepository<GioGiac> _GioGiacRepository;
        private readonly IRepository<TocDo> _TocDoRepository;
        private readonly IRepository<MaNguon> _MaNguonRepository;
        private readonly IRepository<TuDuy> _TuDuyRepository;
        private readonly IRepository<HopTac> _HopTacRepository;
        private readonly IRepository<KhaNangTuongTac> _KhaNangTuongTacRepository;
        private readonly IRepository<SuPham> _SuPhamRepository;
        private readonly IRepository<DangKyHoc> _DangKyHocRepository;
        public DanhGiaHocVienService(
        IRepository<DanhGiaHocVien> danhGiaHocVienRepository,
        IRepository<TapTrung> tapTrungRepository,
        IRepository<ChiuKho> chiuKhoRepository,
        IRepository<DamMe> damMeRepository,
        IRepository<TuHoc> tuHocRepository,
        IRepository<GioGiac> gioGiacRepository,
        IRepository<TocDo> tocDoRepository,
        IRepository<MaNguon> maNguonRepository,
        IRepository<TuDuy> tuDuyRepository,
        IRepository<HopTac> hopTacRepository,
        IRepository<KhaNangTuongTac> khaNangTuongTacRepository,
        IRepository<SuPham> suPhamRepository,
        IRepository<DangKyHoc> dangKyHocRepository)
        {
            _DanhGiaHocVienRepository = danhGiaHocVienRepository;
            _TapTrungRepository = tapTrungRepository;
            _ChiuKhoRepository = chiuKhoRepository;
            _DamMeRepository = damMeRepository;
            _TuHocRepository = tuHocRepository;
            _GioGiacRepository = gioGiacRepository;
            _TocDoRepository = tocDoRepository;
            _MaNguonRepository = maNguonRepository;
            _TuDuyRepository = tuDuyRepository;
            _HopTacRepository = hopTacRepository;
            _KhaNangTuongTacRepository = khaNangTuongTacRepository;
            _SuPhamRepository = suPhamRepository;
            _DangKyHocRepository = dangKyHocRepository;
        }
        public IQueryable<DanhGiaHocVien> GetDanhGiaHocVien(string keywords = null)
        {
            var query = _DanhGiaHocVienRepository.TableUntracked;
            if (keywords.HasValue())
            {
                query = query
                  .Where(DanhGiaHocVien =>
                      DanhGiaHocVien.NhanXetTroGiang.Contains(keywords)
                  );
            }
            return query;
        }
        public async Task<DanhGiaHocVien> GetDanhGiaHocVienById(int id)
        {
            return await _DanhGiaHocVienRepository.GetByIdAsync(id);
        }
        public async Task CreateDanhGiaHocVien(DanhGiaHocVien DanhGiaHocVien)
        {
            await _DanhGiaHocVienRepository.AddAsync(DanhGiaHocVien);
        }
        public async Task UpdateDanhGiaHocVien(DanhGiaHocVien DanhGiaHocVien)
        {
            await _DanhGiaHocVienRepository.UpdateAsync(DanhGiaHocVien);
        }
        public async Task DeleteDanhGiaHocVien(int id)
        {
            var DanhGiaHocVien = await _DanhGiaHocVienRepository.GetByIdAsync(id);
            await _DanhGiaHocVienRepository.DeleteAsync(DanhGiaHocVien);
        }
        public async Task<DanhGiaHocVien> GetDanhGiaHocVienByHocVienId(int hocVienId)
        {
            if (!_DanhGiaHocVienRepository.TableUntracked.Any(c => c.HocVienId == hocVienId && c.ThoiGian.Month == DateTime.Now.Month))
            {
                var obj = new DanhGiaHocVien()
                {
                    NhanXetTroGiang = "Good",
                    ThoiGian = DateTime.Now,
                    NhanXetEdu = "Good",
                    HocVienId = hocVienId,
                };
                await _DanhGiaHocVienRepository.AddAsync(obj);
                return obj;
            }
            else
            {
                var result = await _DanhGiaHocVienRepository.TableUntracked
                    .Include(c => c.TapTrung)
                    .Include(c => c.ChiuKho)
                    .Include(c => c.DamMe)
                    .Include(c => c.TuHoc)
                    .Include(c => c.GioGiac)
                    .Include(c => c.TocDo)
                    .Include(c => c.MaNguon)
                    .Include(c => c.TuDuy)
                    .Include(c => c.HopTac)
                    .Include(c => c.KhaNangTuongTac)
                    .Include(c => c.SuPham)
                    .FirstOrDefaultAsync(c => c.HocVienId == hocVienId && c.ThoiGian.Month == DateTime.Now.Month);
                return result;
            }
        }

        public async Task<List<TongHopDanhGiaHocVienMonthDTO>> GetDanhGiaHocVienByHocVienIdForMonth(int hocVienId)
        {
            List<TongHopDanhGiaHocVienMonthDTO> result = new List<TongHopDanhGiaHocVienMonthDTO>();
            if(!_DangKyHocRepository.TableUntracked.Any(c => c.HocVienId == hocVienId))
            {
                return new List<TongHopDanhGiaHocVienMonthDTO>();
            }    
            var ngayBatDau = _DangKyHocRepository.TableUntracked.Where(c => c.HocVienId == hocVienId).Min(c => c.NgayDangKy);
            var end = DateTime.Now.Date;
            while (true)
            {
                if (end.Date < ngayBatDau.Date)
                {
                    break;
                }
                var start = new DateTime(end.Year, end.Month, 1).Date;
                if (start.Date < ngayBatDau.Date)
                {
                    start = ngayBatDau.Date;
                }
                if (!_DanhGiaHocVienRepository.TableUntracked.Any(c => c.HocVienId == hocVienId && c.ThoiGian.Date >= start.Date && c.ThoiGian.Date <= end.Date))
                {
                    var obj = new DanhGiaHocVien()
                    {
                        NhanXetTroGiang = "Good",
                        ThoiGian = end,
                        NhanXetEdu = "Good",
                        HocVienId = hocVienId,
                    };
                    await _DanhGiaHocVienRepository.AddAsync(obj);
                    result.Add(new TongHopDanhGiaHocVienMonthDTO()
                    {
                        Start = start,
                        End = end,
                        DanhGiaHocVien = obj
                    });
                }
                else
                {
                    var obj = await _DanhGiaHocVienRepository.TableUntracked
                        .Include(c => c.TapTrung)
                        .Include(c => c.ChiuKho)
                        .Include(c => c.DamMe)
                        .Include(c => c.TuHoc)
                        .Include(c => c.GioGiac)
                        .Include(c => c.TocDo)
                        .Include(c => c.MaNguon)
                        .Include(c => c.TuDuy)
                        .Include(c => c.HopTac)
                        .Include(c => c.KhaNangTuongTac)
                        .Include(c => c.SuPham)
                        .FirstOrDefaultAsync(c => c.HocVienId == hocVienId && c.ThoiGian.Date >= start.Date && c.ThoiGian.Date <= end.Date);
                    result.Add(new TongHopDanhGiaHocVienMonthDTO()
                    {
                        Start = start,
                        End = end,
                        DanhGiaHocVien = obj
                    });
                }
                end = start.Date.AddDays(-1).Date;
            }
            return result;
        }

        public IQueryable<TapTrung> GetTapTrung()
        {
            var query = _TapTrungRepository.TableUntracked;
            return query;
        }

        public IQueryable<ChiuKho> GetChiuKho()
        {
            var query = _ChiuKhoRepository.TableUntracked;
            return query;
        }

        public IQueryable<DamMe> GetDamMe()
        {
            var query = _DamMeRepository.TableUntracked;
            return query;
        }

        public IQueryable<TuHoc> GetTuHoc()
        {
            var query = _TuHocRepository.TableUntracked;
            return query;
        }

        public IQueryable<GioGiac> GetGioGiac()
        {
            var query = _GioGiacRepository.TableUntracked;
            return query;
        }

        public IQueryable<TocDo> GetTocDo()
        {
            var query = _TocDoRepository.TableUntracked;
            return query;
        }

        public IQueryable<MaNguon> GetMaNguon()
        {
            var query = _MaNguonRepository.TableUntracked;
            return query;
        }

        public IQueryable<TuDuy> GetTuDuy()
        {
            var query = _TuDuyRepository.TableUntracked;
            return query;
        }

        public IQueryable<HopTac> GetHopTac()
        {
            var query = _HopTacRepository.TableUntracked;
            return query;
        }

        public IQueryable<KhaNangTuongTac> GetKhaNangTuongTac()
        {
            var query = _KhaNangTuongTacRepository.TableUntracked;
            return query;
        }

        public IQueryable<SuPham> GetSuPham()
        {
            var query = _SuPhamRepository.TableUntracked;
            return query;
        }

        public async Task DanhGiaHocVien(int hocVienId, int tapTrungId, int maNguonId, int chiuKhoId, int tuDuyId, int damMeId, int hopTacId, int tuHocId, int tuongTacId, int gioGiacId, int suPhamId, int tocDoId, string nhanXetTroGiang, string nhanXetEdu, int month, int year)
        {
            var danhGiaHocVien = await _DanhGiaHocVienRepository.TableUntracked.FirstOrDefaultAsync(c => c.HocVienId == hocVienId && c.ThoiGian.Month == month && c.ThoiGian.Year == year);
            var nextMonth = month == 12 ? new DateTime(year + 1, 1, 1).Date : new DateTime(year, month + 1, 1).Date;
            if (danhGiaHocVien == null)
            {
                var obj = new DanhGiaHocVien()
                {
                    TapTrungId = tapTrungId,
                    MaNguonId = maNguonId,
                    ChiuKhoId = chiuKhoId,
                    TuDuyId = tuDuyId,
                    DamMeId = damMeId,
                    HopTacId = hopTacId,
                    TuHocId = tuHocId,
                    KhaNangTuongTacId = tuongTacId,
                    GioGiacId = gioGiacId,
                    SuPhamId = suPhamId,
                    TocDoId = tocDoId,
                    NhanXetTroGiang = nhanXetTroGiang ?? "",
                    ThoiGian = month == DateTime.Now.Month && year == DateTime.Now.Year ? DateTime.Now: nextMonth.AddDays(-1).Date,
                    NhanXetEdu = nhanXetEdu ?? "",
                    HocVienId = hocVienId,
                };
                await _DanhGiaHocVienRepository.AddAsync(obj);
            }
            else
            {
                danhGiaHocVien.TapTrungId = tapTrungId;
                danhGiaHocVien.MaNguonId = maNguonId;
                danhGiaHocVien.ChiuKhoId = chiuKhoId;
                danhGiaHocVien.TuDuyId = tuDuyId;
                danhGiaHocVien.DamMeId = damMeId;
                danhGiaHocVien.HopTacId = hopTacId;
                danhGiaHocVien.TuHocId = tuHocId;
                danhGiaHocVien.KhaNangTuongTacId = tuongTacId;
                danhGiaHocVien.GioGiacId = gioGiacId;
                danhGiaHocVien.SuPhamId = suPhamId;
                danhGiaHocVien.TocDoId = tocDoId;
                danhGiaHocVien.NhanXetTroGiang = nhanXetTroGiang ?? "";
                danhGiaHocVien.NhanXetEdu = nhanXetEdu ?? "";
                danhGiaHocVien.ThoiGian = month == DateTime.Now.Month && year == DateTime.Now.Year ? DateTime.Now : nextMonth.AddDays(-1).Date;
                await _DanhGiaHocVienRepository.UpdateAsync(danhGiaHocVien);
            }
        }

        public async Task<object> GetDanhGiaTieuChuan()
        {
            int tapTrung = 5;
            int maNguon = 5;
            int chiuKho = 5;
            int tuDuy = 5;
            int damMe = 5;
            int hopTac = 5;
            int tuHoc = 5;
            int tuongTac = 5;
            int gioGiac = 5;
            int suPham = 5;
            int tocDo = 5;

            var tapTrungObj = await _TapTrungRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (tapTrungObj == null)
            {
                await _TapTrungRepository.AddAsync(new TapTrung()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                tapTrung = tapTrungObj.SoDiem;
            }

            var maNguonObj = await _MaNguonRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (maNguonObj == null)
            {
                await _MaNguonRepository.AddAsync(new MaNguon()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                maNguon = maNguonObj.SoDiem;
            }

            var chiuKhoObj = await _ChiuKhoRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (chiuKhoObj == null)
            {
                await _ChiuKhoRepository.AddAsync(new ChiuKho()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                chiuKho = chiuKhoObj.SoDiem;
            }

            var tuDuyObj = await _TuDuyRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (tuDuyObj == null)
            {
                await _TuDuyRepository.AddAsync(new TuDuy()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                tuDuy = tuDuyObj.SoDiem;
            }

            var damMeObj = await _DamMeRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (damMeObj == null)
            {
                await _DamMeRepository.AddAsync(new DamMe()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                damMe = damMeObj.SoDiem;
            }

            var hopTacObj = await _HopTacRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (hopTacObj == null)
            {
                await _HopTacRepository.AddAsync(new HopTac()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                hopTac = hopTacObj.SoDiem;
            }

            var tuHocObj = await _TuHocRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (tuHocObj == null)
            {
                await _TuHocRepository.AddAsync(new TuHoc()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                tuHoc = tuHocObj.SoDiem;
            }

            var tuongTacObj = await _KhaNangTuongTacRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (tuongTacObj == null)
            {
                await _KhaNangTuongTacRepository.AddAsync(new KhaNangTuongTac()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                tuongTac = tuongTacObj.SoDiem;
            }

            var gioGiacObj = await _GioGiacRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (gioGiacObj == null)
            {
                await _GioGiacRepository.AddAsync(new GioGiac()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                gioGiac = gioGiacObj.SoDiem;
            }

            var suPhamObj = await _SuPhamRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (suPhamObj == null)
            {
                await _SuPhamRepository.AddAsync(new SuPham()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                suPham = suPhamObj.SoDiem;
            }

            var tocDoObj = await _TocDoRepository.TableUntracked.FirstOrDefaultAsync(c => c.TenLoai == "Tiêu chuẩn");
            if (tocDoObj == null)
            {
                await _TocDoRepository.AddAsync(new TocDo()
                {
                    TenLoai = "Tiêu chuẩn",
                    SoDiem = 5
                });
            }
            else
            {
                tocDo = tocDoObj.SoDiem;
            }

            var result = new
            {
                tapTrung,
                chiuKho,
                damMe,
                tuHoc,
                gioGiac,
                tocDo,
                maNguon,
                tuDuy,
                hopTac,
                tuongTac,
                suPham
            };

            return result;

        }
    }
}