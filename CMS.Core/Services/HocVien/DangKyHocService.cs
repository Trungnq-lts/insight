using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class DangKyHocService : IDangKyHocService
    {
        private readonly IRepository<DangKyHoc> _dangKyHocRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<KhoaMonHoc> _khoaMonHocRepository;
        private readonly IRepository<TienDoHoc> _tienDoHocRepository;
        private readonly IRepository<DotTuyenSinh> _dotTuyenSinhRepository;

        public DangKyHocService(IRepository<DangKyHoc> dangKyHocRepository, IRepository<HocVien> hocVienRepository, IRepository<KhoaMonHoc> khoaMonHocRepository, IRepository<TienDoHoc> tienDoHocRepository, IRepository<DotTuyenSinh> dotTuyenSinhRepository)
        {
            _dangKyHocRepository = dangKyHocRepository;
            _hocVienRepository = hocVienRepository;
            _khoaMonHocRepository = khoaMonHocRepository;
            _tienDoHocRepository = tienDoHocRepository;
            _dotTuyenSinhRepository = dotTuyenSinhRepository;
        }

        public IQueryable<DangKyHoc> GetDangKyHoc(string keywords)
        {
            var query = _dangKyHocRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {

            }
            return query;
        }

        public async Task<DangKyHoc> GetDangKyHocById(int id)
        {
            return await _dangKyHocRepository.TableUntracked.Include(x => x.KhoaHoc).Select(x => new DangKyHoc
            {
                Id = x.Id,
                HocVienId = x.HocVienId,
                KhoaHocId = x.KhoaHocId,
                LaChinhThuc = x.LaChinhThuc,
                KhoaHoc = new KhoaHoc
                {
                    TenKhoa = x.KhoaHoc.TenKhoa
                },
                HocVien = new HocVien
                {
                    HoTen = x.HocVien.HoTen
                }
            }).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task CreateDangKyHoc(DangKyHoc dangKyHoc)
        {
            if (!_dangKyHocRepository.TableUntracked.Any(x => x.HocVienId == dangKyHoc.HocVienId && x.KhoaHocId == dangKyHoc.KhoaHocId))
            {
                dangKyHoc.IsActive = true;
                dangKyHoc.NgayDangKy = DateTime.Now;
                dangKyHoc.TrungTamId = 1;
                dangKyHoc.DotTuyenSinhId = _dotTuyenSinhRepository.TableUntracked
                                                .FirstOrDefault(x => x.TuNgay.Date <= DateTime.Now.Date && DateTime.Now.Date <= x.DenNgay.Date)?.Id;   //Lấy id của đợt tuyển sinh gần nhất
                await _dangKyHocRepository.AddAsync(dangKyHoc);
                // kiểm tra đã tạo bản ghi tiến độ học chưa

                var khoaMonHoc = _khoaMonHocRepository.TableUntracked
                              .Where(x => x.KhoaHocId == dangKyHoc.KhoaHocId)
                              .OrderBy(x => x.SoThuTu)
                              .FirstOrDefault();
                if (khoaMonHoc != null)
                {
                    TienDoHoc tienDoHoc = new TienDoHoc()
                    {
                        DangKyHocId = dangKyHoc.Id,
                        MonHienTaiId = khoaMonHoc.MonHocId,
                        TyLeThanhTich = 0,
                        HocVienId = dangKyHoc.HocVienId
                    };
                    dangKyHoc.MonHienTaiId = khoaMonHoc.MonHocId;
                    await _tienDoHocRepository.AddAsync(tienDoHoc);
                }
                await _dangKyHocRepository.UpdateAsync(dangKyHoc);
            }
        }

        public async Task UpdateDangKyHoc(DangKyHoc dangKyHoc)
        {
            await _dangKyHocRepository.UpdateAsync(dangKyHoc);
        }
        public async Task DeleteDangKyHoc(int id)
        {
            var dangKyHoc = await _dangKyHocRepository.GetByIdAsync(id);
            await _dangKyHocRepository.DeleteAsync(dangKyHoc);
        }
        public IQueryable<DangKyHoc> GetGiamSatHocVien(
            int? trungTamId = null,
            string tenHocVien = null,
            int? khoaHocId = null,
            Enums.CaHoc? caHoc = null,
            int? tinhTrangBaiTap = null,
            int? lopHocId = null,
            int? baiTapDaLamTu = null,
            int? baiTapDaLamDen = null,
            int? trangThaiId = null,
            int? troGiangId = null)
        {
            var query = _dangKyHocRepository.TableUntracked
                                            .Include(x => x.HocVien)
                                            .ThenInclude(x => x.TrangThaiHocVien)
                                            //.Include(x => x.HocVien.LichHoc)
                                            //.Include(x => x.HocVien.LamBaiTap)
                                            //.Include(x => x.KhoaHoc)
                                            //.Include(x => x.KhoaHoc.KhoaMonHoc.Select(y => y.MonHoc))
                                            //.Include(x => x.KhoaHoc.KhoaMonHoc.Select(y => y.MonHoc.TienDoHoc))
                                            .Include(x => x.HocVien.PhanCongTroGiangs)
                                            .ThenInclude(x => x.TroGiang)
                                            .Include(x => x.TrungTam)

                                            .Where(x => x.IsActive);
            if (trungTamId.HasValue)
                query = query.Where(x => x.TrungTamId == trungTamId);
            if (!string.IsNullOrWhiteSpace(tenHocVien))
                query = query.Where(x => x.HocVien.HoTen.Contains(tenHocVien)
                        || x.HocVien.Sdt.Contains(tenHocVien)
                        || x.HocVien.Email.Contains(tenHocVien)
                        || x.HocVien.Account.Contains(tenHocVien)
                        || x.HocVien.LinkFaceBook.Contains(tenHocVien)
                        || x.HocVien.LinkZalo.Contains(tenHocVien)
                        || x.HocVien.LinkSkype.Contains(tenHocVien));
            if (khoaHocId.HasValue && khoaHocId != 0)
                query = query.Where(x => x.KhoaHocId == khoaHocId);
            if (caHoc.HasValue && caHoc != 0)
                query = query.Where(x => x.HocVien.LichHoc.Any(y => y.Ca == caHoc));
            if (tinhTrangBaiTap.HasValue && tinhTrangBaiTap != 0)
                query = query.Where(x => x.HocVien.LamBaiTap.Any(y => y.TinhTrang == (TinhTrangLamBaiTap)tinhTrangBaiTap
                                                                   && y.BaiTap.ChiTietMonHoc.MonHoc.KhoaMonHoc.Any(z => z.KhoaHocId == x.KhoaHocId)));
            if (lopHocId.HasValue)
                query = query.Where(x => x.LopHocId == lopHocId);
            if (trangThaiId.HasValue)
            {
                query = query.Where(x => x.HocVien.TrangThaiHocVien
                                          .OrderByDescending(x => x.NgayTao)
                                          .FirstOrDefault().TrangThaiId == trangThaiId);
            }
            if (troGiangId.HasValue)
            {
                query = query.Where(x => x.HocVien.PhanCongTroGiangs.Any(x => x.TroGiangId == troGiangId));
            }
            var res = query.Select(x => new DangKyHoc
            {
                Id = x.Id,
                HocVienId = x.HocVienId,
                KhoaHocId = x.KhoaHocId,
                HocVien = new HocVien
                {
                    Id = x.HocVien.Id,
                    HoTen = x.HocVien.HoTen,
                    LinkAnhCaNhan = x.HocVien.LinkAnhCaNhan,
                    Account = x.HocVien.Account,
                    LamBaiTap = x.HocVien.LamBaiTap.Where(y => y.BaiTap.ChiTietMonHoc.MonHoc.KhoaMonHoc.Any(z => z.KhoaHocId == x.KhoaHocId)),
                    PhanCongTroGiangs = x.HocVien.PhanCongTroGiangs
                },
                KhoaHoc = new KhoaHoc
                {
                    TenKhoa = x.KhoaHoc.TenKhoa,
                    KyHieu = x.KhoaHoc.KyHieu,
                    KhoaMonHoc = x.KhoaHoc.KhoaMonHoc,
                },
                LopHoc = x.LopHoc,
                TrungTam = x.TrungTam
            });
            if (baiTapDaLamTu.HasValue)
            {
                res = res.Where(x => x.HocVien.LamBaiTap.Count(y => y.TinhTrang != TinhTrangLamBaiTap.CHUA_LAM) >= baiTapDaLamTu);
            }
            if (baiTapDaLamDen.HasValue)
            {
                res = res.Where(x => x.HocVien.LamBaiTap.Count(y => y.TinhTrang != TinhTrangLamBaiTap.CHUA_LAM) <= baiTapDaLamDen);
            }
            return res;
        }

        public IQueryable<HocVien> GetPhanCongHocVien(int? trungTamId, int? khoaHocId, CaHoc? ca)
        {
            var query = _hocVienRepository.TableUntracked
                                         .Include(x => x.LichHoc)
                                        .Include(x => x.DangKyHoc)
                                         .Include(x => x.ThongTin)
                                         .ThenInclude(x => x.TrungTam)
                                         .AsNoTracking();
            if (trungTamId.HasValue)
                query = query.Where(x => x.ThongTin.Any(x => x.TrungTam.Id == trungTamId));

            if (khoaHocId.HasValue && khoaHocId != 0)
                query = query.Where(x => x.DangKyHoc.Any(x => x.KhoaHocId == khoaHocId));
            if (ca.HasValue && ca != 0)
                query = query.Where(x => x.LichHoc.Any(y => y.Ca == ca));
            var res = query.Select(
          x

                => new HocVien
                {
                    Id = x.Id,
                    LinkAnhCaNhan = x.LinkAnhCaNhan,
                    DangKyHoc = x.DangKyHoc != null ? x.DangKyHoc.ToList() : null,
                    ThongTin = x.ThongTin != null ? x.ThongTin.ToList() : null
                });

            return res;
        }
    }
}