using CMS.Core.Entities;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services
{
    public interface IUserService
    {
        public Task<HocVien> GetHocVienByUsername(string username);
        public Task UpdateStateLock(string username, bool state = false);
        public Task<TaiKhoanMXH> GetTaiKhoanMXHByUsername(string username);
    }
}
