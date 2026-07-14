using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class CamXucBaiVietMXHService : ICamXucBaiVietMXHService
    {
        private readonly IRepository<CamXucBaiVietMXH> _camXucBaiVietMXHRepository;
        public CamXucBaiVietMXHService(IRepository<CamXucBaiVietMXH> camXucBaiVietMXHRepository)
        {
            _camXucBaiVietMXHRepository = camXucBaiVietMXHRepository;
        }
        public IQueryable<CamXucBaiVietMXH> GetCamXucBaiVietMXH(string keywords)
        {
            var query = _camXucBaiVietMXHRepository.TableUntracked;

            return query;
        }

        public async Task<CamXucBaiVietMXH> GetCamXucBaiVietMXHById(int id)
        {
            return await _camXucBaiVietMXHRepository.GetByIdAsync(id);
        }
        public async Task<CamXucBaiVietMXH> CreateCamXucBaiVietMXH(CamXucBaiVietMXH camXucBaiVietMXH, int baiVietId, int taiKhoanId)
        {

            if (!_camXucBaiVietMXHRepository.TableUntracked
                .Any(x => x.BaiVietMXHId == baiVietId
                       && x.TaiKhoanMXHId == taiKhoanId))
            {
                camXucBaiVietMXH.BaiVietMXHId = baiVietId;
                camXucBaiVietMXH.TaiKhoanMXHId = taiKhoanId;
                camXucBaiVietMXH.ThoiGianTao = DateTime.Now;
                camXucBaiVietMXH.ThoiGianCapNhat = DateTime.Now;
                await _camXucBaiVietMXHRepository.AddAsync(camXucBaiVietMXH);
                camXucBaiVietMXH = _camXucBaiVietMXHRepository.TableUntracked
                                                         .Include(x => x.TaiKhoanMXH)
                                                         .ThenInclude(x => x.HocVien)
                                                         .FirstOrDefault(x => x.Id == camXucBaiVietMXH.Id);
            }
            else
            {
                var camXucHienTai = _camXucBaiVietMXHRepository.TableUntracked
                    .FirstOrDefault(x => x.BaiVietMXHId == baiVietId
                                      && x.TaiKhoanMXHId == taiKhoanId);
                camXucHienTai.ThoiGianCapNhat = DateTime.Now;
                camXucHienTai.LoaiCamXuc = camXucBaiVietMXH.LoaiCamXuc;
                await _camXucBaiVietMXHRepository.UpdateAsync(camXucHienTai);
                camXucBaiVietMXH = _camXucBaiVietMXHRepository.TableUntracked
                                                         .Include(x => x.TaiKhoanMXH)
                                                         .ThenInclude(x => x.HocVien)
                                                         .FirstOrDefault(x => x.Id == camXucHienTai.Id);
            }

            return camXucBaiVietMXH;
        }
        public async Task UpdateCamXucBaiVietMXH(CamXucBaiVietMXH camXucBaiVietMXH)
        {
            await _camXucBaiVietMXHRepository.UpdateAsync(camXucBaiVietMXH);
        }
        public async Task DeleteCamXucBaiVietMXH(int id)
        {
            var camXucBaiVietMXH = await _camXucBaiVietMXHRepository.GetByIdAsync(id);
            await _camXucBaiVietMXHRepository.DeleteAsync(camXucBaiVietMXH);
        }
    }
}