using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly IRepository<TaiKhoanMXH> _taiKhoanMXHRepository;
        public UserService(IRepository<HocVien> hocVienRepository,
                           IRepository<TaiKhoanMXH> taiKhoanMXHRepository)
        {
            _hocVienRepository = hocVienRepository;
            _taiKhoanMXHRepository = taiKhoanMXHRepository;
        }

        public async Task<HocVien> GetHocVienByUsername(string username)
        {
            return await _hocVienRepository.TableUntracked
                                    .Include(y => y.DangKyHoc)
                                    .FirstOrDefaultAsync(x => x.Account == username);
        }
        public async Task UpdateStateLock(string username, bool state = false)
        {
            var hocVien = await _hocVienRepository.TableUntracked.FirstOrDefaultAsync(x => x.Account == username);
            hocVien.Locked = state;
            await _hocVienRepository.UpdateAsync(hocVien);
        }
        public async Task<TaiKhoanMXH> GetTaiKhoanMXHByUsername(string username)
        {
            return await _taiKhoanMXHRepository.TableUntracked
                                    .Include(x => x.HocVien)
                                    .ThenInclude(x => x.TinhThanh)
                                    .Include(x => x.HocVien)
                                    .ThenInclude(x => x.TruongDaiHoc)
                                    .Include(x => x.HocVien)
                                    .ThenInclude(x => x.DangKyHoc)
                                    .ThenInclude(x => x.KhoaHoc)
                                    .FirstOrDefaultAsync(x => x.TenTaiKhoan == username);
        }
    }
}
