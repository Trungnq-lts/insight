using CMS.Core.Entities;
using CMS.Core.Entities.TaskManagement;
using CMS.Core.Enums;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class NguoiDungQuanTamService : INguoiDungQuanTamService
    {
        private readonly IRepository<NguoiDungQuanTam> _nguoiDungQuanTamRepository;
        private readonly IRepository<CongViec> _congViecRepository;
        private readonly IRepository<PhanViec> _phanViecRepository;
        private readonly IRepository<TrangThaiDuAn> _trangThaiDuAnRepository;
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        public NguoiDungQuanTamService(IRepository<NguoiDungQuanTam> nguoiDungQuanTamRepository,
                                       IRepository<ThanhVienDuAn> thanhVienDuAnRepository,
                                       IRepository<TrangThaiDuAn> trangThaiDuAnRepository,
                                       IRepository<CongViec> congViecRepository,
                                       IRepository<PhanViec> phanViecRepository)
        {
            _nguoiDungQuanTamRepository = nguoiDungQuanTamRepository;
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
            _trangThaiDuAnRepository = trangThaiDuAnRepository;
            _congViecRepository = congViecRepository;
            _phanViecRepository = phanViecRepository;
        }
        public IQueryable<NguoiDungQuanTam> GetNguoiDungQuanTam(string keywords, int? creatorId = null, int? trangThaiHienTai = null, DateTime? ngayCapNhatTrangThai = null)
        {
            var query = _nguoiDungQuanTamRepository.TableUntracked.Include(x => x.Creator).AsNoTracking();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(nguoiDungQuanTam =>
                        nguoiDungQuanTam.HoTen.ToLower().Contains(keywords.ToLower())
                     || nguoiDungQuanTam.Sdt.ToLower().Contains(keywords.ToLower())
                    );
            }
            if (creatorId.HasValue)
            {
                query = query.Where(x => x.CreatorId == creatorId);
            }
            if (trangThaiHienTai.HasValue)
            {
                query = query.Where(x => x.TrangThaiHienTai == trangThaiHienTai);
            }
            if (ngayCapNhatTrangThai.HasValue)
            {
                query = query.Where(x => x.TrangThaiSetTime.Date == ngayCapNhatTrangThai.Value.Date); ;
            }
            return query.OrderBy(x => x.CreatedTime).AsNoTracking();
        }

        public async Task<NguoiDungQuanTam> GetNguoiDungQuanTamById(int id)
        {
            return await _nguoiDungQuanTamRepository.GetByIdAsync(id);
        }
        public async Task<ServiceResult> CreateNguoiDungQuanTam(NguoiDungQuanTam nguoiDungQuanTam, int creatorId)
        {
            if (_nguoiDungQuanTamRepository.TableUntracked.Any(x => x.LinkFacebook == nguoiDungQuanTam.LinkFacebook))
                return ServiceResult.Failed("Người dùng đã tồn tại");
            nguoiDungQuanTam.CreatorId = creatorId;
            nguoiDungQuanTam.CreatedTime = DateTime.Now;
            nguoiDungQuanTam.TrangThaiSetTime = DateTime.Now;
            nguoiDungQuanTam.TrangThaiHienTai = (int)TrangThaiNguoiDungQuanTam.MOI;
            await _nguoiDungQuanTamRepository.AddAsync(nguoiDungQuanTam);
            return ServiceResult.Success;
        }
        public async Task UpdateNguoiDungQuanTam(NguoiDungQuanTam nguoiDungQuanTam, int updaterId)
        {
            var curr = await _nguoiDungQuanTamRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == nguoiDungQuanTam.Id);
            if (curr.TrangThaiHienTai != nguoiDungQuanTam.TrangThaiHienTai)
            {
                nguoiDungQuanTam.TrangThaiSetTime = DateTime.Now;
            }
            nguoiDungQuanTam.UpdatedTime = DateTime.Now;
            nguoiDungQuanTam.UpdaterId = updaterId;
            await _nguoiDungQuanTamRepository.UpdateAsync(nguoiDungQuanTam);
        }
        public async Task DeleteNguoiDungQuanTam(int id)
        {
            var nguoiDungQuanTam = await _nguoiDungQuanTamRepository.GetByIdAsync(id);
            await _nguoiDungQuanTamRepository.DeleteAsync(nguoiDungQuanTam);
        }

        public async Task<ServiceResult> CreateCongViecMarketing(int nguoiDungQuanTamId, CongViec congViec, int creatorId)
        {
            if (_thanhVienDuAnRepository.TableUntracked
                                       .Include(x => x.QuyenDuAn)
                                       .Any(x => x.HocVienId == creatorId
                                                 && x.QuyenDuAn.DuAnId == congViec.DuAnId))
            {
                var nguoiDungQuanTam = await _nguoiDungQuanTamRepository.TableUntracked
                                                                        .Include(x => x.Creator)
                                                                        .FirstOrDefaultAsync(x => x.Id == nguoiDungQuanTamId);
                var thanhVienTao = await _thanhVienDuAnRepository.TableUntracked
                                                                 .Include(x => x.QuyenDuAn)
                                                                 .FirstOrDefaultAsync(x => x.HocVienId == creatorId
                                                                                        && x.QuyenDuAn.DuAnId == congViec.DuAnId);
                congViec.ThanhVienDuAnId = thanhVienTao != null ? (int?)thanhVienTao.Id : null;
                var dSTrangThaiDuAn = _trangThaiDuAnRepository.TableUntracked
                                                              .Where(x => x.DuAnId == congViec.DuAnId);
                if (!dSTrangThaiDuAn.IsNullOrEmpty())
                {
                    congViec.TrangThaiId = dSTrangThaiDuAn.OrderBy(x => x.ThoiGianTao)
                                                          .Select(x => x.TrangThaiId)
                                                          .Min();
                }
                congViec.NgayTao = DateTime.Now;
                congViec.NgayHetHan = DateTime.Now.AddDays(5);
                congViec.LoaiCongViecId = 5;
                congViec.TyLeHoanThanh = 0;
                congViec.DoUuTien = "cao";
                congViec.IsActive = true;
                if (nguoiDungQuanTam != null)
                {
                    congViec.TenCongViec = nguoiDungQuanTam.HoTen.Trim() + " - SĐT: " + nguoiDungQuanTam.Sdt;
                    congViec.MoTaCongViec = "Link FB: " + nguoiDungQuanTam.LinkFacebook + "\n" + "Dữ liệu của " + nguoiDungQuanTam.Creator.HoTen;
                }
                await _congViecRepository.AddAsync(congViec);
                PhanViec phanViec = new PhanViec()
                {
                    CongViecId = congViec.Id,
                    ThanhVienDuAnId = congViec.ThanhVienDuAnId,
                    NgayPhanViec = DateTime.Now
                };
                await _phanViecRepository.AddAsync(phanViec);
                nguoiDungQuanTam.TrangThaiSetTime = DateTime.Now;
                nguoiDungQuanTam.TrangThaiHienTai = (int)TrangThaiNguoiDungQuanTam.DA_THEM_CONG_VIEC;
                await _nguoiDungQuanTamRepository.UpdateAsync(nguoiDungQuanTam);
                return ServiceResult.Success;
            }
            else return ServiceResult.Failed("Bạn không có mặt trong nhóm việc này!");
        }
    }
}