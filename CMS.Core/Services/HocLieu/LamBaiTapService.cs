using CMS.Core.Entities;
using CMS.Core.Entities.Media;
using CMS.Core.Enums;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class LamBaiTapService : ILamBaiTapService
    {
        private readonly IRepository<LamBaiTap> _lamBaiTapRepository;
        private readonly IRepository<ChiTietTepLam> _chiTietTepLamRepository;
        private readonly IRepository<BaiTap> _baiTapRepository;
        private readonly IRepository<DangKyHoc> _dangKyKhoaHocRepository;
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<TepYeuCau> _tepYeuCauRepository;
        private readonly IRepository<KhoaHoc> _khoaHocRepository;
        private readonly IRepository<TienDoHoc> _tienDoHocRepository;
        private readonly IRepository<MonHoc> _monHocRepository;
        private readonly IRepository<MediaFile> _mediaFileRepository;
        private readonly IRepository<MediaFileBaiLam> _mediaFileBaiLamRepository;
        public LamBaiTapService(IRepository<LamBaiTap> lamBaiTapRepository,
            IRepository<BaiTap> baiTapRepository,
            IRepository<DangKyHoc> dangKyKhoaHocRepository,
            IRepository<ChiTietTepLam> chiTietTepLamRepository,
            IRepository<HocVien> hocVienRepository,
            IRepository<TepYeuCau> tepYeuCauRepository,
            IRepository<KhoaHoc> khoaHocRepository,
            IRepository<TienDoHoc> tienDoHocRepository,
            IRepository<MonHoc> monHocRepository,
            IRepository<MediaFile> mediaFileRepository,
            IRepository<MediaFileBaiLam> mediaFileBaiLamRepository)
        {
            _lamBaiTapRepository = lamBaiTapRepository;
            _baiTapRepository = baiTapRepository;
            _dangKyKhoaHocRepository = dangKyKhoaHocRepository;
            _hocVienRepository = hocVienRepository;
            _chiTietTepLamRepository = chiTietTepLamRepository;
            _tepYeuCauRepository = tepYeuCauRepository;
            _khoaHocRepository = khoaHocRepository;
            _tienDoHocRepository = tienDoHocRepository;
            _monHocRepository = monHocRepository;
            _mediaFileRepository = mediaFileRepository;
            _mediaFileBaiLamRepository = mediaFileBaiLamRepository;
        }
        public IQueryable<LamBaiTap> GetLamBaiTap(string keywords)
        {
            var query = _lamBaiTapRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {

            }
            return query;
        }

        public async Task<LamBaiTap> GetLamBaiTapById(int id)
        {
            return await _lamBaiTapRepository.GetByIdAsync(id);
        }
        public async Task CreateLamBaiTap(LamBaiTap lamBaiTap)
        {
            await _lamBaiTapRepository.AddAsync(lamBaiTap);
        }
        public async Task UpdateLamBaiTap(LamBaiTap lamBaiTap)
        {
            await _lamBaiTapRepository.UpdateAsync(lamBaiTap);
        }
        public async Task DeleteLamBaiTap(int id)
        {
            var lamBaiTap = await _lamBaiTapRepository.GetByIdAsync(id);
            await _lamBaiTapRepository.DeleteAsync(lamBaiTap);
        }

        public async Task DeleteLamBaiTapByHocVienId(int hocVienId)
        {

        }

        #region Học viên làm bài tập
        public async Task<ServiceResult> UpdateThoiGianBatDauHoc(int hocVienId, int dangKyHocId, int monHocId)
        {
            var tienDoHoc = await _tienDoHocRepository.TableUntracked.FirstOrDefaultAsync(x => x.DangKyHocId == dangKyHocId && x.MonHienTaiId == monHocId && x.HocVienId == hocVienId);
            if (tienDoHoc == null) return ServiceResult.Failed("Đã có lỗi xảy ra");
            else
            {
                if (!tienDoHoc.ThoiGianBatDau.HasValue)
                {
                    var monHoc = await _monHocRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == monHocId);
                    if (monHoc == null) return ServiceResult.Failed("Môn học không tồn tại");
                    else
                    {
                        tienDoHoc.ThoiGianBatDau = DateTime.Now;
                        if (monHoc.SoNgayHoanThanh.HasValue)
                        {
                            tienDoHoc.ThoiGianGioiHan = DateTime.Now.AddDays(monHoc.SoNgayHoanThanh.Value);
                        }
                        await _tienDoHocRepository.UpdateAsync(tienDoHoc);
                        return ServiceResult.Success;
                    }
                }
                return ServiceResult.Success;
            }
        }
        public async Task<BaiTap> GetChiTietBaiTap(int dangKyHocId, int baiTapId, int hocVienId)
        {
            // check học viên có đăng ký khóa học hay không
            var dangKyKhoaHoc = await getHocVienDaDangKyKhoaHoc(dangKyHocId, hocVienId);
            if (dangKyKhoaHoc == null)
                return null;

            // check bài tập có trong khóa học không
            var checkBaiTap = await checkBaiTapKhoaHoc(dangKyKhoaHoc.KhoaHocId, dangKyHocId, baiTapId);
            if (!checkBaiTap)
                return null;

            var baiTap = await _baiTapRepository.TableUntracked
                                                .Include(x => x.TepYeuCau)
                                                .FirstOrDefaultAsync(x => x.Id == baiTapId);
            return baiTap;

        }
        public async Task<int?> GetBaiTapIdLanCan(int baiTapId, bool isPrev = true)
        {
            var baiTap = await _baiTapRepository.TableUntracked.Include(x => x.ChiTietMonHoc).FirstOrDefaultAsync(x => x.Id == baiTapId);
            if (baiTap != null)
            {
                var lstBaiTap = _baiTapRepository.TableUntracked
                                                 .Include(x => x.ChiTietMonHoc)
                                                 .Where(x => x.ChiTietMonHoc.MonHocId == baiTap.ChiTietMonHoc.MonHocId)
                                                 .OrderBy(x => x.ChiTietMonHoc.SoThuTuHoc)
                                                 .ThenBy(x => x.MucDo.Value)
                                                 ?.ToList();
                var idxBaiTapHienTai = lstBaiTap.FindIndex(x => x.Id == baiTapId);
                if (isPrev)
                {
                    if (idxBaiTapHienTai <= 0) return null;
                    else return lstBaiTap[idxBaiTapHienTai - 1].Id;
                }
                else
                {
                    if (idxBaiTapHienTai >= 0 && idxBaiTapHienTai < lstBaiTap.Count - 1)
                        return lstBaiTap[idxBaiTapHienTai + 1].Id;
                    else return null;
                }
            }
            return null;
        }

        public async Task<string> GetBaiGiaiMau(int dangKyHocId, int baiTapId, int hocVienId, int tepYeuCauId)
        {
            // check học viên có đăng ký khóa học hay không
            var dangKyKhoaHoc = await getHocVienDaDangKyKhoaHoc(dangKyHocId, hocVienId);
            if (dangKyKhoaHoc == null)
                return null;

            // check bài tập có trong khóa học không
            var checkBaiTap = await checkBaiTapKhoaHoc(dangKyKhoaHoc.KhoaHocId, dangKyHocId, baiTapId);
            if (!checkBaiTap)
                return null;

            // check tệp yêu cầu đã làm đúng hay chưa
            if (!_lamBaiTapRepository.TableUntracked.Any(x => x.HocVienId == hocVienId
                 && x.BaiTapId == baiTapId
                 && x.ChiTietTepLam.Any(y => y.TepYeuCauId == tepYeuCauId && y.TrangThaiTepLamId != (int)TrangThaiTepLam.NHAP)))
                return null;

            var tepYeuCau = await _tepYeuCauRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == tepYeuCauId && x.BaiTapId == baiTapId);
            if (tepYeuCau == null)
                return null;
            return tepYeuCau.BaiGiaiMau;
        }

        public IQueryable<LamBaiTap> GetLamBaiTapHocVien(int hocVienId, int dangKyHocId, int monHocId, int? chiTietMonId = null, int? tinhTrang = null, int? laBatBuoc = null, bool isAdmin = false)
        {
            if (!_dangKyKhoaHocRepository.TableUntracked
                                         .Include(x => x.TienDoHoc)
                                         .Any(x => x.Id == dangKyHocId
                                         && x.HocVienId == hocVienId
                                         && x.TienDoHoc.Any(y => y.MonHienTaiId == monHocId)
                                         && x.IsActive))
                return null;
            var query = _baiTapRepository.TableUntracked
                                         .Include(x => x.ChiTietMonHoc)
                                         .Include(x => x.LamBaiTap)
                                         .Where(x => x.ChiTietMonHoc.MonHocId == monHocId)
                                         .AsNoTracking();

            if (chiTietMonId.HasValue && chiTietMonId != 0)
                query = query.Where(x => x.ChiTietMonHocId == chiTietMonId);
            if (laBatBuoc.HasValue && laBatBuoc != 0)
            {
                var batBuoc = laBatBuoc == 1;
                query = query.Where(x => x.LaBatBuoc == batBuoc);
            }
            var queryLamBaiTap = query.Select(x => new LamBaiTap
            {
                Id = x.LamBaiTap.Any(y => y.DangKyHocId == dangKyHocId) ? x.LamBaiTap.FirstOrDefault(y => y.DangKyHocId == dangKyHocId).Id : 0,
                BaiTap = new BaiTap
                {
                    Id = x.Id,
                    KyHieuBaiTap = x.KyHieuBaiTap,
                    TieuDe = x.TieuDe,
                    LaBatBuoc = x.LaBatBuoc,
                    MucDo = x.MucDo,
                    ChiTietMonHoc = new ChiTietMonHoc
                    {
                        Id = x.ChiTietMonHocId,
                        TenChiTietMonHoc = x.ChiTietMonHoc.TenChiTietMonHoc,
                        SoThuTuHoc = x.ChiTietMonHoc.SoThuTuHoc,
                        MonHoc = new MonHoc
                        {
                            TenMon = x.ChiTietMonHoc.MonHoc.TenMon
                        },
                    }
                },
                TinhTrang = x.LamBaiTap.Any(y => y.DangKyHocId == dangKyHocId) ? x.LamBaiTap.FirstOrDefault(y => y.DangKyHocId == dangKyHocId).TinhTrang : TinhTrangLamBaiTap.CHUA_LAM,
                SoLanSai = x.LamBaiTap.Any(y => y.DangKyHocId == dangKyHocId) ? x.LamBaiTap.FirstOrDefault(y => y.DangKyHocId == dangKyHocId).SoLanSai : 0,

            });

            if (tinhTrang.HasValue && tinhTrang != 0)
                queryLamBaiTap = queryLamBaiTap.Where(x => x.TinhTrang == (TinhTrangLamBaiTap)tinhTrang);

            return isAdmin ? queryLamBaiTap.OrderBy(x => x.BaiTap.ChiTietMonHoc.SoThuTuHoc)
                                           .ThenByDescending(x => x.BaiTap.LaBatBuoc)
                                           .ThenBy(x => x.BaiTap.MucDo.Value)
                                           .AsNoTracking()
                           : queryLamBaiTap.OrderByDescending(x => x.TinhTrang)
                                           .ThenBy(x => x.BaiTap.ChiTietMonHoc.SoThuTuHoc)
                                           .ThenByDescending(x => x.BaiTap.LaBatBuoc)
                                           .ThenBy(x => x.BaiTap.MucDo.Value)
                                           .AsNoTracking();
        }

        public async Task<LamBaiTap> GetChiTietBaiLam(int dangKyHocId, int baiTapId, int hocVienId)
        {
            var lamBaiTap = await _lamBaiTapRepository.TableUntracked
                .Include(x => x.ChiTietTepLam)
                .ThenInclude(x => x.MediaFileBaiLams)
                .ThenInclude(x => x.MediaFile)
                .FirstOrDefaultAsync(x => x.HocVienId == hocVienId && x.BaiTapId == baiTapId && x.DangKyHocId == dangKyHocId);
            return lamBaiTap;
        }
        public Task<ChiTietTepLam> GetChiTietTepLam(int dangKyHocId, int chiTietTepLamId, int hocVienId)
        {
            throw new System.NotImplementedException();
        }

        public async Task<ChiTietTepLam> LuuNhapChiTietTepLam(int dangKyHocId, int tepYeuCauId, string noiDungLam, int hocVienId, IEnumerable<MediaFile> mediaFiles)
        {
            var tepYeuCau = await _tepYeuCauRepository.TableUntracked
                .FirstOrDefaultAsync(x => x.Id == tepYeuCauId);

            // check học viên có đăng ký khóa học hay không
            var dangKyKhoaHoc = await getHocVienDaDangKyKhoaHoc(dangKyHocId, hocVienId);
            if (dangKyKhoaHoc == null)
                return null;

            // check LamBaiTap đã được tạo chưa nếu chưa thì tạo mới
            var lamBaiTap = await _lamBaiTapRepository.TableUntracked
                .Include(x => x.ChiTietTepLam)
                .ThenInclude(x => x.MediaFileBaiLams)
                .ThenInclude(x => x.MediaFile)
                .Include(x => x.BaiTap)
                .ThenInclude(x => x.TepYeuCau)
                .FirstOrDefaultAsync(x => x.HocVienId == hocVienId
                    && x.DangKyHocId == dangKyHocId
                    && x.BaiTap.TepYeuCau.Any(y => y.Id == tepYeuCauId));

            if (lamBaiTap == null)
            {
                lamBaiTap = new LamBaiTap
                {
                    BaiTapId = tepYeuCau.BaiTapId,
                    HoanThanh = false,
                    HocVienId = hocVienId,
                    SoLanSai = 0,
                    DangKyHocId = dangKyHocId,
                    TinhTrang = TinhTrangLamBaiTap.CHUA_LAM,
                    ChiTietTepLam = new List<ChiTietTepLam>()
                };
                await _lamBaiTapRepository.AddAsync(lamBaiTap);
            }
            else
            {
                // check trạng thái bài làm có được phép sửa không
                var checkTrangThaiBaiLam = !lamBaiTap.ChiTietTepLam.Any(x => x.TepYeuCauId == tepYeuCauId) || lamBaiTap.ChiTietTepLam.Any(x =>
                             x.TepYeuCauId == tepYeuCauId
                             && x.IsActive
                             && (x.TrangThaiTepLamId == (int)TrangThaiTepLam.NHAP || x.TrangThaiTepLamId == (int)TrangThaiTepLam.REVIEW_SAI));
                if (!checkTrangThaiBaiLam)
                    return null;

                lamBaiTap.TinhTrang = TinhTrangLamBaiTap.CHUA_LAM;
                await _lamBaiTapRepository.UpdateAsync(lamBaiTap);
            }

            var chiTietTepLam = lamBaiTap.ChiTietTepLam.FirstOrDefault(x => x.TepYeuCauId == tepYeuCauId
                                                                         && x.IsActive);
            if (chiTietTepLam != null)
            {
                var lstFileHienTai = chiTietTepLam.MediaFileBaiLams.Select(x => x.MediaFile)?.ToList();

                if (chiTietTepLam.TrangThaiTepLamId == (int)TrangThaiTepLam.NHAP)
                {
                    chiTietTepLam.BaiLam = noiDungLam;
                    chiTietTepLam.ThoiGianCapNhat = DateTime.Now;
                    await _chiTietTepLamRepository.UpdateAsync(chiTietTepLam);

                    //Xử lý media file
                    if (!lstFileHienTai.IsNullOrEmpty())
                    {
                        if (mediaFiles.IsNullOrEmpty())
                        {
                            foreach (var file in lstFileHienTai)
                            {
                                await DeleteFile(file.Id);
                            }
                        }
                        else
                        {
                            foreach (var file in lstFileHienTai)
                            {
                                if (!mediaFiles.Any(x => x.Id == file.Id))
                                {
                                    await DeleteFile(file.Id);
                                }
                            }
                        }
                    }
                }
                else if (chiTietTepLam.TrangThaiTepLamId == (int)TrangThaiTepLam.REVIEW_SAI)
                {
                    chiTietTepLam.IsActive = false;
                    chiTietTepLam.ThoiGianCapNhat = DateTime.Now;
                    await _chiTietTepLamRepository.UpdateAsync(chiTietTepLam);
                    var chiTietTepLamNew = new ChiTietTepLam
                    {
                        BaiLam = noiDungLam,
                        IsActive = true,
                        LamBaiTapId = lamBaiTap.Id,
                        TepYeuCauId = tepYeuCauId,
                        ThoiGianTao = DateTime.Now,
                        ThoiGianCapNhat = DateTime.Now,
                        TrangThaiTepLamId = (int)TrangThaiTepLam.NHAP
                    };
                    await _chiTietTepLamRepository.AddAsync(chiTietTepLamNew);

                    //Xử lý media file
                    if (!lstFileHienTai.IsNullOrEmpty() && !mediaFiles.IsNullOrEmpty())
                    {
                        foreach (var file in lstFileHienTai)
                        {
                            if (mediaFiles.Any(x => x.Id == file.Id))
                            {
                                var mediaFileBaiLam = new MediaFileBaiLam()
                                {
                                    ChiTietTepLamId = chiTietTepLamNew.Id,
                                    MediaFileId = file.Id
                                };
                                await _mediaFileBaiLamRepository.AddAsync(mediaFileBaiLam);
                            }
                        }
                    }
                    return chiTietTepLamNew;
                }
            }
            else
            {
                chiTietTepLam = new ChiTietTepLam
                {
                    BaiLam = noiDungLam,
                    IsActive = true,
                    LamBaiTapId = lamBaiTap.Id,
                    TepYeuCauId = tepYeuCauId,
                    ThoiGianTao = DateTime.Now,
                    ThoiGianCapNhat = DateTime.Now,
                    TrangThaiTepLamId = (int)TrangThaiTepLam.NHAP
                };
                await _chiTietTepLamRepository.AddAsync(chiTietTepLam);
            }
            chiTietTepLam.MediaFileBaiLams = null;
            return chiTietTepLam;
        }

        public async Task<ChiTietTepLam> SubmitChiTietTepLam(int dangKyHocId, int tepYeuCauId, string noiDungLam, int hocVienId, IEnumerable<MediaFile> mediaFiles)
        {
            var tepYeuCau = await _tepYeuCauRepository.TableUntracked
                                                      .Include(x => x.BaiTap)
                                                      .ThenInclude(x => x.ChiTietMonHoc)
                                                      .FirstOrDefaultAsync(x => x.Id == tepYeuCauId);

            // check học viên có đăng ký khóa học hay không
            var dangKyKhoaHoc = await getHocVienDaDangKyKhoaHoc(dangKyHocId, hocVienId);
            if (dangKyKhoaHoc == null)
                return null;

            // check LamBaiTap đã được tạo chưa nếu chưa thì tạo mới
            var lamBaiTap = await _lamBaiTapRepository.TableUntracked
                .Include(x => x.ChiTietTepLam)
                .ThenInclude(x => x.MediaFileBaiLams)
                .ThenInclude(x => x.MediaFile)
                .Include(x => x.BaiTap)
                .ThenInclude(x => x.TepYeuCau)
                .FirstOrDefaultAsync(x => x.HocVienId == hocVienId
                    && x.DangKyHocId == dangKyHocId
                    && x.BaiTap.TepYeuCau.Any(y => y.Id == tepYeuCauId));

            if (lamBaiTap == null)
            {
                lamBaiTap = new LamBaiTap
                {
                    BaiTapId = tepYeuCau.BaiTapId,
                    HoanThanh = false,
                    HocVienId = hocVienId,
                    SoLanSai = 0,
                    DangKyHocId = dangKyHocId,
                    ChiTietTepLam = new List<ChiTietTepLam>()
                };
                if (_tepYeuCauRepository.TableUntracked.Count(x => x.BaiTapId == tepYeuCau.BaiTapId) == 1)
                    lamBaiTap.TinhTrang = TinhTrangLamBaiTap.DOI;
                else
                    lamBaiTap.TinhTrang = TinhTrangLamBaiTap.CHUA_LAM;
                await _lamBaiTapRepository.AddAsync(lamBaiTap);
            }
            else
            {
                // check trạng thái bài làm có được phép sửa không
                var checkTrangThaiBaiLam = !lamBaiTap.ChiTietTepLam.Any(x => x.TepYeuCauId == tepYeuCauId)
                                         || lamBaiTap.ChiTietTepLam.Any(x => x.TepYeuCauId == tepYeuCauId && x.IsActive
                                                                          && (x.TrangThaiTepLamId == (int)TrangThaiTepLam.NHAP || x.TrangThaiTepLamId == (int)TrangThaiTepLam.REVIEW_SAI));
                if (!checkTrangThaiBaiLam)
                    return null;
                if (lamBaiTap.ChiTietTepLam.Any(x => x.TrangThaiTepLamId == (int)TrangThaiTepLam.NHAP && x.TepYeuCauId != tepYeuCauId))
                    lamBaiTap.TinhTrang = TinhTrangLamBaiTap.CHUA_LAM;
                else
                    lamBaiTap.TinhTrang = TinhTrangLamBaiTap.DOI;
                await _lamBaiTapRepository.UpdateAsync(lamBaiTap);
            }

            var chiTietTepLam = lamBaiTap.ChiTietTepLam.FirstOrDefault(x =>
                        x.TepYeuCauId == tepYeuCauId
                        && x.IsActive);
            if (chiTietTepLam != null)
            {
                var lstFileHienTai = chiTietTepLam.MediaFileBaiLams.Select(x => x.MediaFile)?.ToList();

                if (chiTietTepLam.TrangThaiTepLamId == (int)TrangThaiTepLam.NHAP)
                {
                    chiTietTepLam.BaiLam = noiDungLam;
                    chiTietTepLam.TrangThaiTepLamId = (int)TrangThaiTepLam.DOI_REVIEW;
                    chiTietTepLam.ThoiGianCapNhat = DateTime.Now;
                    await _chiTietTepLamRepository.UpdateAsync(chiTietTepLam);

                    //Xử lý media file
                    if (!lstFileHienTai.IsNullOrEmpty())
                    {
                        if (mediaFiles.IsNullOrEmpty())
                        {
                            foreach (var file in lstFileHienTai)
                            {
                                await DeleteFile(file.Id);
                            }
                        }
                        else
                        {
                            foreach (var file in lstFileHienTai)
                            {
                                if (!mediaFiles.Any(x => x.Id == file.Id))
                                {
                                    await DeleteFile(file.Id);
                                }
                                else
                                {
                                    file.IsTransient = false;
                                    file.UpdatedOn = DateTime.Now;
                                    await _mediaFileRepository.UpdateAsync(file);
                                }
                            }
                        }
                    }
                }
                else if (chiTietTepLam.TrangThaiTepLamId == (int)TrangThaiTepLam.REVIEW_SAI)
                {
                    chiTietTepLam.IsActive = false;
                    chiTietTepLam.ThoiGianCapNhat = DateTime.Now;
                    await _chiTietTepLamRepository.UpdateAsync(chiTietTepLam);
                    var chiTietTepLamNew = new ChiTietTepLam
                    {
                        BaiLam = noiDungLam,
                        IsActive = true,
                        LamBaiTapId = lamBaiTap.Id,
                        TepYeuCauId = tepYeuCauId,
                        ThoiGianTao = DateTime.Now,
                        ThoiGianCapNhat = DateTime.Now,
                        TrangThaiTepLamId = (int)TrangThaiTepLam.DOI_REVIEW
                    };
                    await _chiTietTepLamRepository.AddAsync(chiTietTepLamNew);

                    //Xử lý media file
                    if (!lstFileHienTai.IsNullOrEmpty() && !mediaFiles.IsNullOrEmpty())
                    {
                        foreach (var file in lstFileHienTai)
                        {
                            if (mediaFiles.Any(x => x.Id == file.Id))
                            {
                                var mediaFileBaiLam = new MediaFileBaiLam()
                                {
                                    ChiTietTepLamId = chiTietTepLamNew.Id,
                                    MediaFileId = file.Id
                                };
                                await _mediaFileBaiLamRepository.AddAsync(mediaFileBaiLam);
                            }
                        }
                    }
                    return chiTietTepLamNew;
                }
            }
            else
            {
                chiTietTepLam = new ChiTietTepLam
                {
                    BaiLam = noiDungLam,
                    IsActive = true,
                    LamBaiTapId = lamBaiTap.Id,
                    TepYeuCauId = tepYeuCauId,
                    ThoiGianTao = DateTime.Now,
                    ThoiGianCapNhat = DateTime.Now,
                    TrangThaiTepLamId = (int)TrangThaiTepLam.DOI_REVIEW,
                };
                await _chiTietTepLamRepository.AddAsync(chiTietTepLam);
            }
            chiTietTepLam.MediaFileBaiLams = null;
            return chiTietTepLam;
        }

        public async Task DeleteFile(int fileId)
        {
            var file = await _mediaFileRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == fileId);

            if (File.Exists(file.Path))
                File.Delete(file.Path);
            await _mediaFileRepository.DeleteAsync(file);
        }

        public async Task ReviewChiTietTepLam(int chiTietTepLamId, string nhanXet, bool ketQua, int troGiangId)
        {
            var chiTietTepLam = await _chiTietTepLamRepository.TableUntracked
                .Include(x => x.LamBaiTap)
                .ThenInclude(x => x.BaiTap)
                .ThenInclude(x => x.ChiTietMonHoc)
                .FirstOrDefaultAsync(x => x.Id == chiTietTepLamId
                    && x.TrangThaiTepLamId != (int)TrangThaiTepLam.NHAP);
            if (chiTietTepLam == null)
                return;
            var trangThaiTepLamId = chiTietTepLam.TrangThaiTepLamId;
            if (ketQua)
            {
                chiTietTepLam.TrangThaiTepLamId = (int)TrangThaiTepLam.REVIEW_DUNG;
                chiTietTepLam.IsActive = true;
            }
            else
            {
                chiTietTepLam.TrangThaiTepLamId = (int)TrangThaiTepLam.REVIEW_SAI;
                chiTietTepLam.IsActive = true;
            }
            chiTietTepLam.NhanXet = nhanXet;
            chiTietTepLam.ThoiGianNhanXet = DateTime.Now;
            chiTietTepLam.TroGiangId = troGiangId;

            await _chiTietTepLamRepository.UpdateAsync(chiTietTepLam);

            // get LamBaiTap
            var lamBaiTap = await _lamBaiTapRepository.TableUntracked
                .Include(x => x.ChiTietTepLam)
                .Include(x => x.BaiTap)
                .ThenInclude(x => x.ChiTietMonHoc)
                .FirstOrDefaultAsync(x => x.Id == chiTietTepLam.LamBaiTapId);

            // update tình trạng làm bài tập
            if (!ketQua && trangThaiTepLamId != (int)TrangThaiTepLam.REVIEW_SAI)
                lamBaiTap.SoLanSai += 1;
            else if (ketQua && trangThaiTepLamId == (int)TrangThaiTepLam.REVIEW_SAI)
                lamBaiTap.SoLanSai -= 1;
            if (lamBaiTap.ChiTietTepLam.Any(x => x.TrangThaiTepLamId == (int)TrangThaiTepLam.NHAP))
                lamBaiTap.TinhTrang = TinhTrangLamBaiTap.CHUA_LAM;
            else if (lamBaiTap.ChiTietTepLam.Any(x => x.TrangThaiTepLamId == (int)TrangThaiTepLam.DOI_REVIEW && x.IsActive))
                lamBaiTap.TinhTrang = TinhTrangLamBaiTap.DOI;
            else if (lamBaiTap.ChiTietTepLam.Any(x => x.TrangThaiTepLamId == (int)TrangThaiTepLam.REVIEW_SAI && x.IsActive))
                lamBaiTap.TinhTrang = TinhTrangLamBaiTap.SAI;
            else if (lamBaiTap.ChiTietTepLam.Any(x => x.TrangThaiTepLamId == (int)TrangThaiTepLam.REVIEW_DUNG && x.IsActive))
                lamBaiTap.TinhTrang = TinhTrangLamBaiTap.DUNG;
            await _lamBaiTapRepository.UpdateAsync(lamBaiTap);

            // Cập nhật tiến độ học
            var tienDoHoc = await _tienDoHocRepository.TableUntracked
                .FirstOrDefaultAsync(x => x.HocVienId == lamBaiTap.HocVienId
                                       && x.MonHienTaiId == lamBaiTap.BaiTap.ChiTietMonHoc.MonHocId
                                       && x.DangKyHocId == lamBaiTap.DangKyHocId);
            var monHoc = await _monHocRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == lamBaiTap.BaiTap.ChiTietMonHoc.MonHocId);

            var tongSoBaiTap = await _baiTapRepository.TableUntracked
                    .Include(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.ChiTietMonHoc.MonHocId == monHoc.Id);
            var tongSoBaiTapBatBuoc = await _baiTapRepository.TableUntracked
                    .Include(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.ChiTietMonHoc.MonHocId == monHoc.Id
                        && x.LaBatBuoc);

            var tongSoBaiTapDung = await _lamBaiTapRepository.TableUntracked
                    .Include(x => x.BaiTap)
                    .ThenInclude(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.BaiTap.ChiTietMonHoc.MonHocId == monHoc.Id
                        && x.TinhTrang == TinhTrangLamBaiTap.DUNG
                        && x.DangKyHocId == lamBaiTap.DangKyHocId);

            var tongSoBaiTapBatBuocDung = await _lamBaiTapRepository.TableUntracked
                    .Include(x => x.BaiTap)
                    .ThenInclude(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.BaiTap.ChiTietMonHoc.MonHocId == monHoc.Id
                        && x.BaiTap.LaBatBuoc
                        && x.TinhTrang == TinhTrangLamBaiTap.DUNG
                        && x.DangKyHocId == lamBaiTap.DangKyHocId);

            tienDoHoc.TyLeThanhTich = MathF.Round(((float)tongSoBaiTapDung / tongSoBaiTap) * 100, 1);
            if (tongSoBaiTapBatBuocDung >= tongSoBaiTapBatBuoc)
            {
                var khoaHoc = await _khoaHocRepository.TableUntracked
                    .Include(x => x.DangKyHoc)
                    .Include(x => x.KhoaMonHoc)
                    .FirstOrDefaultAsync(x => x.DangKyHoc.Any(y => y.Id == lamBaiTap.DangKyHocId));
                var thuTuMonHocHienTai = khoaHoc.KhoaMonHoc.FirstOrDefault(x => x.MonHocId == monHoc.Id).SoThuTu;
                var monHocTiepTheo = khoaHoc.KhoaMonHoc
                    .OrderBy(x => x.SoThuTu)
                    .FirstOrDefault(x => x.SoThuTu > thuTuMonHocHienTai);
                if (!_tienDoHocRepository.TableUntracked
                     .Any(x => x.DangKyHocId == lamBaiTap.DangKyHocId && x.HocVienId == lamBaiTap.HocVienId && x.MonHienTaiId == monHocTiepTheo.MonHocId))
                {
                    await _tienDoHocRepository.AddAsync(new TienDoHoc
                    {
                        MonHienTaiId = monHocTiepTheo.MonHocId,
                        TyLeThanhTich = 0,
                        DangKyHocId = lamBaiTap.DangKyHocId,
                        HocVienId = lamBaiTap.HocVienId,
                        HocXong = false
                    });
                }
                tienDoHoc.HocXong = true;
                tienDoHoc.ThoiGianHoanThanh = DateTime.Now;
            }
            await _tienDoHocRepository.UpdateAsync(tienDoHoc);
        }

        private async Task<DangKyHoc> getHocVienDaDangKyKhoaHoc(int dangKyHocId, int hocVienId)
        {
            var dangKyKhoaHoc = await _dangKyKhoaHocRepository.TableUntracked
                .FirstOrDefaultAsync(x => x.Id == dangKyHocId && x.HocVienId == hocVienId && x.IsActive);
            return dangKyKhoaHoc;
        }
        private async Task<bool> checkBaiTapKhoaHoc(int khoaHocId, int dangKyKhoaId, int baiTapId)
        {
            var baiTap = await _baiTapRepository.TableUntracked
                .Include(x => x.ChiTietMonHoc)
                .ThenInclude(x => x.MonHoc)
                .ThenInclude(x => x.KhoaMonHoc)
                .FirstOrDefaultAsync(x => x.Id == baiTapId);
            if (baiTap == null)
                return false;
            if (!_dangKyKhoaHocRepository.TableUntracked
                .Include(x => x.TienDoHoc)
                .Any(x => x.Id == dangKyKhoaId
                && x.TienDoHoc.Any(y => y.MonHienTaiId == baiTap.ChiTietMonHoc.MonHocId)))
                return false;
            var daDangKy = baiTap.ChiTietMonHoc.MonHoc.KhoaMonHoc.Any(y => y.KhoaHocId == khoaHocId);
            return daDangKy;
        }

        public async Task UpdateLamBaiTapDung(int hocVienId, int dangKyHocId, int monHocId, List<int> danhSachBaiTapId)
        {
            var dangKyKhoaHoc = await getHocVienDaDangKyKhoaHoc(dangKyHocId, hocVienId);
            if (dangKyKhoaHoc == null)
                return;
            foreach (var baiTapId in danhSachBaiTapId)
            {
                // check LamBaiTap đã được tạo chưa nếu chưa thì tạo mới
                var lamBaiTap = await _lamBaiTapRepository.TableUntracked
                    .Include(x => x.ChiTietTepLam)
                    .Include(x => x.BaiTap)
                    .ThenInclude(x => x.TepYeuCau)
                    .FirstOrDefaultAsync(x => x.HocVienId == hocVienId
                        && x.DangKyHocId == dangKyHocId
                        && x.BaiTap.Id == baiTapId);
                if (lamBaiTap == null)
                {
                    lamBaiTap = new LamBaiTap
                    {
                        BaiTapId = baiTapId,
                        HoanThanh = false,
                        HocVienId = hocVienId,
                        SoLanSai = 0,
                        DangKyHocId = dangKyHocId,
                        TinhTrang = TinhTrangLamBaiTap.DUNG,
                        ChiTietTepLam = new List<ChiTietTepLam>()
                    };
                    await _lamBaiTapRepository.AddAsync(lamBaiTap);
                }
                else
                {
                    lamBaiTap.TinhTrang = TinhTrangLamBaiTap.DUNG;
                    foreach (var chiTietTepLam in lamBaiTap.ChiTietTepLam.Where(x => x.TrangThaiTepLamId != (int)TrangThaiTepLam.REVIEW_DUNG))
                    {
                        chiTietTepLam.TrangThaiTepLamId = (int)TrangThaiTepLam.REVIEW_DUNG;
                        chiTietTepLam.NhanXet = "OK";
                        await _chiTietTepLamRepository.UpdateAsync(chiTietTepLam);
                    }
                    await _lamBaiTapRepository.UpdateAsync(lamBaiTap);
                }
            }
            // Cập nhật tiến độ học
            var tienDoHoc = await _tienDoHocRepository.TableUntracked
                .FirstOrDefaultAsync(x => x.HocVienId == hocVienId && x.MonHienTaiId == monHocId);
            var monHoc = await _monHocRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == monHocId);

            var tongSoBaiTap = await _baiTapRepository.TableUntracked
                    .Include(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.ChiTietMonHoc.MonHocId == monHoc.Id);
            var tongSoBaiTapBatBuoc = await _baiTapRepository.TableUntracked
                    .Include(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.ChiTietMonHoc.MonHocId == monHoc.Id
                        && x.LaBatBuoc);

            var tongSoBaiTapDung = await _lamBaiTapRepository.TableUntracked
                    .Include(x => x.BaiTap)
                    .ThenInclude(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.BaiTap.ChiTietMonHoc.MonHocId == monHoc.Id
                        && x.TinhTrang == TinhTrangLamBaiTap.DUNG
                        && x.DangKyHocId == dangKyHocId);

            var tongSoBaiTapBatBuocDung = await _lamBaiTapRepository.TableUntracked
                    .Include(x => x.BaiTap)
                    .ThenInclude(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.BaiTap.ChiTietMonHoc.MonHocId == monHoc.Id
                        && x.BaiTap.LaBatBuoc
                        && x.TinhTrang == TinhTrangLamBaiTap.DUNG
                        && x.DangKyHocId == dangKyHocId);

            tienDoHoc.TyLeThanhTich = MathF.Round(((float)tongSoBaiTapDung / tongSoBaiTap) * 100, 1);
            if (tongSoBaiTapBatBuocDung >= tongSoBaiTapBatBuoc)
            {
                var khoaHoc = await _khoaHocRepository.TableUntracked
                    .Include(x => x.DangKyHoc)
                    .Include(x => x.KhoaMonHoc)
                    .FirstOrDefaultAsync(x => x.DangKyHoc.Any(y => y.Id == dangKyHocId));
                var thuTuMonHocHienTai = khoaHoc.KhoaMonHoc.FirstOrDefault(x => x.MonHocId == monHoc.Id).SoThuTu;
                var monHocTiepTheo = khoaHoc.KhoaMonHoc
                    .OrderBy(x => x.SoThuTu)
                    .FirstOrDefault(x => x.SoThuTu > thuTuMonHocHienTai);
                if (!_tienDoHocRepository.TableUntracked
                     .Any(x => x.DangKyHocId == dangKyHocId && x.HocVienId == hocVienId && x.MonHienTaiId == monHocTiepTheo.MonHocId))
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
                tienDoHoc.HocXong = true;
                tienDoHoc.ThoiGianHoanThanh = DateTime.Now;
            }
            await _tienDoHocRepository.UpdateAsync(tienDoHoc);
        }

        public async Task GiaHanThoiGianMonHoc(TienDoHoc tienDoHoc)
        {
            await _tienDoHocRepository.UpdateAsync(tienDoHoc);
        }
        #endregion
    }
}