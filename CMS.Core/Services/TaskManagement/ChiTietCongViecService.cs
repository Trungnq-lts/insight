using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class ChiTietCongViecService : IChiTietCongViecService
    {
        private readonly IRepository<ChiTietCongViec> _chiTietCongViecRepository;
        private readonly IRepository<LichSuChiTietCongViec> _lichSuChiTietCongViecRepository;
        private readonly IRepository<BaoCao> _baoCaoRepository;
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        private readonly IRepository<DuAn> _duAnRepository;
        private readonly IRepository<CongViec> _congViecRepository;
        public ChiTietCongViecService(IRepository<ChiTietCongViec> chiTietCongViecRepository
            , IRepository<LichSuChiTietCongViec> lichSuChiTietCongViecRepository,
            IRepository<BaoCao> baoCaocRepository,
            IRepository<ThanhVienDuAn> thanhVienDuAnRepository,
            IRepository<DuAn> duAnRepository,
            IRepository<CongViec> congViecRepository)
        {
            _chiTietCongViecRepository = chiTietCongViecRepository;
            _lichSuChiTietCongViecRepository = lichSuChiTietCongViecRepository;
            _baoCaoRepository = baoCaocRepository;
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
            _duAnRepository = duAnRepository;
            _congViecRepository = congViecRepository;
        }

        public async Task CreateChiTietCongViec(ChiTietCongViec chiTietCongViec, int hocVienId)
        {
            await _chiTietCongViecRepository.AddAsync(chiTietCongViec);
            var congViec = _congViecRepository.TableUntracked.FirstOrDefault(x => x.Id == chiTietCongViec.CongViecId);
            if (_thanhVienDuAnRepository.TableUntracked
                                            .Include(x => x.QuyenDuAn)
                                            .Any(x => x.HocVienId == hocVienId
                                                   && x.QuyenDuAn.DuAnId == congViec.DuAnId))
            {
                var thanhVienTao = _thanhVienDuAnRepository.TableUntracked
                                        .Include(x => x.QuyenDuAn)
                                        .FirstOrDefault(x =>
                                                  x.HocVienId == hocVienId
                                               && x.QuyenDuAn.DuAnId == congViec.DuAnId);
                var newLichSuCTCV = new LichSuChiTietCongViec()
                {
                    TrangThaiId = chiTietCongViec.TrangThaiId,
                    ChiTietCongViecId = chiTietCongViec.Id,
                    ThanhVienDuAnId = thanhVienTao.Id,
                    NgayCapNhat = DateTime.Now,
                    ThuTu = 1,
                };
                await _lichSuChiTietCongViecRepository.AddAsync(newLichSuCTCV);
            }

        }

        public async Task DeleteChiTietCongViec(int id)
        {
            var chiTietCongViec = await _chiTietCongViecRepository.GetByIdAsync(id);
            var lichSuChiTietCongViec = _lichSuChiTietCongViecRepository.TableUntracked.Where(x => x.ChiTietCongViecId == id);
            await _lichSuChiTietCongViecRepository.DeleteRangeAsync(lichSuChiTietCongViec);
            var baoCao = _baoCaoRepository.TableUntracked.Where(x => x.ChiTietCongViecId == id);
            await _baoCaoRepository.DeleteRangeAsync(baoCao);
            await _chiTietCongViecRepository.DeleteAsync(chiTietCongViec);
        }

        public IQueryable<ChiTietCongViec> GetChiTietCongViecByCongViecId(int congViecId)
        {
            var query = _chiTietCongViecRepository.TableUntracked.Where(x => x.CongViecId == congViecId).AsQueryable();
            return query;
        }

        public async Task<int> GetSoLuongChiTietCongViecByCongViecId(int congViecId)
        {
            return await _chiTietCongViecRepository.TableUntracked.CountAsync(x => x.CongViecId == congViecId);
        }

        public async Task<int> GetSoLuongChiTietCongViecByCongViecIdAndTrangThaiId(int congViecId, int trangThaiId)
        {
            return await _chiTietCongViecRepository.TableUntracked.CountAsync(x => x.CongViecId == congViecId && x.TrangThaiId == trangThaiId);
        }

        public async Task UpdateChiTietCongViec(ChiTietCongViec chiTietCongViec, int hocVienId)
        {
            var chiTietCongViecOld = _chiTietCongViecRepository.TableUntracked
                                            .Include(x => x.CongViec)
                                            .FirstOrDefault(x => x.Id == chiTietCongViec.Id);
            if (chiTietCongViec.TrangThaiId == null)
                chiTietCongViec.TrangThaiId = 1;
            if (chiTietCongViecOld != null)
            {

                var lanCapNhatGanNhat = _lichSuChiTietCongViecRepository.TableUntracked.Where(x => x.ChiTietCongViecId == chiTietCongViecOld.Id)?.Max(x => x.ThuTu);
                if (_thanhVienDuAnRepository.TableUntracked
                                            .Include(x => x.QuyenDuAn)
                                            .Any(x => x.HocVienId == hocVienId
                                                   && x.QuyenDuAn.DuAnId == chiTietCongViecOld.CongViec.DuAnId))
                {
                    var thanhVienUpdate = _thanhVienDuAnRepository.TableUntracked
                                            .Include(x => x.QuyenDuAn)
                                            .FirstOrDefault(x =>
                                                      x.HocVienId == hocVienId
                                                   && x.QuyenDuAn.DuAnId == chiTietCongViecOld.CongViec.DuAnId);
                    var newLichSuCTCV = new LichSuChiTietCongViec()
                    {
                        TrangThaiId = chiTietCongViec.TrangThaiId,
                        ChiTietCongViecId = chiTietCongViec.Id,
                        ThanhVienDuAnId = thanhVienUpdate.Id,
                        NgayCapNhat = DateTime.Now,
                        ThuTu = lanCapNhatGanNhat != null ? lanCapNhatGanNhat + 1 : 1,
                    };
                    await _lichSuChiTietCongViecRepository.AddAsync(newLichSuCTCV);
                }
            }

            await _chiTietCongViecRepository.UpdateAsync(chiTietCongViec);
        }
    }
}
