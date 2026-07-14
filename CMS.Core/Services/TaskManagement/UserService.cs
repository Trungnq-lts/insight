using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
namespace CMS.Core.Services.TaskManagement
{
    public class UserService : IUserService
    {
        private readonly IRepository<HocVien> _hocVienRepository;
        public UserService(IRepository<HocVien> hocVienRepository)
        {
            _hocVienRepository = hocVienRepository;
        }
        public async Task<HocVien> GetHocVienByUsername(string username)
        {
            return await _hocVienRepository.TableUntracked.Include(x => x.TinhThanh).FirstOrDefaultAsync(x => x.Account == username);
        }
    }
}
