using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class BaiTapService : IBaiTapService
    {
        private readonly IRepository<BaiTap> _baiTapRepository;
        private readonly IRepository<ChiTietMonHoc> _chiTietMonHocRepository;
        private readonly IRepository<TepYeuCau> _tepYeuCauRepository;
        private readonly IRepository<MonHoc> _monHocRepository;
        public BaiTapService(IRepository<BaiTap> baiTapRepository,
                             IRepository<TepYeuCau> tepYeuCauRepository,
                             IRepository<MonHoc> monHocRepository,
                             IRepository<ChiTietMonHoc> chiTietMonHocRepository)
        {
            _baiTapRepository = baiTapRepository;
            _tepYeuCauRepository = tepYeuCauRepository;
            _monHocRepository = monHocRepository;
            _chiTietMonHocRepository = chiTietMonHocRepository;
        }
        public IQueryable<BaiTap> GetBaiTap(string keywords, int? chiTietMonHocId = null, int? monHocId = null)
        {
            var query = _baiTapRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                   .Where(baiTap =>
                       baiTap.TieuDe.Contains(keywords)
                   );
            }
            if (chiTietMonHocId.HasValue && chiTietMonHocId != 0)
                query = query.Where(x => x.ChiTietMonHocId == chiTietMonHocId);
            if (monHocId.HasValue && monHocId != 0)
                query = query.Where(x => x.ChiTietMonHoc.MonHoc.Id == monHocId);
            return query.Select(x => new BaiTap
            {
                TieuDe = x.TieuDe,
                Id = x.Id,
                MucDo = x.MucDo,
                KyHieuBaiTap = x.KyHieuBaiTap,
                LaBatBuoc = x.LaBatBuoc,

                ChiTietMonHoc = new ChiTietMonHoc
                {
                    SoThuTuHoc = x.ChiTietMonHoc.SoThuTuHoc,
                    Id = x.ChiTietMonHoc.Id,
                    TongSoBaiTap = x.ChiTietMonHoc.TongSoBaiTap,
                    SoBaiCanDat = x.ChiTietMonHoc.SoBaiCanDat,
                    HocLieu = x.ChiTietMonHoc.HocLieu,
                    TenChiTietMonHoc = x.ChiTietMonHoc.TenChiTietMonHoc,
                    MonHoc = new MonHoc
                    {
                        KyHieu = x.ChiTietMonHoc.MonHoc.KyHieu,
                        Id = x.ChiTietMonHoc.MonHoc.Id
                    }
                },
            });

        }

        public async Task<BaiTap> GetBaiTapById(int id)
        {
            return await _baiTapRepository.TableUntracked.Include(x => x.TepYeuCau).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task CreateBaiTap(BaiTap baiTap)
        {
            var lstTepYeuCau = baiTap.TepYeuCau.ToArray();
            baiTap.TepYeuCau = null;

            await _baiTapRepository.AddAsync(baiTap);

            for (int i = 0; i < lstTepYeuCau.Length; i++)
            {
                lstTepYeuCau[i].BaiTapId = baiTap.Id;
            }
            await _tepYeuCauRepository.AddRangeAsync(lstTepYeuCau);
            await capNhatSoBaiTapAsync(baiTap.ChiTietMonHocId);
        }
        public async Task UpdateBaiTap(BaiTap baiTap)
        {
            if (baiTap.TepYeuCau != null)
            {
                var lstTepYeuCauTraVe = baiTap.TepYeuCau;
                var lstTepYeuCauBanDau = _tepYeuCauRepository.Table.Where(x => x.BaiTapId == baiTap.Id);
                var lstTepYeuCauCanThem = lstTepYeuCauTraVe
                    .Where(x => x.Id == 0);
                var lstTepYeuCauCanXoa = lstTepYeuCauBanDau
                    .Where(x => !lstTepYeuCauTraVe.Select(y => y.Id).Contains(x.Id));
                var lstTepYeuCauCanSua = lstTepYeuCauTraVe
                    .Where(x => x.Id != 0);
                List<TepYeuCau> tep = lstTepYeuCauCanSua.ToList();
                await _tepYeuCauRepository.DeleteRangeAsync(lstTepYeuCauCanXoa);
                await _tepYeuCauRepository.AddRangeAsync(lstTepYeuCauCanThem);
                await _tepYeuCauRepository.UpdateRangeAsync(lstTepYeuCauCanSua);
                baiTap.TepYeuCau = null;
            }
            await _baiTapRepository.UpdateAsync(baiTap);
            await capNhatSoBaiTapAsync(baiTap.ChiTietMonHocId);
        }
        private async Task capNhatSoBaiTapAsync(int chiTietMonHocId)
        {
            var chiTietMonHoc = await _chiTietMonHocRepository
                .TableUntracked
                .Include(x => x.BaiTap)
                .FirstOrDefaultAsync(x => x.Id == chiTietMonHocId);
            if (chiTietMonHoc != null)
            {
                chiTietMonHoc.TongSoBaiTap = chiTietMonHoc.BaiTap.Count();
                chiTietMonHoc.SoBaiCanDat = chiTietMonHoc.BaiTap.Count(x => x.LaBatBuoc);

                var tongSoBaiTapMonHoc = await _baiTapRepository.TableUntracked
                    .Include(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.ChiTietMonHoc.MonHocId == chiTietMonHoc.MonHocId);
                var tongSoBaiTapBatBuocMonHoc = await _baiTapRepository.TableUntracked
                    .Include(x => x.ChiTietMonHoc)
                    .CountAsync(x => x.ChiTietMonHoc.MonHocId == chiTietMonHoc.MonHocId
                        && x.LaBatBuoc);

                var monHoc = await _monHocRepository.TableUntracked
                    .FirstOrDefaultAsync(x => x.Id == chiTietMonHoc.MonHocId);

                monHoc.TiLeCanDat = tongSoBaiTapBatBuocMonHoc * 100 / tongSoBaiTapMonHoc;
                await _chiTietMonHocRepository.UpdateAsync(chiTietMonHoc);
                await _monHocRepository.UpdateAsync(monHoc);
            }
        }
        public async Task DeleteBaiTap(int id)
        {
            var baiTap = await _baiTapRepository.GetByIdAsync(id);
            await _baiTapRepository.DeleteAsync(baiTap);
        }
    }
}