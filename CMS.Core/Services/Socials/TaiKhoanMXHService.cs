using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class TaiKhoanMXHService : ITaiKhoanMXHService
    {
        private readonly IRepository<TaiKhoanMXH> _taiKhoanMXHRepository;
        private readonly IRepository<BinhLuanBaiVietMXH> _binhLuanBaiVietMXHRepository;
        private readonly IRepository<CamXucBaiVietMXH> _camXucBaiVietMXHRepository;
        private readonly IRepository<CamXucBinhLuanMXH> _camXucBinhLuanMXHRepository;
        private readonly IRepository<BaiVietMXH> _baiVietMXHRepository;
        public TaiKhoanMXHService(IRepository<TaiKhoanMXH> taiKhoanMXHRepository,
                                  IRepository<BinhLuanBaiVietMXH> binhLuanBaiVietMXHRepository,
                                  IRepository<CamXucBaiVietMXH> camXucBaiVietMXHRepository,
                                  IRepository<CamXucBinhLuanMXH> camXucBinhLuanMXHRepository,
                                  IRepository<BaiVietMXH> baiVietMXHRepository)
        {
            _taiKhoanMXHRepository = taiKhoanMXHRepository;
            _binhLuanBaiVietMXHRepository = binhLuanBaiVietMXHRepository;
            _camXucBaiVietMXHRepository = camXucBaiVietMXHRepository;
            _camXucBinhLuanMXHRepository = camXucBinhLuanMXHRepository;
            _baiVietMXHRepository = baiVietMXHRepository;
        }
        public IQueryable<TaiKhoanMXH> GetTaiKhoanMXH(string keywords)
        {
            var query = _taiKhoanMXHRepository.TableUntracked;

            return query;
        }

        public async Task<TaiKhoanMXH> GetTaiKhoanMXHById(int id)
        {
            return await _taiKhoanMXHRepository.GetByIdAsync(id);
        }
        public async Task CreateTaiKhoanMXH(TaiKhoanMXH taiKhoanMXH)
        {
            await _taiKhoanMXHRepository.AddAsync(taiKhoanMXH);
        }
        public async Task UpdateTaiKhoanMXH(TaiKhoanMXH taiKhoanMXH)
        {
            await _taiKhoanMXHRepository.UpdateAsync(taiKhoanMXH);
        }
        public async Task DeleteTaiKhoanMXH(int id)
        {
            //Xóa all cảm xúc bài viết
            var danhSachCamXucBaiVietCuaToi = _camXucBaiVietMXHRepository.TableUntracked.Where(x => x.TaiKhoanMXHId == id).AsEnumerable();
            if (danhSachCamXucBaiVietCuaToi.Count() != 0) await _camXucBaiVietMXHRepository.DeleteRangeAsync(danhSachCamXucBaiVietCuaToi);

            //Xóa all cảm xúc bình luận
            var danhSachCamXucBinhLuanCuaToi = _camXucBinhLuanMXHRepository.TableUntracked.Where(x => x.TaiKhoanMXHId == id).AsEnumerable();
            if (danhSachCamXucBinhLuanCuaToi.Count() != 0) await _camXucBinhLuanMXHRepository.DeleteRangeAsync(danhSachCamXucBinhLuanCuaToi);

            //Lấy all bình luận
            var danhSachBinhLuanBaiVietCuaToi = _binhLuanBaiVietMXHRepository.TableUntracked.Where(x => x.TaiKhoanMXHId == id).AsEnumerable();
            if (danhSachBinhLuanBaiVietCuaToi.Count() != 0)
            {
                foreach (var binhLuan in danhSachBinhLuanBaiVietCuaToi)
                {
                    //Lấy all cảm xúc của bình luận và xóa
                    var danhSachCamXucBinhLuan = _camXucBinhLuanMXHRepository.TableUntracked.Where(x => x.BinhLuanBaiVietMXHId == binhLuan.Id).AsEnumerable();
                    if (danhSachCamXucBinhLuan.Count() != 0) await _camXucBinhLuanMXHRepository.DeleteRangeAsync(danhSachCamXucBinhLuan);
                    await _binhLuanBaiVietMXHRepository.DeleteAsync(binhLuan);
                }
            }

            var danhSachBaiVietCuaToi = _baiVietMXHRepository.TableUntracked.Where(x => x.TaiKhoanMXHId == id).AsEnumerable();
            if (danhSachBaiVietCuaToi.Count() != 0)
            {
                foreach (var baiViet in danhSachBaiVietCuaToi)
                {
                    var danhSachBinhLuan = _binhLuanBaiVietMXHRepository.TableUntracked.Where(x => x.BaiVietMXHId == baiViet.Id).AsEnumerable();
                    if (danhSachBinhLuan.Count() != 0)
                    {
                        foreach (var binhLuan in danhSachBinhLuan)
                        {
                            //Lấy all cảm xúc của bình luận và xóa
                            var danhSachCamXucBinhLuan = _camXucBinhLuanMXHRepository.TableUntracked.Where(x => x.BinhLuanBaiVietMXHId == binhLuan.Id).AsEnumerable();
                            if (danhSachCamXucBinhLuan.Count() != 0) await _camXucBinhLuanMXHRepository.DeleteRangeAsync(danhSachCamXucBinhLuan);
                            await _binhLuanBaiVietMXHRepository.DeleteAsync(binhLuan);
                        }
                    }

                    var danhSachCamXucBV = _camXucBaiVietMXHRepository.TableUntracked.Where(x => x.BaiVietMXHId == baiViet.Id).AsEnumerable();
                    if (danhSachCamXucBV.Count() != 0) await _camXucBaiVietMXHRepository.DeleteRangeAsync(danhSachCamXucBV);

                    await _baiVietMXHRepository.DeleteAsync(baiViet);
                }
            }

            var taiKhoanMXH = await _taiKhoanMXHRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == id);
            await _taiKhoanMXHRepository.DeleteAsync(taiKhoanMXH);
        }

        public async Task DeleteTaiKhoanMXHByHocVienId(int hocVienId)
        {
            var danhSachTaiKhoanMXH = _taiKhoanMXHRepository.TableUntracked.Where(x => x.HocVienId == hocVienId)?.ToList();
            if (danhSachTaiKhoanMXH.Count != 0)
            {
                for (int i = 0; i < danhSachTaiKhoanMXH.Count; i++)
                {
                    await DeleteTaiKhoanMXH(danhSachTaiKhoanMXH[i].Id);
                }
            }
        }
    }
}