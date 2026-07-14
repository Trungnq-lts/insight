using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class BaiVietMXHService : IBaiVietMXHService
    {
        private readonly IRepository<BaiVietMXH> _baiVietMXHRepository;
        private readonly IRepository<BinhLuanBaiVietMXH> _binhLuanBaiVietMXHRepository;
        private readonly IRepository<CamXucBaiVietMXH> _camXucBaiVietMXHRepository;
        private readonly IRepository<CamXucBinhLuanMXH> _camXucBinhLuanBaiVietMXHRepository;
        public BaiVietMXHService(IRepository<BaiVietMXH> baiVietMXHRepository,
                                 IRepository<BinhLuanBaiVietMXH> binhLuanBaiVietMXHRepository,
                                 IRepository<CamXucBaiVietMXH> camXucBaiVietMXHRepository,
                                 IRepository<CamXucBinhLuanMXH> camXucBinhLuanBaiVietMXHRepository)
        {
            _baiVietMXHRepository = baiVietMXHRepository;
            _binhLuanBaiVietMXHRepository = binhLuanBaiVietMXHRepository;
            _camXucBaiVietMXHRepository = camXucBaiVietMXHRepository;
            _camXucBinhLuanBaiVietMXHRepository = camXucBinhLuanBaiVietMXHRepository;
        }
        public IQueryable<BaiVietMXH> GetBaiVietMXH(string keywords)
        {
            var query = _baiVietMXHRepository.TableUntracked;

            return query;
        }
        public IQueryable<BaiVietMXH> GetBaiVietMXHByTKMXH(int taiKhoanMXHId)
        {
            var query = _baiVietMXHRepository.TableUntracked
                                             .Include(x => x.TaiKhoanMXH)
                                             .ThenInclude(x => x.HocVien)
                                             .Include(x => x.CamXucBaiVietMXH)
                                             .ThenInclude(x => x.TaiKhoanMXH)
                                             .ThenInclude(x => x.HocVien)
                                             .OrderByDescending(x => x.ThoiGianTao)
                                             .Where(x => x.TaiKhoanMXHId == taiKhoanMXHId
                                                      && x.LaBaiVietCaNhan)
                                             .AsNoTracking();
            var query2 = query.AsEnumerable().Select(x => new BaiVietMXH
            {
                Id = x.Id,
                TaiKhoanMXHId = x.TaiKhoanMXH != null ? x.TaiKhoanMXHId : null,
                NoiDung = x.NoiDung,
                LinkAnhBaiViet = x.LinkAnhBaiViet,
                ThoiGianTao = x.ThoiGianTao,
                ThoiGianCapNhat = x.ThoiGianCapNhat,
                SoLuongCamXuc = x.SoLuongCamXuc,
                TaiKhoanMXH = x.TaiKhoanMXH ?? null,
                CamXucBaiVietMXH = x.CamXucBaiVietMXH != null
                    ? x.CamXucBaiVietMXH
                       .Where(cx => cx.LoaiCamXuc.HasValue && cx.LoaiCamXuc != 0)
                       .Select(y => new CamXucBaiVietMXH
                       {
                           TaiKhoanMXHId = y.TaiKhoanMXHId,
                           LoaiCamXuc = y.LoaiCamXuc,
                           ThoiGianTao = y.ThoiGianTao,
                           ThoiGianCapNhat = y.ThoiGianCapNhat,
                           TaiKhoanMXH = y.TaiKhoanMXH != null
                            ? new TaiKhoanMXH
                            {
                                HocVienId = y.TaiKhoanMXH.HocVienId,
                                HocVien = y.TaiKhoanMXH.HocVien != null
                                ? new HocVien
                                {
                                    HoTen = y.TaiKhoanMXH.HocVien.HoTen,
                                    Account = y.TaiKhoanMXH.HocVien.Account
                                }
                                : null,
                            }
                            : null
                       })
                    : null
            });

            return query2.AsQueryable();
        }
        public async Task<BaiVietMXH> GetBaiVietMXHById(int id)
        {
            return await _baiVietMXHRepository.TableUntracked
                                              .Include(x => x.TaiKhoanMXH)
                                              .ThenInclude(x => x.HocVien)
                                              .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task CreateBaiVietMXH(BaiVietMXH baiVietMXH, int taiKhoanMXHId)
        {
            baiVietMXH.TaiKhoanMXHId = taiKhoanMXHId;
            baiVietMXH.ThoiGianTao = DateTime.Now;
            baiVietMXH.ThoiGianTao = DateTime.Now;
            baiVietMXH.SoLuongCamXuc = 0;
            baiVietMXH.LaBaiVietCaNhan = true;
            await _baiVietMXHRepository.AddAsync(baiVietMXH);
        }
        public async Task UpdateBaiVietMXH(BaiVietMXH baiVietMXH)
        {
            baiVietMXH.ThoiGianCapNhat = DateTime.Now;
            await _baiVietMXHRepository.UpdateAsync(baiVietMXH);
        }
        public async Task DeleteBaiVietMXH(int id)
        {
            var baiVietMXH = await _baiVietMXHRepository.GetByIdAsync(id);
            var dsBinhLuan = _binhLuanBaiVietMXHRepository.TableUntracked.Where(x => x.BaiVietMXHId == baiVietMXH.Id).AsEnumerable();
            dsBinhLuan.ToList().ForEach(async x =>
            {
                var dsCamXucBinhLuan = _camXucBinhLuanBaiVietMXHRepository.TableUntracked.Where(y => y.BinhLuanBaiVietMXHId == x.Id).AsEnumerable();
                await _camXucBinhLuanBaiVietMXHRepository.DeleteRangeAsync(dsCamXucBinhLuan);
            });
            var dsCamXuc = _camXucBaiVietMXHRepository.TableUntracked.Where(x => x.BaiVietMXHId == baiVietMXH.Id).AsEnumerable();
            await _binhLuanBaiVietMXHRepository.DeleteRangeAsync(dsBinhLuan);
            await _camXucBaiVietMXHRepository.DeleteRangeAsync(dsCamXuc);
            await _baiVietMXHRepository.DeleteAsync(baiVietMXH);
        }

        public int CountBinhLuan(int baiVietId)
        {
            return _binhLuanBaiVietMXHRepository.TableUntracked
                .Count(x => x.BaiVietMXHId == baiVietId && !x.Deleted);
        }
    }
}