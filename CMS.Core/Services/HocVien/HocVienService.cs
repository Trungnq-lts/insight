using CMS.Core.DTOs;
using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.Interfaces.Services.TestOnline;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class HocVienService : IHocVienService
    {
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<LichHoc> _lichHocRepository;
        private readonly IRepository<DiemDanhHocVien> _diemDanhRepository;
        private readonly IRepository<DangKyHoc> _dangKyHocRepository;
        private readonly IRepository<KhoaMonHoc> _khoaMonHocRepository;
        private readonly IRepository<TienDoHoc> _tienDoHocRepository;
        private readonly IRepository<LyDoHocVienThamGia> _lyDoHocVienThamGiaRepository;
        private readonly IRepository<TrangThaiHocVien> _trangThaiHocVienRepository;
        private readonly IRepository<DotTuyenSinh> _dotTuyenSinhRepository;
        private readonly IRepository<LamBaiTap> _lamBaiTapRepository;
        private readonly IRepository<TaiKhoanMXH> _taiKhoanMXHRepository;
        private readonly IRepository<KhoaHoc> _khoaHocRepository;
        private readonly IRepository<NguoiDungQuanTam> _nguoiDungQuanTamRepository;
        private readonly IRepository<GiamSatDiemDanh> _giamSatDiemDanhRepository;
        private readonly ITaiKhoanMXHService _taiKhoanMXHService;
        private readonly IThongTinService _thongTinService;
        private readonly IBaiThiService _baiThiService;
        private readonly IDanhGiaBaiTapService _danhGiaBaiTapService;
        private readonly IMauTinNhanService _mauTinNhanService;
        private readonly IConversationService _conversationService;
        private readonly IThanhVienDuAnService _thanhVienDuAnService;
        private readonly IPhanCongTroGiangService _phanCongTroGiangService;

        public HocVienService(IRepository<HocVien> hocVienRepository,
            IRepository<LichHoc> lichHocRepository,
            IRepository<DiemDanhHocVien> diemDanhRepository,
            IRepository<DangKyHoc> dangKyHocRepository,
            IRepository<KhoaMonHoc> khoaMonHocRepository,
            IRepository<TienDoHoc> tienDoHocRepository,
            IRepository<LyDoHocVienThamGia> lyDoHocVienThamGiaRepository,
            IRepository<TrangThaiHocVien> trangThaiHocVienRepository,
            IRepository<DotTuyenSinh> dotTuyenSinhRepository,
            IRepository<LamBaiTap> lamBaiTapRepository,
            IRepository<TaiKhoanMXH> taiKhoanMXHRepository,
            IRepository<KhoaHoc> khoaHocRepository,
            IRepository<NguoiDungQuanTam> nguoiDungQuanTamRepository,
            ITaiKhoanMXHService taiKhoanMXHService,
            IThongTinService thongTinService,
            IBaiThiService baiThiService,
            IDanhGiaBaiTapService danhGiaBaiTapService,
            IMauTinNhanService mauTinNhanService,
            IConversationService conversationService,
            IThanhVienDuAnService thanhVienDuAnService,
            IPhanCongTroGiangService phanCongTroGiangService,
            IRepository<GiamSatDiemDanh> giamSatDiemDanhRepository)
        {
            _hocVienRepository = hocVienRepository;
            _lichHocRepository = lichHocRepository;
            _diemDanhRepository = diemDanhRepository;
            _dangKyHocRepository = dangKyHocRepository;
            _khoaMonHocRepository = khoaMonHocRepository;
            _tienDoHocRepository = tienDoHocRepository;
            _lyDoHocVienThamGiaRepository = lyDoHocVienThamGiaRepository;
            _trangThaiHocVienRepository = trangThaiHocVienRepository;
            _dotTuyenSinhRepository = dotTuyenSinhRepository;
            _lamBaiTapRepository = lamBaiTapRepository;
            _taiKhoanMXHRepository = taiKhoanMXHRepository;
            _nguoiDungQuanTamRepository = nguoiDungQuanTamRepository;
            _khoaHocRepository = khoaHocRepository;
            _taiKhoanMXHService = taiKhoanMXHService;
            _thongTinService = thongTinService;
            _baiThiService = baiThiService;
            _danhGiaBaiTapService = danhGiaBaiTapService;
            _mauTinNhanService = mauTinNhanService;
            _conversationService = conversationService;
            _thanhVienDuAnService = thanhVienDuAnService;
            _phanCongTroGiangService = phanCongTroGiangService;
            _giamSatDiemDanhRepository = giamSatDiemDanhRepository;
        }
        public IQueryable<HocVien> GetHocVien(
            string keywords = null,
            int? trungTamId = null,
            int? khoaHocId = null,
            int? lopHocId = null,
            int? trangThaiId = null,
            bool? goiHocChinhThuc = null,
            bool? hinhThucHocOnline = null,
            int? goiHoc = null,
            int? dotTuyenSinhId = null)
        {
            var query = _hocVienRepository.TableUntracked
                .Include(x => x.DangKyHoc)
                .ThenInclude(x => x.TrungTam)
                .Include(x => x.DangKyHoc)
                .ThenInclude(x => x.KhoaHoc)
                .Include(x => x.DangKyHoc)
                .ThenInclude(x => x.LopHoc)
                .Include(x => x.TrangThaiHocVien)
                .ThenInclude(x => x.TrangThai)
                .Include(x => x.LyDoHocVienThamGia)
                .ThenInclude(x => x.LyDoThamGia)
                .Where(x => true);

            if (keywords.HasValue())
            {
                keywords = keywords.ToLower();
                query = query
                    .Where(hocVien =>
                        hocVien.HoTen.ToLower().Contains(keywords)
                        || hocVien.Sdt.ToLower().Contains(keywords)
                        || hocVien.Email.ToLower().Contains(keywords)
                        || hocVien.Account.ToLower().Contains(keywords)
                    );
            }
            if (trungTamId.HasValue)
            {
                query = query.Where(x => x.DangKyHoc.Any(y => y.TrungTamId == trungTamId));
            }
            if (khoaHocId.HasValue)
            {
                query = query.Where(x => x.DangKyHoc.Any(y => y.KhoaHocId == khoaHocId));
            }
            if (lopHocId.HasValue)
            {
                query = query.Where(x => x.DangKyHoc.Any(y => y.LopHocId == lopHocId));
            }
            if (trangThaiId.HasValue)
            {
                query = query.Where(x => x.TrangThaiHocVien.OrderByDescending(x => x.NgayTao).FirstOrDefault().TrangThaiId == trangThaiId);
            }
            if (goiHocChinhThuc.HasValue)
            {
                query = query.Where(x => x.DangKyHoc.Any(y => y.LaChinhThuc == goiHocChinhThuc));
            }
            if (hinhThucHocOnline.HasValue)
            {
                query = query.Where(x => x.DangKyHoc.Any(y => y.LaOnline == hinhThucHocOnline));
            }
            if (goiHoc.HasValue)
            {
                switch (goiHoc)
                {
                    case 1:
                        query = query.Where(x => x.DangKyHoc.Any(y => y.GiaGoiChuongTrinh == 5000000));
                        break;
                    case 2:
                        query = query.Where(x => x.DangKyHoc.Any(y => y.GiaGoiChuongTrinh == 7000000));
                        break;
                    case 3:
                        query = query.Where(x => x.DangKyHoc.Any(y => y.GiaGoiChuongTrinh == 8000000));
                        break;
                    case 4:
                        query = query.Where(x => x.DangKyHoc.Any(y => y.GiaGoiChuongTrinh == 10000000));
                        break;
                }
            }
            if (dotTuyenSinhId.HasValue)
            {
                query = query.Where(x => x.DangKyHoc.Any(y => y.DotTuyenSinhId == dotTuyenSinhId));
            }
            return query
                .OrderByDescending(x => x.Id);
        }

        public IQueryable<HocVien> GetHocVienOnline(List<string> userOnlines, string keywords = null)
        {
            var query = _hocVienRepository.TableUntracked.Where(x => userOnlines.Contains(x.Account));

            if (keywords.HasValue())
            {
                keywords = keywords.ToLower();
                query = query
                    .Where(hocVien =>
                        hocVien.HoTen.ToLower().Contains(keywords)
                        || hocVien.Sdt.ToLower().Contains(keywords)
                        || hocVien.Email.ToLower().Contains(keywords)
                        || hocVien.Account.ToLower().Contains(keywords)
                    );
            }
            return query.AsNoTracking();
        }

        public async Task<HocVien> GetHocVienById(int id)
        {
            return await _hocVienRepository.TableUntracked
                                           .Include(x => x.DangKyHoc)
                                           .Include(x => x.LamBaiTap)
                                           .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<ServiceResult> CreateHocVien(HocVien hocVien)
        {
            if (_hocVienRepository.TableUntracked.Any(x => x.Email == hocVien.Email))
                return ServiceResult.Failed("Email đã được sử dụng");
            if (_hocVienRepository.TableUntracked.Any(x => x.Account == hocVien.Account))
                return ServiceResult.Failed("Account đã được sử dụng");
            if (!hocVien.LichHoc.IsNullOrEmpty())
            {
                foreach (var lich in hocVien.LichHoc)
                {
                    lich.IsActive = true;
                    lich.ThoiGianDangKy = DateTime.Now;
                    lich.ThoiGianCapNhat = DateTime.Now;
                }
            }
            var danhSachDangKyHoc = hocVien.DangKyHoc;
            hocVien.DangKyHoc = null;
            var danhSachTrangThaiHocVien = hocVien.TrangThaiHocVien;
            hocVien.TrangThaiHocVien = null;
            await _hocVienRepository.AddAsync(hocVien);
            if (!danhSachDangKyHoc.IsNullOrEmpty())
            {
                foreach (var dangKyHoc in danhSachDangKyHoc)
                {
                    if (!_dangKyHocRepository.TableUntracked.Any(x => x.HocVienId == hocVien.Id && x.KhoaHocId == dangKyHoc.KhoaHocId))
                    {
                        dangKyHoc.TrungTam = null;
                        dangKyHoc.HocVienId = hocVien.Id;
                        await _dangKyHocRepository.AddAsync(dangKyHoc);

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
                                HocVienId = hocVien.Id
                            };
                            dangKyHoc.MonHienTaiId = khoaMonHoc.MonHocId;
                            await _dangKyHocRepository.UpdateAsync(dangKyHoc);
                            await _tienDoHocRepository.AddAsync(tienDoHoc);
                        }
                    }
                }
            }
            if (!danhSachTrangThaiHocVien.IsNullOrEmpty())
            {
                foreach (var trangThaiHocVien in danhSachTrangThaiHocVien)
                {
                    trangThaiHocVien.HocVienId = hocVien.Id;
                    await _trangThaiHocVienRepository.AddAsync(trangThaiHocVien);
                }
            }
            if (!_taiKhoanMXHRepository.TableUntracked.Any(x => x.TenTaiKhoan == hocVien.Account))
            {
                var taiKhoanMxh = new TaiKhoanMXH()
                {
                    HocVienId = hocVien.Id,
                    LinkAnhBia = null,
                    LinkAnhDaiDien = null,
                    TenTaiKhoan = hocVien.Account,
                    BietDanh = null,
                    TieuSuCaNhan = null
                };
                await _taiKhoanMXHRepository.AddAsync(taiKhoanMxh);
            }
            return ServiceResult.Success;
        }
        public async Task<ServiceResult> CreateHocVienExternalLogin(HocVien hocVien)
        {
            if (_hocVienRepository.TableUntracked.Any(x => x.Email == hocVien.Email))
                return ServiceResult.Failed("Email đã được sử dụng");
            if (_hocVienRepository.TableUntracked.Any(x => x.Account == hocVien.Account))
                return ServiceResult.Failed("Account đã được sử dụng");
            await _hocVienRepository.AddAsync(hocVien);

            var trangThaiHocVien = new TrangThaiHocVien()
            {
                HocVienId = hocVien.Id,
                TrangThaiId = 11,//Id của đăng ký bằng FB, GG
                NgayTao = DateTime.Now
            };
            await _trangThaiHocVienRepository.AddAsync(trangThaiHocVien);
            if (!_taiKhoanMXHRepository.TableUntracked.Any(x => x.TenTaiKhoan == hocVien.Account))
            {
                var taiKhoanMxh = new TaiKhoanMXH()
                {
                    HocVienId = hocVien.Id,
                    LinkAnhBia = null,
                    LinkAnhDaiDien = null,
                    TenTaiKhoan = hocVien.Account,
                    BietDanh = null,
                    TieuSuCaNhan = null
                };
                await _taiKhoanMXHRepository.AddAsync(taiKhoanMxh);
            }
            return ServiceResult.Success;
        }
        public async Task<ServiceResult> UpdateThongTinHocVien(HocVien hocVien)
        {
            var lichHocCu = _lichHocRepository.TableUntracked
                .Where(x => x.HocVienId == hocVien.Id && x.IsActive)
                .ToList();
            if (!hocVien.LichHoc.IsNullOrEmpty())
            {
                foreach (var lich in hocVien.LichHoc)
                {
                    if (!lichHocCu.Any(x => x.Ca == lich.Ca
                                        && x.Thu == lich.Thu
                                        && x.IsActive))
                    {
                        LichHoc lichHoc = new LichHoc()
                        {
                            HocVienId = hocVien.Id,
                            Ca = lich.Ca,
                            Thu = lich.Thu,
                            IsActive = true,
                            ThoiGianDangKy = DateTime.Now,
                            ThoiGianCapNhat = DateTime.Now
                        };
                        await _lichHocRepository.AddAsync(lichHoc);
                    }
                }
                foreach (var lich in lichHocCu)
                {
                    if (!hocVien.LichHoc.Any(x => x.Ca == lich.Ca
                                        && x.Thu == lich.Thu
                                        && lich.IsActive))
                    {
                        lich.IsActive = false;
                        lich.ThoiGianCapNhat = DateTime.Now;
                        await _lichHocRepository.UpdateAsync(lich);
                    }
                }
                hocVien.LichHoc = null;
            }

            hocVien.DaDienDu = true;
            if (!_taiKhoanMXHRepository.TableUntracked.Any(x => x.TenTaiKhoan == hocVien.Account))
            {
                var taiKhoanMxh = new TaiKhoanMXH()
                {
                    HocVienId = hocVien.Id,
                    LinkAnhBia = null,
                    LinkAnhDaiDien = null,
                    TenTaiKhoan = hocVien.Account,
                    BietDanh = null,
                    TieuSuCaNhan = null
                };
                await _taiKhoanMXHRepository.AddAsync(taiKhoanMxh);
            }
            await _hocVienRepository.UpdateAsync(hocVien);
            return ServiceResult.Success;

        }
        public async Task<ServiceResult> UpdateHocVien(HocVien hocVien)
        {
            var lichHocCu = _lichHocRepository.TableUntracked
                .Where(x => x.HocVienId == hocVien.Id && x.IsActive)
                .ToList();
            if (!hocVien.LichHoc.IsNullOrEmpty())
            {
                foreach (var lich in hocVien.LichHoc)
                {
                    if (!lichHocCu.Any(x => x.Ca == lich.Ca
                                        && x.Thu == lich.Thu
                                        && x.IsActive))
                    {
                        LichHoc lichHoc = new LichHoc()
                        {
                            HocVienId = hocVien.Id,
                            Ca = lich.Ca,
                            Thu = lich.Thu,
                            IsActive = true,
                            ThoiGianDangKy = DateTime.Now,
                            ThoiGianCapNhat = DateTime.Now
                        };
                        await _lichHocRepository.AddAsync(lichHoc);
                    }
                }
                foreach (var lich in lichHocCu)
                {
                    if (!hocVien.LichHoc.Any(x => x.Ca == lich.Ca
                                        && x.Thu == lich.Thu
                                        && lich.IsActive))
                    {
                        lich.IsActive = false;
                        lich.ThoiGianCapNhat = DateTime.Now;
                        await _lichHocRepository.UpdateAsync(lich);
                    }
                }
                hocVien.LichHoc = null;
            }

            if (hocVien.DangKyHoc.IsNullOrEmpty())
            {
                var danhSachDangKyHocHienTai = _dangKyHocRepository.TableUntracked.Where(x => x.HocVienId == hocVien.Id && x.IsActive == true);
                foreach (var dangKyHoc in danhSachDangKyHocHienTai)
                {
                    dangKyHoc.IsActive = false;
                    await _dangKyHocRepository.UpdateAsync(dangKyHoc);
                }
            }
            else
            {
                var danhSachDangKyHocHienTai = _dangKyHocRepository.TableUntracked.Where(x => x.HocVienId == hocVien.Id).ToList();
                foreach (var dangKyHoc in danhSachDangKyHocHienTai)
                {
                    if (!hocVien.DangKyHoc.Any(x => x.KhoaHocId == dangKyHoc.KhoaHocId))
                    {
                        dangKyHoc.IsActive = false;
                    }
                    else
                    {
                        var dangKyHocMoi = hocVien.DangKyHoc.FirstOrDefault(x => x.KhoaHocId == dangKyHoc.KhoaHocId);
                        dangKyHoc.IsActive = dangKyHocMoi.IsActive;
                        dangKyHoc.NgayDangKy = dangKyHocMoi.NgayDangKy;
                        dangKyHoc.NgayDuKienHoanThanh = dangKyHocMoi.NgayDuKienHoanThanh;
                        dangKyHoc.DongHocPhi = dangKyHocMoi.DongHocPhi;
                        dangKyHoc.NgayDongHocPhi = dangKyHocMoi.NgayDongHocPhi;
                        dangKyHoc.NgayHenDong = dangKyHocMoi.NgayHenDong;
                        dangKyHoc.SoTienDaDong = dangKyHocMoi.SoTienDaDong;
                        dangKyHoc.TrungTamId = dangKyHocMoi.TrungTamId;
                        dangKyHoc.GhiChu = dangKyHocMoi.GhiChu;
                        dangKyHoc.DotTuyenSinhId = dangKyHocMoi.DotTuyenSinhId;
                        dangKyHoc.LopHocId = dangKyHocMoi.LopHocId;
                        dangKyHoc.DangHocId = dangKyHocMoi.DangHocId;
                        dangKyHoc.LaChinhThuc = dangKyHocMoi.LaChinhThuc;
                        dangKyHoc.LaOnline = dangKyHocMoi.LaOnline;
                        dangKyHoc.GiaGoiChuongTrinh = dangKyHocMoi.GiaGoiChuongTrinh;
                    }
                    await _dangKyHocRepository.UpdateAsync(dangKyHoc);
                }
                foreach (var dangKyHoc in hocVien.DangKyHoc)
                {
                    if (!danhSachDangKyHocHienTai.Any(x => x.KhoaHocId == dangKyHoc.KhoaHocId))
                    {
                        dangKyHoc.TrungTam = null;
                        dangKyHoc.HocVienId = hocVien.Id;
                        await _dangKyHocRepository.AddAsync(dangKyHoc);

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
                                HocVienId = hocVien.Id
                            };
                            dangKyHoc.MonHienTaiId = khoaMonHoc.MonHocId;
                            await _dangKyHocRepository.UpdateAsync(dangKyHoc);
                            await _tienDoHocRepository.AddAsync(tienDoHoc);
                        }
                    }
                }
            }

            // trang thai hoc vien
            if (hocVien.TrangThaiHocVien.IsNullOrEmpty())
            {
                var danhSachTrangThaiHocHienTai = _trangThaiHocVienRepository.TableUntracked.Where(x => x.HocVienId == hocVien.Id);
                await _trangThaiHocVienRepository.DeleteRangeAsync(danhSachTrangThaiHocHienTai);
            }
            else
            {
                var danhSachThaiHocVienHienTai = _trangThaiHocVienRepository.TableUntracked.Where(x => x.HocVienId == hocVien.Id).ToList();
                var danhSachThaiHocVienHienDelete = new List<TrangThaiHocVien>();
                foreach (var trangThaiHocVien in danhSachThaiHocVienHienTai)
                {
                    if (!hocVien.TrangThaiHocVien.Any(x => x.Id == trangThaiHocVien.Id))
                    {
                        danhSachThaiHocVienHienDelete.Add(trangThaiHocVien);
                    }
                    else
                    {
                        var trangThaiHocVienMoi = hocVien.TrangThaiHocVien.FirstOrDefault(x => x.Id == trangThaiHocVien.Id);
                        trangThaiHocVien.NgayTao = trangThaiHocVienMoi.NgayTao;
                        trangThaiHocVien.TrangThaiId = trangThaiHocVienMoi.TrangThaiId;
                        trangThaiHocVien.GhiChu = trangThaiHocVienMoi.GhiChu;
                        trangThaiHocVien.TrangThai = null;
                        await _trangThaiHocVienRepository.UpdateAsync(trangThaiHocVien);
                    }
                }
                await _trangThaiHocVienRepository.DeleteRangeAsync(danhSachThaiHocVienHienDelete);
                foreach (var trangThaiHocVien in hocVien.TrangThaiHocVien)
                {
                    if (!danhSachThaiHocVienHienTai.Any(x => x.Id == trangThaiHocVien.Id))
                    {
                        trangThaiHocVien.HocVien = null;
                        trangThaiHocVien.TrangThai = null;
                        trangThaiHocVien.HocVienId = hocVien.Id;
                        await _trangThaiHocVienRepository.AddAsync(trangThaiHocVien);
                    }
                }
            }
            //Thêm tài khoản mạng xã hội
            if (!_taiKhoanMXHRepository.TableUntracked.Any(x => x.TenTaiKhoan == hocVien.Account))
            {
                var taiKhoanMxh = new TaiKhoanMXH()
                {
                    HocVienId = hocVien.Id,
                    LinkAnhBia = null,
                    LinkAnhDaiDien = null,
                    TenTaiKhoan = hocVien.Account,
                    BietDanh = null,
                    TieuSuCaNhan = null
                };
                await _taiKhoanMXHRepository.AddAsync(taiKhoanMxh);
            }
            await _hocVienRepository.UpdateAsync(hocVien);
            return ServiceResult.Success;

        }
        public async Task<ServiceResult> DeleteHocVien(int hocVienId)
        {
            var hocVien = await _hocVienRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == hocVienId);
            if (hocVien != null)
            {
                //Xóa tài khoản MXH
                await _taiKhoanMXHService.DeleteTaiKhoanMXHByHocVienId(hocVienId);

                //Xóa Thông tin và tương tác
                await _thongTinService.DeleteThongTinByHocVienId(hocVienId);

                //Xóa thông tin phân công trợ giảng
                await _phanCongTroGiangService.DeletePhanCongTroGiangByHocVienId(hocVienId);

                //Xóa đăng ký học -> xóa làm bài tập -> xóa Chi tiết tệp làm -> xóa tiến độ học
                var danhSachDangKyHoc = _dangKyHocRepository.TableUntracked.Where(x => x.HocVienId == hocVienId);
                if (danhSachDangKyHoc != null) await _dangKyHocRepository.DeleteRangeAsync(danhSachDangKyHoc);

                //Xóa bài thi
                await _baiThiService.DeleteAllBaiThiByAccount(hocVien.Account);

                //Xóa đánh giá bài tập
                await _danhGiaBaiTapService.DeleteDanhGiaBaiTapByHocVienId(hocVienId);

                //Xóa mẫu tin nhắn
                await _mauTinNhanService.DeleteMauTinNhanByHocVienId(hocVienId);

                //Xóa dữ liệu người dùng quan tâm
                var danhSachDuLieuCuaToi = _nguoiDungQuanTamRepository.TableUntracked.Where(x => x.CreatorId == hocVienId || x.UpdaterId == hocVienId);
                if (danhSachDuLieuCuaToi != null) await _nguoiDungQuanTamRepository.DeleteRangeAsync(danhSachDuLieuCuaToi);

                //Xóa dữ liệu chat
                await _conversationService.DeleteAllDataByAccount(hocVien.Account);

                //Xóa dữ liệu công việc
                await _thanhVienDuAnService.DeleteThanhVienDuAnByHocVienId(hocVienId);

                await _hocVienRepository.DeleteAsync(hocVien);
                return ServiceResult.Success;
            }
            else return ServiceResult.Failed("Học viên không tồn tại");
        }
        /// <summary>
        /// KhanhTQ - Lấy lịch sử điểm danh theo học viên id
        /// </summary>
        /// <param name="hocVienId"></param>
        /// <param name="trangThaiDiemDanh"></param>
        /// <param name="tuNgay"></param>
        /// <param name="denNgay"></param>
        /// <returns></returns>
        public IQueryable<DiemDanhHocVien> GetLichSuDiemDanh(int hocVienId, int? trangThaiDiemDanh = null,
            DateTime? tuNgay = null,
            DateTime? denNgay = null)
        {
            var query = _diemDanhRepository.TableUntracked
                .Include(x => x.LichHoc)
                .Where(x => x.LichHoc.HocVienId == hocVienId)
                .AsNoTracking();
            if (trangThaiDiemDanh.HasValue)
            {
                query = query.Where(x => x.TrangThaiDiemDanh == trangThaiDiemDanh);
            }
            if (tuNgay.HasValue)
            {
                query = query.Where(x => x.ThoiGianDiemDanh >= tuNgay.Value);
            }
            if (denNgay.HasValue)
            {
                query = query.Where(x => x.ThoiGianDiemDanh <= denNgay.Value);
            }
            query = query.Include(x => x.MonHoc);
            return query;
        }

        public IQueryable<HocVien> GetDanhSachDiemDanh(string keywords,
            DateTime tuNgayDiemDanh,
            DateTime denNgayDiemDanh,
            int? trangThaiDiemDanh = null,
            int? caHoc = null,
            int? lopHocId = null,
            int? hinhThucHoc = null,
            int? trangThaiId = null,
            int? troGiangId = null)
        {
            List<LichHoc> dsNgayHoc = new List<LichHoc>();
            List<DateTime> dsNgay = new List<DateTime>();
            DateTime dt = new DateTime(tuNgayDiemDanh.Year, tuNgayDiemDanh.Month, tuNgayDiemDanh.Day);
            do
            {
                var dsLichHoc = new List<LichHoc> {
                    new LichHoc
                    {
                        Ca = CaHoc.CA_SANG,
                        ThoiGianDangKy = dt
                    },
                    new LichHoc
                    {
                        Ca = CaHoc.CA_CHIEU,
                        ThoiGianDangKy = dt
                    },
                    new LichHoc
                    {
                        Ca = CaHoc.CA_TOI,
                        ThoiGianDangKy = dt
                    }
                };
                dsNgayHoc.AddRange(dsLichHoc);
                dsNgay.Add(dt);
                dt = dt.AddDays(1);
            } while (dt <= denNgayDiemDanh);

            var query = _hocVienRepository.TableUntracked
                                          //.Include(x => x.DangKyHoc)
                                          .Include(x => x.TrangThaiHocVien)
                                          //.Where(x => x.DangKyHoc.Any(y => y.IsActive))
                                          .AsNoTracking();
            if (troGiangId.HasValue)
            {
                query = query.Include(x => x.PhanCongTroGiangs)
                             .Where(x => x.PhanCongTroGiangs.Any(y => y.TroGiangId == troGiangId));
            }

            if (trangThaiId.HasValue)
            {
                query = query.Where(x => x.TrangThaiHocVien
                                          .OrderByDescending(x => x.NgayTao)
                                          .FirstOrDefault().TrangThaiId == trangThaiId);
            }
            var query2 = query.AsEnumerable().Select(x => new HocVien
            {
                Id = x.Id,
                HoTen = x.HoTen,
                Sdt = x.Sdt,
                NgaySinh = x.NgaySinh,
                LinkAnhCaNhan = x.LinkAnhCaNhan,
                Account = x.Account,
                Email = x.Email,
                DangKyHoc = x.DangKyHoc,
                LamBaiTap = dsNgay.Select(ngay =>
                     new LamBaiTap
                     {
                         NgayHoanThanh = ngay,
                         ChiTietTepLam = _lamBaiTapRepository.TableUntracked
                            .Include(lamBaiTap => lamBaiTap.ChiTietTepLam)
                            .Where(lamBaiTap => lamBaiTap.ChiTietTepLam.Any(tepLam => tepLam.ThoiGianCapNhat.Year == ngay.Year
                                    && tepLam.ThoiGianCapNhat.Month == ngay.Month
                                    && tepLam.ThoiGianCapNhat.Day == ngay.Day)
                                    && lamBaiTap.HocVienId == x.Id)
                            .Select(lamBaiTap => new ChiTietTepLam
                            {
                                Id = lamBaiTap.Id
                            })
                     }),
                LichHoc = dsNgayHoc.Select(ngay =>
                                        _lichHocRepository
                                            .TableUntracked
                                            .Include(y => y.DiemDanhHocVien)
                                            .OrderByDescending(y => y.ThoiGianDangKy)
                                            .Where(lichHoc => lichHoc.IsActive
                                                      && ((lichHoc.ThoiGianDangKy.Date <= ngay.ThoiGianDangKy.Date && lichHoc.ThoiGianCapNhat.Date >= ngay.ThoiGianDangKy.Date)
                                                       || (lichHoc.ThoiGianDangKy.Date <= ngay.ThoiGianDangKy.Date))
                                                      && lichHoc.HocVienId == x.Id
                                                      && lichHoc.Thu == (int)ngay.ThoiGianDangKy.DayOfWeek + 1
                                                      && lichHoc.Ca == ngay.Ca)
                                            .Select(lichHoc => new LichHoc
                                            {
                                                Id = lichHoc.Id,
                                                HocVienId = lichHoc.HocVienId,
                                                IsActive = lichHoc.IsActive,
                                                ThoiGianDangKy = ngay.ThoiGianDangKy,
                                                Thu = lichHoc.Thu,
                                                Ca = lichHoc.Ca,
                                                DiemDanhHocVien = lichHoc.DiemDanhHocVien
                                                    .Where(diemDanh => diemDanh.ThoiGianDiemDanh.Value.Date == ngay.ThoiGianDangKy.Date
                                                                    && diemDanh.LichHocId == lichHoc.Id)
                                            })
                                            .FirstOrDefault())
                //.OrderBy(x => x.Ca)
                //.AsEnumerable()
            });
            if (!keywords.IsNullOrEmpty())
            {
                query2 = query2.Where(x => x.HoTen.ToLower().Contains(keywords.ToLower()));
            }
            if (trangThaiDiemDanh.HasValue)
            {
                if (trangThaiDiemDanh == 0)
                    query2 = query2.Where(x => x.LichHoc
                    .Any(y => y != null
                        && y.ThoiGianDangKy.Year == denNgayDiemDanh.Year
                        && y.ThoiGianDangKy.Month == denNgayDiemDanh.Month
                        && y.ThoiGianDangKy.Day == denNgayDiemDanh.Day
                        && !y.DiemDanhHocVien
                            .Any()));
                else
                    query2 = query2.Where(x => x.LichHoc
                        .Any(y => y != null && y.DiemDanhHocVien
                            .Any(z => z.TrangThaiDiemDanh == trangThaiDiemDanh
                                && z.ThoiGianDiemDanh.Value.Year == denNgayDiemDanh.Year
                                && z.ThoiGianDiemDanh.Value.Month == denNgayDiemDanh.Month
                                && z.ThoiGianDiemDanh.Value.Day == denNgayDiemDanh.Day)));
            }
            if (caHoc.HasValue)
            {
                query2 = query2.Where(x => x.LichHoc.Any(y => y != null && y.Ca == (CaHoc)caHoc.Value));
            }
            if (lopHocId.HasValue)
            {
                query2 = query2.Where(x => x.DangKyHoc.Any(y => y.LopHocId == lopHocId && y.IsActive));
            }
            if (hinhThucHoc.HasValue)
            {
                //Find theo hình thức học, 1: Chính thức, 2: Học thử
                if (hinhThucHoc == 1)
                {
                    query2 = query2.Where(x => x.DangKyHoc.Any(y => y.LaChinhThuc == true));
                }
                if (hinhThucHoc == 2)
                {
                    query2 = query2.Where(x => x.DangKyHoc.Any(y => y.LaChinhThuc == false));
                }
            }

            return query2.AsQueryable();
        }
        public async Task<bool> DiemDanhHocVien(DateTime thoiGianDiemDanh,
                                                string lyDoNghiHoc,
                                                string ghiChu,
                                                string linkAnhChungNhan,
                                                int lichHocId,
                                                int nguoiDiemDanhId,
                                                bool isOnline)
        {
            var lichHoc = await _lichHocRepository.TableUntracked.Include(x => x.HocVien)
                .FirstOrDefaultAsync(x => x.Id == lichHocId && x.IsActive);
            if (lichHoc == null)
                return false;
            if (thoiGianDiemDanh > DateTime.Now)
                return false;
            var caDiemDanh = CaHoc.CA_SANG;
            if (thoiGianDiemDanh.Hour > 8 && thoiGianDiemDanh.Hour < 13)
                caDiemDanh = CaHoc.CA_SANG;
            else if (thoiGianDiemDanh.Hour >= 13 && thoiGianDiemDanh.Hour < 18)
                caDiemDanh = CaHoc.CA_CHIEU;
            else if (thoiGianDiemDanh.Hour >= 18 && thoiGianDiemDanh.Hour <= 21)
                caDiemDanh = CaHoc.CA_TOI;
            else
                return false;
            if (caDiemDanh != lichHoc.Ca)
                return false;
            if ((int)thoiGianDiemDanh.DayOfWeek + 1 != lichHoc.Thu)
                return false;
            var diemDanhHocVien = await _diemDanhRepository.TableUntracked
                                        .FirstOrDefaultAsync(x => x.LichHocId == lichHocId
                                                               && x.CaHoc == caDiemDanh
                                                               && x.ThoiGianDiemDanh.Value.Year == thoiGianDiemDanh.Year
                                                               && x.ThoiGianDiemDanh.Value.Month == thoiGianDiemDanh.Month
                                                               && x.ThoiGianDiemDanh.Value.Day == thoiGianDiemDanh.Day);
            if (diemDanhHocVien == null)
            {
                if (!isOnline) return false;
                diemDanhHocVien = new DiemDanhHocVien
                {
                    CaHoc = lichHoc.Ca,
                    LichHocId = lichHoc.Id,
                    NguoiTaoId = nguoiDiemDanhId,
                    ThoiGianTao = DateTime.Now,
                    ThoiGianDiemDanh = thoiGianDiemDanh,
                    IsOnline = isOnline,
                    GhiChu = ghiChu,
                    LinkAnhChungNhan = linkAnhChungNhan
                };
                if (lyDoNghiHoc.IsNullOrEmpty())
                {
                    switch (diemDanhHocVien.CaHoc)
                    {
                        case CaHoc.CA_SANG:
                            if (thoiGianDiemDanh.Hour > 9 || (thoiGianDiemDanh.Hour == 9 && thoiGianDiemDanh.Minute > 00))
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.MUON;
                            else
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.DUNG_GIO;
                            break;
                        case CaHoc.CA_CHIEU:
                            if (thoiGianDiemDanh.Hour > 14 || (thoiGianDiemDanh.Hour == 14 && thoiGianDiemDanh.Minute > 00))
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.MUON;
                            else
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.DUNG_GIO;
                            break;
                        case CaHoc.CA_TOI:
                            if (thoiGianDiemDanh.Hour > 18 || (thoiGianDiemDanh.Hour == 18 && thoiGianDiemDanh.Minute > 00))
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.MUON;
                            else
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.DUNG_GIO;
                            break;
                    }
                }
                else
                {
                    diemDanhHocVien.LyDoNghi = lyDoNghiHoc;
                    diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.XIN_NGHI;
                }
                await _diemDanhRepository.AddAsync(diemDanhHocVien);
                if (diemDanhHocVien.TrangThaiDiemDanh != (int)TrangThaiDiemDanh.XIN_NGHI)
                {
                    //Update số lượng giám sát điểm danh
                    var giamSatDiemDanhHomNay = await _giamSatDiemDanhRepository.TableUntracked.FirstOrDefaultAsync(x => x.NgayDiemDanh.Date == thoiGianDiemDanh.Date);
                    if (giamSatDiemDanhHomNay == null)
                    {
                        var giamSatMoi = new GiamSatDiemDanh()
                        {
                            NgayDiemDanh = DateTime.Now,
                            SoLuongHocVienTroGiangCheckCaChieu = 0,
                            SoLuongHocVienTroGiangCheckCaSang = 0,
                            SoLuongHocVienTroGiangCheckCaToi = 0,
                            SoLuongHocVienOnlineCaToi = 0,
                            SoLuongHocVienOnlineCaChieu = 0,
                            SoLuongHocVienOnlineCaSang = 0,
                        };
                        switch (diemDanhHocVien.CaHoc)
                        {
                            case CaHoc.CA_SANG:
                                giamSatMoi.SoLuongHocVienTroGiangCheckCaSang += 1;
                                if (isOnline) giamSatMoi.SoLuongHocVienOnlineCaSang += 1;
                                break;
                            case CaHoc.CA_CHIEU:
                                giamSatMoi.SoLuongHocVienTroGiangCheckCaChieu += 1;
                                if (isOnline) giamSatMoi.SoLuongHocVienOnlineCaChieu += 1;
                                break;
                            case CaHoc.CA_TOI:
                                giamSatMoi.SoLuongHocVienTroGiangCheckCaToi += 1;
                                if (isOnline) giamSatMoi.SoLuongHocVienOnlineCaToi += 1;
                                break;
                        }
                        await _giamSatDiemDanhRepository.AddAsync(giamSatMoi);
                    }
                    else
                    {
                        switch (diemDanhHocVien.CaHoc)
                        {
                            case CaHoc.CA_SANG:
                                giamSatDiemDanhHomNay.SoLuongHocVienTroGiangCheckCaSang += 1;
                                if (isOnline) giamSatDiemDanhHomNay.SoLuongHocVienOnlineCaSang += 1;
                                break;
                            case CaHoc.CA_CHIEU:
                                giamSatDiemDanhHomNay.SoLuongHocVienTroGiangCheckCaChieu += 1;
                                if (isOnline) giamSatDiemDanhHomNay.SoLuongHocVienOnlineCaChieu += 1;
                                break;
                            case CaHoc.CA_TOI:
                                giamSatDiemDanhHomNay.SoLuongHocVienTroGiangCheckCaToi += 1;
                                if (isOnline) giamSatDiemDanhHomNay.SoLuongHocVienOnlineCaToi += 1;
                                break;
                        }
                        await _giamSatDiemDanhRepository.UpdateAsync(giamSatDiemDanhHomNay);
                    }
                }
            }
            else
            {
                diemDanhHocVien.ThoiGianCapNhat = DateTime.Now;
                diemDanhHocVien.NguoiCapNhatId = nguoiDiemDanhId;
                diemDanhHocVien.ThoiGianDiemDanh = thoiGianDiemDanh;
                diemDanhHocVien.GhiChu = ghiChu;
                diemDanhHocVien.LinkAnhChungNhan = linkAnhChungNhan;
                if (lyDoNghiHoc.IsNullOrEmpty())
                {
                    switch (diemDanhHocVien.CaHoc)
                    {
                        case CaHoc.CA_SANG:
                            if (thoiGianDiemDanh.Hour > 9 || (thoiGianDiemDanh.Hour == 9 && thoiGianDiemDanh.Minute > 00))
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.MUON;
                            else
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.DUNG_GIO;
                            break;
                        case CaHoc.CA_CHIEU:
                            if (thoiGianDiemDanh.Hour > 14 || (thoiGianDiemDanh.Hour == 14 && thoiGianDiemDanh.Minute > 00))
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.MUON;
                            else
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.DUNG_GIO;
                            break;
                        case CaHoc.CA_TOI:
                            if (thoiGianDiemDanh.Hour > 18 || (thoiGianDiemDanh.Hour == 18 && thoiGianDiemDanh.Minute > 00))
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.MUON;
                            else
                                diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.DUNG_GIO;
                            break;
                    }
                }
                else
                {
                    diemDanhHocVien.LyDoNghi = lyDoNghiHoc;
                    diemDanhHocVien.TrangThaiDiemDanh = (int)TrangThaiDiemDanh.XIN_NGHI;
                }
                await _diemDanhRepository.UpdateAsync(diemDanhHocVien);
            }
            return true;
        }

        public async Task<ServiceResult> DangKyTuyenSinh(HocVien hocVien)
        {
            if (_hocVienRepository.TableUntracked.Any(x => x.Email == hocVien.Email))
                return ServiceResult.Failed("Email đã được sử dụng");
            hocVien.Account = hocVien.Email;
            if (_hocVienRepository.TableUntracked.Any(x => x.Account == hocVien.Account))
                return ServiceResult.Failed("Account đã được sử dụng");
            //if (!hocVien.LichHoc.IsNullOrEmpty())
            //{
            //    foreach (var lich in hocVien.LichHoc)
            //    {
            //        lich.IsActive = true;
            //        lich.ThoiGianDangKy = DateTime.Now;
            //        lich.ThoiGianCapNhat = DateTime.Now;
            //    }
            //}

            var dsDangKyHoc = hocVien.DangKyHoc;
            hocVien.DangKyHoc = null;
            hocVien.DaDienDu = true;
            await _hocVienRepository.AddAsync(hocVien);
            var trangThaiHocVien = new TrangThaiHocVien()
            {
                HocVienId = hocVien.Id,
                TrangThaiId = 1,//id của mới đăng ký là 1
                NgayTao = DateTime.Now,
                GhiChu = "Mới đăng ký"
            };
            await _trangThaiHocVienRepository.AddAsync(trangThaiHocVien);
            if (!dsDangKyHoc.IsNullOrEmpty())
            {
                foreach (var dangKyHoc in dsDangKyHoc)
                {
                    if (!_dangKyHocRepository.TableUntracked.Any(x => x.HocVienId == hocVien.Id && x.KhoaHocId == dangKyHoc.KhoaHocId))
                    {
                        dangKyHoc.TrungTamId = 1;
                        dangKyHoc.HocVienId = hocVien.Id;
                        dangKyHoc.IsActive = false;
                        dangKyHoc.NgayDangKy = DateTime.Now;
                        dangKyHoc.DongHocPhi = false;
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
                                HocVienId = hocVien.Id
                            };
                            dangKyHoc.MonHienTaiId = khoaMonHoc.MonHocId;
                            await _tienDoHocRepository.AddAsync(tienDoHoc);
                        }
                        await _dangKyHocRepository.UpdateAsync(dangKyHoc);
                    }
                }
            }
            //Thêm tài khoản mạng xã hội
            if (!_taiKhoanMXHRepository.TableUntracked.Any(x => x.TenTaiKhoan == hocVien.Account))
            {
                var taiKhoanMxh = new TaiKhoanMXH()
                {
                    HocVienId = hocVien.Id,
                    LinkAnhBia = null,
                    LinkAnhDaiDien = null,
                    TenTaiKhoan = hocVien.Account,
                    BietDanh = null,
                    TieuSuCaNhan = null
                };
                await _taiKhoanMXHRepository.AddAsync(taiKhoanMxh);
            }
            return ServiceResult.Success;
        }

        public IQueryable<TrangThaiHocVien> GetDanhSachTrangThaiHocVien(int hocVienId)
        {
            var danhSachTrangThaiHocVien = _trangThaiHocVienRepository.TableUntracked
                .Include(x => x.TrangThai)
                .Where(x => x.HocVienId == hocVienId);
            return danhSachTrangThaiHocVien;
        }

        public async Task<ThongTinHocTapDTO> GetThongTinHocTap(int hocVienId)
        {
            var thongTinHocTap = new ThongTinHocTapDTO();
            var dangKyHocHienTai = await _dangKyHocRepository
                .TableUntracked
                .FirstOrDefaultAsync(x => x.HocVienId == hocVienId && x.IsActive);
            var queryDiemDanhHocVien = _diemDanhRepository.TableUntracked
                .Include(x => x.LichHoc)
                .Where(x => x.LichHoc.HocVienId == hocVienId);
            var queryLamBaiTap = _lamBaiTapRepository.TableUntracked
                .Where(x => x.HocVienId == hocVienId);

            if (dangKyHocHienTai != null)
            {
                thongTinHocTap.ThoiGianDaHoc = DateTime.Now - dangKyHocHienTai.NgayDangKy;
                thongTinHocTap.TenMonHocHienTai = _tienDoHocRepository.TableUntracked
                    .Include(x => x.MonHienTai)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefault(x => x.DangKyHocId == dangKyHocHienTai.Id)?
                    .MonHienTai.TenMon;
            }
            thongTinHocTap.SoBaiTapDaLam = queryLamBaiTap.Count();
            thongTinHocTap.SoBaiTapDaLamHomNay = queryLamBaiTap.Include(x => x.ChiTietTepLam)
                                                               .Count(x => x.ChiTietTepLam.Any(y => y.ThoiGianCapNhat.Date == DateTime.Now.Date));
            thongTinHocTap.SoBuoiDaHoc = queryDiemDanhHocVien.Count(x => x.TrangThaiDiemDanh != (int)TrangThaiDiemDanh.XIN_NGHI);
            thongTinHocTap.SoBuoiNghi = queryDiemDanhHocVien.Count(x => x.TrangThaiDiemDanh == (int)TrangThaiDiemDanh.XIN_NGHI);

            return thongTinHocTap;
        }

        public async Task PassMonTrucTiep(int hocVienId, int dangKyHocId, int monHocId)
        {
            var currTienDoHoc = _tienDoHocRepository.TableUntracked
                               .FirstOrDefault(x => x.HocVienId == hocVienId
                                                 && x.DangKyHocId == dangKyHocId
                                                 && x.MonHienTaiId == monHocId);
            if (currTienDoHoc != null)
            {
                currTienDoHoc.HocXong = true;
                await _tienDoHocRepository.UpdateAsync(currTienDoHoc);
            }
            else
            {
                var newTienDoHoc = new TienDoHoc()
                {
                    HocVienId = hocVienId,
                    DangKyHocId = dangKyHocId,
                    MonHienTaiId = monHocId,
                    HocXong = true,
                    TyLeThanhTich = 0
                };
                await _tienDoHocRepository.AddAsync(newTienDoHoc);
            }
            var khoaHoc = await _khoaHocRepository.TableUntracked
                    .Include(x => x.DangKyHoc)
                    .Include(x => x.KhoaMonHoc)
                    .FirstOrDefaultAsync(x => x.DangKyHoc.Any(y => y.Id == dangKyHocId));
            var thuTuMonHocHienTai = khoaHoc.KhoaMonHoc.FirstOrDefault(x => x.MonHocId == monHocId).SoThuTu;
            var monHocTiepTheo = khoaHoc.KhoaMonHoc
                .OrderBy(x => x.SoThuTu)
                .FirstOrDefault(x => x.SoThuTu > thuTuMonHocHienTai);
            if (monHocTiepTheo != null && !_tienDoHocRepository.TableUntracked
                 .Any(x => x.DangKyHocId == dangKyHocId
                        && x.HocVienId == hocVienId
                        && x.MonHienTaiId == monHocTiepTheo.MonHocId))
            {
                await _tienDoHocRepository.AddAsync(new TienDoHoc
                {
                    MonHienTaiId = monHocTiepTheo.MonHocId,
                    TyLeThanhTich = 0,
                    DangKyHocId = dangKyHocId,
                    HocVienId = hocVienId,
                    HocXong = false
                });
            }
        }
        public async Task<int> GetMonHocHienTai(int hocVienId, int dangKyHocId)
        {
            var tienDoHoc = await _tienDoHocRepository.TableUntracked
                    .Where(x => x.DangKyHocId == dangKyHocId)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync();
            if (tienDoHoc != null) return tienDoHoc.MonHienTaiId;
            else return -1;
        }
    }
}